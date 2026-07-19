using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using ChunkBuilder.Models;
using ChunkBuilder.Utils;

namespace ChunkBuilder.Processors
{
    /// <summary>
    /// Main processor for chunking MinerU content with overlap management
    /// </summary>
    public class ChunkProcessor
    {
        private readonly ChunkingConfig _config;
        private readonly TableChunker _tableChunker;
        private Stack<ContentBlock> _headingStack;
        private List<Chunk> _chunks;
        private Chunk _currentChunk;
        private int _chunkIdCounter;

        public ChunkProcessor(ChunkingConfig config = null)
        {
            _config = config ?? new ChunkingConfig();
            _tableChunker = new TableChunker(_config);
            _headingStack = new Stack<ContentBlock>();
            _chunks = new List<Chunk>();
            _chunkIdCounter = 0;
        }

        /// <summary>
        /// Load and process content from MinerU's content_list.json
        /// </summary>
        public List<Chunk> ProcessContent(List<ContentBlock> blocks)
        {
            _chunks.Clear();
            _headingStack.Clear();
            _chunkIdCounter = 0;
            _currentChunk = CreateNewChunk();

            for (int i = 0; i < blocks.Count; i++)
            {
                var block = blocks[i];
                block.BlockIndex = i;

                // Skip image blocks
                if (block.IsImage)
                    continue;

                // Update heading stack
                if (block.IsHeading)
                {
                    // Remove headings with greater or equal level
                    while (_headingStack.Count > 0 && _headingStack.Peek().Level >= block.Level)
                        _headingStack.Pop();

                    _headingStack.Push(block);
                }

                // Process block
                ProcessBlock(block);
            }

            // Save the last chunk
            if (_currentChunk.Blocks.Count > 0)
                _chunks.Add(_currentChunk);

            return _chunks;
        }

        /// <summary>
        /// Process individual block and add to chunks with overlap management
        /// </summary>
        private void ProcessBlock(ContentBlock block)
        {
            if (block.IsHeading)
            {
                // Add heading to current chunk without token count check
                _currentChunk.Blocks.Add(block);
                return;
            }

            if (block.IsImage)
                return;

            if (block.IsTable)
            {
                HandleTableBlock(block);
                return;
            }

            // For paragraphs: might need to split
            if (block.IsParagraph && TokenCounter.CountTokens(block.Text) > _config.LongParagraphThreshold)
            {
                HandleLongParagraph(block);
            }
            else
            {
                HandleRegularBlock(block);
            }
        }

        /// <summary>
        /// Handle regular block (heading or short paragraph)
        /// </summary>
        private void HandleRegularBlock(ContentBlock block)
        {
            int blockTokens = TokenCounter.CountBlockTokens(block);

            // Check if adding this block exceeds limit
            if (_currentChunk.TokenCount + blockTokens > _config.MaxChunkTokens && _currentChunk.Blocks.Count > 0)
            {
                // Save current chunk and create overlap
                SaveChunkWithOverlap();
            }

            // Add block to current chunk
            _currentChunk.Blocks.Add(block);
            _currentChunk.TokenCount += blockTokens;
            _currentChunk.SourceBlockIndices.Add(block.BlockIndex.ToString());
        }

        /// <summary>
        /// Handle long paragraphs by splitting into sentences
        /// </summary>
        private void HandleLongParagraph(ContentBlock block)
        {
            var sentenceGroups = ParagraphSplitter.SplitIntoSentenceGroups(
                block.Text,
                _config.MaxChunkTokens / 2); // Split groups to roughly fit in chunk

            foreach (var sentenceGroup in sentenceGroups)
            {
                var paragraphText = ParagraphSplitter.ReconstructFromSentences(sentenceGroup);
                int paragraphTokens = TokenCounter.CountTokens(paragraphText);

                // If single sentence group still exceeds limit, split by tokens
                if (paragraphTokens > _config.MaxChunkTokens - _currentChunk.TokenCount - 100)
                {
                    var tokenChunks = ParagraphSplitter.SplitByTokens(paragraphText, _config.MaxChunkTokens / 2);

                    foreach (var tokenChunk in tokenChunks)
                    {
                        if (_currentChunk.TokenCount + TokenCounter.CountTokens(tokenChunk) > _config.MaxChunkTokens 
                            && _currentChunk.Blocks.Count > 0)
                        {
                            SaveChunkWithOverlap();
                        }

                        var subBlock = new ContentBlock
                        {
                            Type = "paragraph",
                            Text = tokenChunk,
                            BlockIndex = block.BlockIndex
                        };

                        _currentChunk.Blocks.Add(subBlock);
                        _currentChunk.TokenCount += TokenCounter.CountTokens(tokenChunk);
                        _currentChunk.SourceBlockIndices.Add($"{block.BlockIndex}(split)");
                    }
                }
                else
                {
                    if (_currentChunk.TokenCount + paragraphTokens > _config.MaxChunkTokens 
                        && _currentChunk.Blocks.Count > 0)
                    {
                        SaveChunkWithOverlap();
                    }

                    var subBlock = new ContentBlock
                    {
                        Type = "paragraph",
                        Text = paragraphText,
                        BlockIndex = block.BlockIndex
                    };

                    _currentChunk.Blocks.Add(subBlock);
                    _currentChunk.TokenCount += paragraphTokens;
                    _currentChunk.SourceBlockIndices.Add($"{block.BlockIndex}(part)");
                }
            }
        }

        /// <summary>
        /// Handle table blocks with special chunking rules
        /// </summary>
        private void HandleTableBlock(ContentBlock block)
        {
            if (!_tableChunker.IsLargeTable(block))
            {
                // Small table: add as whole
                int blockTokens = TokenCounter.CountBlockTokens(block);

                if (_currentChunk.TokenCount + blockTokens > _config.MaxChunkTokens && _currentChunk.Blocks.Count > 0)
                {
                    SaveChunkWithOverlap();
                }

                _currentChunk.Blocks.Add(block);
                _currentChunk.TokenCount += blockTokens;
                _currentChunk.SourceBlockIndices.Add(block.BlockIndex.ToString());
            }
            else
            {
                // Large table: chunk into rows
                var tableChunks = _tableChunker.ChunkLargeTable(block);

                foreach (var tableChunk in tableChunks)
                {
                    int chunkTokens = TokenCounter.CountBlockTokens(tableChunk);

                    if (_currentChunk.TokenCount + chunkTokens > _config.MaxChunkTokens && _currentChunk.Blocks.Count > 0)
                    {
                        SaveChunkWithOverlap();
                    }

                    _currentChunk.Blocks.Add(tableChunk);
                    _currentChunk.TokenCount += chunkTokens;
                    _currentChunk.SourceBlockIndices.Add($"{block.BlockIndex}(table_chunk)");
                }
            }
        }

        /// <summary>
        /// Save current chunk and create new one with overlap
        /// </summary>
        private void SaveChunkWithOverlap()
        {
            _chunks.Add(_currentChunk);

            // Create new chunk with overlap
            _currentChunk = CreateNewChunk();

            // Add headings from stack
            foreach (var heading in _headingStack.Reverse())
            {
                _currentChunk.Blocks.Add(heading);
                _currentChunk.HeadingContext.Add(heading);
                _currentChunk.TokenCount += TokenCounter.CountBlockTokens(heading);
            }

            // Select last entire blocks for overlap
            int overlapTokens = 0;
            var overlapBlocks = new List<ContentBlock>();
            var previousChunk = _chunks[_chunks.Count - 1];

            // Iterate backwards through previous chunk blocks
            for (int i = previousChunk.Blocks.Count - 1; i >= 0 && overlapTokens < _config.MaxOverlapTokens; i--)
            {
                var block = previousChunk.Blocks[i];

                // Skip heading blocks (already added)
                if (block.IsHeading)
                    continue;

                int blockTokens = TokenCounter.CountBlockTokens(block);

                if (overlapTokens + blockTokens > _config.MaxOverlapTokens && overlapBlocks.Count > 0)
                    break;

                overlapBlocks.Insert(0, block);
                overlapTokens += blockTokens;
            }

            // Add overlap blocks to new chunk
            foreach (var block in overlapBlocks)
            {
                _currentChunk.Blocks.Add(block);
                _currentChunk.TokenCount += TokenCounter.CountBlockTokens(block);
            }
        }

        /// <summary>
        /// Create a new empty chunk
        /// </summary>
        private Chunk CreateNewChunk()
        {
            var chunk = new Chunk
            {
                Id = _chunkIdCounter++,
                HeadingContext = new List<ContentBlock>(_headingStack.Reverse())
            };

            // Add current headings to context
            chunk.TokenCount = 0;
            foreach (var heading in chunk.HeadingContext)
            {
                chunk.TokenCount += TokenCounter.CountBlockTokens(heading);
            }

            return chunk;
        }

        /// <summary>
        /// Get all processed chunks
        /// </summary>
        public List<Chunk> GetChunks()
        {
            return _chunks;
        }

        /// <summary>
        /// Get statistics about chunking
        /// </summary>
        public ChunkingStatistics GetStatistics()
        {
            return new ChunkingStatistics
            {
                TotalChunks = _chunks.Count,
                TotalTokens = _chunks.Sum(c => c.TokenCount),
                AverageChunkTokens = _chunks.Count > 0 ? _chunks.Average(c => c.TokenCount) : 0,
                AverageBlocksPerChunk = _chunks.Count > 0 ? _chunks.Average(c => c.Blocks.Count) : 0,
                MaxChunkTokens = _chunks.Count > 0 ? _chunks.Max(c => c.TokenCount) : 0,
                MinChunkTokens = _chunks.Count > 0 ? _chunks.Min(c => c.TokenCount) : 0
            };
        }
    }

    /// <summary>
    /// Statistics about the chunking process
    /// </summary>
    public class ChunkingStatistics
    {
        public int TotalChunks { get; set; }
        public int TotalTokens { get; set; }
        public double AverageChunkTokens { get; set; }
        public double AverageBlocksPerChunk { get; set; }
        public int MaxChunkTokens { get; set; }
        public int MinChunkTokens { get; set; }

        public override string ToString()
        {
            return $@"
Chunking Statistics:
  Total Chunks: {TotalChunks}
  Total Tokens: {TotalTokens}
  Average Tokens/Chunk: {AverageChunkTokens:F2}
  Average Blocks/Chunk: {AverageBlocksPerChunk:F2}
  Max Tokens in Chunk: {MaxChunkTokens}
  Min Tokens in Chunk: {MinChunkTokens}";
        }
    }
}
