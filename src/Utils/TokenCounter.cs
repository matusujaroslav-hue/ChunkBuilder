using System;
using System.Linq;
using System.Text.RegularExpressions;
using ChunkBuilder.Models;

namespace ChunkBuilder.Utils
{
    /// <summary>
    /// Utility for counting tokens in text using a simple approximation
    /// Based on GPT tokenizer approximation: ~1 token per 4 characters
    /// </summary>
    public static class TokenCounter
    {
        private const float TokensPerCharacter = 1f / 4f;
        private const int MinTokensPerWord = 1;

        /// <summary>
        /// Count tokens in text using word-based approximation
        /// </summary>
        public static int CountTokens(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            // More accurate: split by whitespace and punctuation
            var words = Regex.Split(text, @"\s+")
                .Where(w => !string.IsNullOrEmpty(w))
                .ToList();

            // Each word is roughly 1-2 tokens, use 1.3 as average
            return Math.Max(1, (int)Math.Ceiling(words.Count * 1.3));
        }

        /// <summary>
        /// Count tokens in a content block
        /// </summary>
        public static int CountBlockTokens(ContentBlock block)
        {
            if (block == null)
                return 0;

            int tokens = 0;

            if (block.IsHeading)
            {
                tokens = CountTokens(block.Text ?? "");
            }
            else if (block.IsParagraph)
            {
                tokens = CountTokens(block.Text ?? "");
            }
            else if (block.IsTable)
            {
                // Count table name
                tokens += CountTokens(block.Name ?? "");

                // Count headers
                if (block.Rows?.Any() == true)
                {
                    var headers = block.Rows[0].Keys;
                    tokens += headers.Sum(h => CountTokens(h));

                    // Count all rows
                    foreach (var row in block.Rows)
                    {
                        tokens += row.Values.Sum(v => CountTokens(v));
                    }
                }
            }
            // Images are omitted, return 0

            return Math.Max(1, tokens);
        }

        /// <summary>
        /// Count tokens in multiple blocks
        /// </summary>
        public static int CountBlocksTokens(System.Collections.Generic.List<ContentBlock> blocks)
        {
            return blocks?.Sum(b => CountBlockTokens(b)) ?? 0;
        }

        /// <summary>
        /// Count tokens needed for table metadata (headers + name)
        /// </summary>
        public static int CountTableMetadataTokens(ContentBlock tableBlock)
        {
            if (!tableBlock.IsTable)
                return 0;

            int tokens = CountTokens(tableBlock.Name ?? "");

            if (tableBlock.Rows?.Any() == true)
            {
                var headers = tableBlock.Rows[0].Keys;
                tokens += headers.Sum(h => CountTokens(h));
            }

            return tokens;
        }

        /// <summary>
        /// Count tokens in a table row
        /// </summary>
        public static int CountTableRowTokens(ContentBlock tableBlock, int rowIndex)
        {
            if (!tableBlock.IsTable || tableBlock.Rows == null || rowIndex >= tableBlock.Rows.Count)
                return 0;

            var row = tableBlock.Rows[rowIndex];
            return row.Values.Sum(v => CountTokens(v ?? ""));
        }
    }
}
