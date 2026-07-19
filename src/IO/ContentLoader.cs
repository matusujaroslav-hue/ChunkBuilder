using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using ChunkBuilder.Models;

namespace ChunkBuilder.IO
{
    /// <summary>
    /// Loader for MinerU's content_list.json files
    /// </summary>
    public class ContentLoader
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        /// <summary>
        /// Load content blocks from JSON file
        /// </summary>
        public static List<ContentBlock> LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Content file not found: {filePath}");

            try
            {
                string json = File.ReadAllText(filePath);
                var blocks = JsonSerializer.Deserialize<List<ContentBlock>>(json, JsonOptions);

                if (blocks == null)
                    blocks = new List<ContentBlock>();

                // Calculate token counts for each block
                foreach (var block in blocks)
                {
                    block.TokenCount = ChunkBuilder.Utils.TokenCounter.CountBlockTokens(block);
                }

                return blocks;
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Error parsing JSON file: {filePath}", ex);
            }
        }

        /// <summary>
        /// Load content blocks from JSON file asynchronously
        /// </summary>
        public static async Task<List<ContentBlock>> LoadFromFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Content file not found: {filePath}");

            try
            {
                string json = await File.ReadAllTextAsync(filePath);
                var blocks = JsonSerializer.Deserialize<List<ContentBlock>>(json, JsonOptions);

                if (blocks == null)
                    blocks = new List<ContentBlock>();

                // Calculate token counts for each block
                foreach (var block in blocks)
                {
                    block.TokenCount = ChunkBuilder.Utils.TokenCounter.CountBlockTokens(block);
                }

                return blocks;
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Error parsing JSON file: {filePath}", ex);
            }
        }

        /// <summary>
        /// Load content from JSON string
        /// </summary>
        public static List<ContentBlock> LoadFromJson(string json)
        {
            try
            {
                var blocks = JsonSerializer.Deserialize<List<ContentBlock>>(json, JsonOptions);

                if (blocks == null)
                    blocks = new List<ContentBlock>();

                // Calculate token counts for each block
                foreach (var block in blocks)
                {
                    block.TokenCount = ChunkBuilder.Utils.TokenCounter.CountBlockTokens(block);
                }

                return blocks;
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Error parsing JSON content", ex);
            }
        }
    }
}
