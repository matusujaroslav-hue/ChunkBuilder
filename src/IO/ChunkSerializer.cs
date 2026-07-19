using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using ChunkBuilder.Models;

namespace ChunkBuilder.IO
{
    /// <summary>
    /// Serializer for outputting chunks in various formats
    /// </summary>
    public class ChunkSerializer
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        /// <summary>
        /// Save chunks to JSON file
        /// </summary>
        public static void SaveToJsonFile(List<Chunk> chunks, string filePath)
        {
            var json = JsonSerializer.Serialize(chunks, JsonOptions);
            File.WriteAllText(filePath, json);
        }

        /// <summary>
        /// Save chunks to JSONL file (one chunk per line)
        /// </summary>
        public static void SaveToJsonlFile(List<Chunk> chunks, string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                foreach (var chunk in chunks)
                {
                    var json = JsonSerializer.Serialize(chunk, JsonOptions);
                    writer.WriteLine(json);
                }
            }
        }

        /// <summary>
        /// Save chunks to Markdown file for human review
        /// </summary>
        public static void SaveToMarkdownFile(List<Chunk> chunks, string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine("# Chunked Content\n");

                foreach (var chunk in chunks)
                {
                    writer.WriteLine($"## Chunk {chunk.Id}");
                    writer.WriteLine($"**Tokens:** {chunk.TokenCount} | **Blocks:** {chunk.Blocks.Count}");
                    writer.WriteLine($"**Sources:** {string.Join(", ", chunk.SourceBlockIndices)}");
                    writer.WriteLine();

                    writer.WriteLine(chunk.GetFormattedText());

                    writer.WriteLine("\n---\n");
                }
            }
        }

        /// <summary>
        /// Export chunks with metadata to CSV
        /// </summary>
        public static void SaveToCsvFile(List<Chunk> chunks, string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine("ChunkId,Tokens,BlockCount,SourceIndices,HeadingContext");

                foreach (var chunk in chunks)
                {
                    var sources = string.Join("|", chunk.SourceBlockIndices);
                    var headings = string.Join("|", chunk.HeadingContext.Select(h => h.Text));

                    writer.WriteLine($"{chunk.Id},{chunk.TokenCount},{chunk.Blocks.Count},\"{sources}\",\"{headings}\"");
                }
            }
        }

        /// <summary>
        /// Get formatted summary of chunks
        /// </summary>
        public static string GetSummary(List<Chunk> chunks)
        {
            if (chunks.Count == 0)
                return "No chunks generated";

            var summary = new System.Text.StringBuilder();
            summary.AppendLine($"Total Chunks: {chunks.Count}");
            summary.AppendLine($"Total Tokens: {chunks.Sum(c => c.TokenCount)}");
            summary.AppendLine($"Average Tokens/Chunk: {chunks.Average(c => c.TokenCount):F2}");
            summary.AppendLine($"Max Tokens: {chunks.Max(c => c.TokenCount)}");
            summary.AppendLine($"Min Tokens: {chunks.Min(c => c.TokenCount)}");
            summary.AppendLine();

            foreach (var chunk in chunks)
            {
                summary.AppendLine($"Chunk {chunk.Id}: {chunk.TokenCount} tokens, {chunk.Blocks.Count} blocks");
            }

            return summary.ToString();
        }

        /// <summary>
        /// Export chunks as a detailed report
        /// </summary>
        public static void SaveDetailedReport(List<Chunk> chunks, string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine("CHUNKING REPORT");
                writer.WriteLine(new string('=', 50));
                writer.WriteLine();

                // Statistics
                writer.WriteLine("STATISTICS");
                writer.WriteLine(new string('-', 50));
                writer.WriteLine($"Total Chunks: {chunks.Count}");
                writer.WriteLine($"Total Tokens: {chunks.Sum(c => c.TokenCount)}");
                writer.WriteLine($"Average Tokens/Chunk: {chunks.Average(c => c.TokenCount):F2}");
                writer.WriteLine($"Max Tokens: {chunks.Max(c => c.TokenCount)}");
                writer.WriteLine($"Min Tokens: {chunks.Min(c => c.TokenCount)}");
                writer.WriteLine();

                // Chunk details
                writer.WriteLine("CHUNK DETAILS");
                writer.WriteLine(new string('-', 50));

                foreach (var chunk in chunks)
                {
                    writer.WriteLine($"\n### CHUNK {chunk.Id}");
                    writer.WriteLine($"Tokens: {chunk.TokenCount}");
                    writer.WriteLine($"Blocks: {chunk.Blocks.Count}");
                    writer.WriteLine($"Sources: {string.Join(", ", chunk.SourceBlockIndices)}");

                    if (chunk.HeadingContext.Count > 0)
                    {
                        writer.WriteLine("Heading Context:");
                        foreach (var heading in chunk.HeadingContext)
                        {
                            writer.WriteLine($"  {'#'.PadRight(heading.Level ?? 1 + 1)} {heading.Text}");
                        }
                    }

                    writer.WriteLine("Blocks:");
                    foreach (var block in chunk.Blocks)
                    {
                        writer.WriteLine($"  - {block}");
                    }
                }
            }
        }
    }
}
