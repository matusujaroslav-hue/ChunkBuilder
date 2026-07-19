using System;
using System.Collections.Generic;
using System.Linq;
using ChunkBuilder.Models;
using ChunkBuilder.Utils;

namespace ChunkBuilder.Processors
{
    /// <summary>
    /// Processor for handling table chunking with row-based division
    /// </summary>
    public class TableChunker
    {
        private readonly ChunkingConfig _config;

        public TableChunker(ChunkingConfig config)
        {
            _config = config;
        }

        /// <summary>
        /// Check if table is considered "large" and should be chunked
        /// </summary>
        public bool IsLargeTable(ContentBlock tableBlock)
        {
            if (!tableBlock.IsTable || tableBlock.Rows == null)
                return false;

            return tableBlock.Rows.Count > _config.LargeTableRowThreshold;
        }

        /// <summary>
        /// Split a large table into row-based chunks
        /// Returns blocks with table metadata repeated in each chunk
        /// </summary>
        public List<ContentBlock> ChunkLargeTable(ContentBlock tableBlock)
        {
            if (!IsLargeTable(tableBlock))
                return new List<ContentBlock> { tableBlock };

            var chunks = new List<ContentBlock>();
            int totalRows = tableBlock.Rows.Count;
            int metadataTokens = TokenCounter.CountTableMetadataTokens(tableBlock);

            // Calculate available tokens for rows
            int availableTokens = _config.MaxChunkTokens - metadataTokens - 50; // 50 token buffer

            int startRowIndex = 0;
            int chunkCount = 0;

            while (startRowIndex < totalRows)
            {
                var chunkRows = new List<Dictionary<string, string>>();
                int currentTokens = metadataTokens;

                // Add overlap rows from previous chunk if not first chunk
                int overlapStart = startRowIndex - _config.TableOverlapRows;
                if (chunkCount > 0 && overlapStart >= 0)
                {
                    for (int i = overlapStart; i < startRowIndex; i++)
                    {
                        chunkRows.Add(tableBlock.Rows[i]);
                        currentTokens += TokenCounter.CountTableRowTokens(tableBlock, i);
                    }
                }

                // Add rows until we exceed the token limit
                int rowIndex = startRowIndex;
                while (rowIndex < totalRows && currentTokens < availableTokens)
                {
                    int rowTokens = TokenCounter.CountTableRowTokens(tableBlock, rowIndex);
                    if (currentTokens + rowTokens > availableTokens && chunkRows.Count > 0)
                        break;

                    chunkRows.Add(tableBlock.Rows[rowIndex]);
                    currentTokens += rowTokens;
                    rowIndex++;
                }

                // Create chunk block
                var chunkBlock = new ContentBlock
                {
                    Type = "table",
                    Name = tableBlock.Name,
                    Rows = chunkRows,
                    Html = tableBlock.Html,
                    TokenCount = currentTokens
                };

                chunks.Add(chunkBlock);

                // Move to next chunk
                startRowIndex = rowIndex;
                chunkCount++;
            }

            return chunks;
        }

        /// <summary>
        /// Get table header row (first row typically contains headers)
        /// </summary>
        public Dictionary<string, string> GetTableHeaders(ContentBlock tableBlock)
        {
            if (!tableBlock.IsTable || tableBlock.Rows == null || tableBlock.Rows.Count == 0)
                return new Dictionary<string, string>();

            return tableBlock.Rows[0];
        }

        /// <summary>
        /// Create a metadata block for table (name + headers) to be reused
        /// </summary>
        public ContentBlock CreateTableMetadataBlock(ContentBlock tableBlock)
        {
            if (!tableBlock.IsTable)
                return null;

            var metadataBlock = new ContentBlock
            {
                Type = "table_metadata",
                Name = tableBlock.Name,
                Rows = new List<Dictionary<string, string>>()
            };

            // Include header row
            if (tableBlock.Rows?.Count > 0)
            {
                metadataBlock.Rows.Add(tableBlock.Rows[0]);
            }

            metadataBlock.TokenCount = TokenCounter.CountTableMetadataTokens(tableBlock);

            return metadataBlock;
        }

        /// <summary>
        /// Count rows needed for overlap
        /// </summary>
        public int GetOverlapRowCount()
        {
            return _config.TableOverlapRows;
        }

        /// <summary>
        /// Get last N rows from table for overlap
        /// </summary>
        public List<Dictionary<string, string>> GetLastRowsForOverlap(ContentBlock tableBlock, int rowCount)
        {
            if (!tableBlock.IsTable || tableBlock.Rows == null || tableBlock.Rows.Count == 0)
                return new List<Dictionary<string, string>>();

            int startIndex = Math.Max(0, tableBlock.Rows.Count - rowCount);
            return tableBlock.Rows.Skip(startIndex).ToList();
        }
    }
}
