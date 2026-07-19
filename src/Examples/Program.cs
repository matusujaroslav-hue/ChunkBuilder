using System;
using System.Collections.Generic;
using ChunkBuilder.IO;
using ChunkBuilder.Models;
using ChunkBuilder.Processors;

namespace ChunkBuilder.Examples
{
    /// <summary>
    /// Example usage of the ChunkBuilder library
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ChunkBuilder - MinerU Content Chunker ===\n");

            // Example 1: Basic usage
            BasicExample();

            // Example 2: Custom configuration
            CustomConfigExample();

            // Example 3: Processing and export
            ProcessingExample();
        }

        static void BasicExample()
        {
            Console.WriteLine("--- Example 1: Basic Usage ---\n");

            try
            {
                // Load content from MinerU's content_list.json
                string inputPath = "content_list.json"; // Replace with actual path
                var blocks = ContentLoader.LoadFromFile(inputPath);
                Console.WriteLine($"Loaded {blocks.Count} content blocks\n");

                // Create processor with default configuration
                var processor = new ChunkProcessor();

                // Process content into chunks
                var chunks = processor.ProcessContent(blocks);
                Console.WriteLine($"Generated {chunks.Count} chunks\n");

                // Display statistics
                var stats = processor.GetStatistics();
                Console.WriteLine(stats);

                // Save to different formats
                ChunkSerializer.SaveToJsonFile(chunks, "output_chunks.json");
                ChunkSerializer.SaveToMarkdownFile(chunks, "output_chunks.md");
                ChunkSerializer.SaveToCsvFile(chunks, "output_chunks.csv");

                Console.WriteLine("\nOutput saved to:");
                Console.WriteLine("  - output_chunks.json");
                Console.WriteLine("  - output_chunks.md");
                Console.WriteLine("  - output_chunks.csv\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }

        static void CustomConfigExample()
        {
            Console.WriteLine("--- Example 2: Custom Configuration ---\n");

            try
            {
                // Create custom configuration
                var config = new ChunkingConfig
                {
                    MaxChunkTokens = 800,        // Smaller chunks
                    MaxOverlapTokens = 100,      // Less overlap
                    LongParagraphThreshold = 250,
                    LargeTableRowThreshold = 15,
                    TableOverlapRows = 2
                };

                Console.WriteLine("Custom Configuration:");
                Console.WriteLine($"  Max Chunk Tokens: {config.MaxChunkTokens}");
                Console.WriteLine($"  Max Overlap Tokens: {config.MaxOverlapTokens}");
                Console.WriteLine($"  Long Paragraph Threshold: {config.LongParagraphThreshold}");
                Console.WriteLine($"  Large Table Row Threshold: {config.LargeTableRowThreshold}");
                Console.WriteLine($"  Table Overlap Rows: {config.TableOverlapRows}\n");

                // Load and process
                string inputPath = "content_list.json"; // Replace with actual path
                var blocks = ContentLoader.LoadFromFile(inputPath);

                var processor = new ChunkProcessor(config);
                var chunks = processor.ProcessContent(blocks);

                Console.WriteLine($"Generated {chunks.Count} chunks with custom config\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }

        static void ProcessingExample()
        {
            Console.WriteLine("--- Example 3: Processing and Export ---\n");

            try
            {
                // Load content
                string inputPath = "content_list.json"; // Replace with actual path
                var blocks = ContentLoader.LoadFromFile(inputPath);

                // Process
                var processor = new ChunkProcessor();
                var chunks = processor.ProcessContent(blocks);

                // Export to JSONL (one chunk per line)
                ChunkSerializer.SaveToJsonlFile(chunks, "output_chunks.jsonl");

                // Export detailed report
                ChunkSerializer.SaveDetailedReport(chunks, "chunking_report.txt");

                // Get and display summary
                string summary = ChunkSerializer.GetSummary(chunks);
                Console.WriteLine("Summary:");
                Console.WriteLine(summary);

                Console.WriteLine("Output files:");
                Console.WriteLine("  - output_chunks.jsonl");
                Console.WriteLine("  - chunking_report.txt\n");

                // Inspect individual chunks
                Console.WriteLine("First chunk details:");
                if (chunks.Count > 0)
                {
                    var firstChunk = chunks[0];
                    Console.WriteLine($"  ID: {firstChunk.Id}");
                    Console.WriteLine($"  Tokens: {firstChunk.TokenCount}");
                    Console.WriteLine($"  Blocks: {firstChunk.Blocks.Count}");
                    Console.WriteLine($"  Sources: {string.Join(", ", firstChunk.SourceBlockIndices)}");

                    if (firstChunk.HeadingContext.Count > 0)
                    {
                        Console.WriteLine("  Heading Context:");
                        foreach (var heading in firstChunk.HeadingContext)
                        {
                            Console.WriteLine($"    - {heading.Text}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }
    }
}
