using System;
using System.Collections.Generic;
using System.Linq;

namespace ChunkBuilder.Models
{
    /// <summary>
    /// Represents a chunk of content with associated metadata
    /// </summary>
    public class Chunk
    {
        public int Id { get; set; }
        public List<ContentBlock> Blocks { get; set; }
        public List<ContentBlock> HeadingContext { get; set; }
        public int TokenCount { get; set; }
        public List<string> SourceBlockIndices { get; set; }

        public Chunk()
        {
            Blocks = new List<ContentBlock>();
            HeadingContext = new List<ContentBlock>();
            SourceBlockIndices = new List<string>();
            TokenCount = 0;
        }

        /// <summary>
        /// Get formatted text representation of the chunk
        /// </summary>
        public string GetFormattedText()
        {
            var lines = new List<string>();

            // Add heading context
            foreach (var heading in HeadingContext)
            {
                lines.Add(new string('#', heading.Level ?? 1) + " " + heading.Text);
            }

            if (HeadingContext.Any())
                lines.Add("");

            // Add content blocks
            foreach (var block in Blocks)
            {
                if (block.IsHeading)
                {
                    lines.Add(new string('#', block.Level ?? 1) + " " + block.Text);
                }
                else if (block.IsParagraph)
                {
                    lines.Add(block.Text);
                }
                else if (block.IsTable)
                {
                    lines.Add($"**Table: {block.Name}**");
                    if (block.Rows.Any())
                    {
                        var headers = block.Rows[0].Keys.ToList();
                        lines.Add("| " + string.Join(" | ", headers) + " |");
                        lines.Add("|" + string.Join("|", headers.Select(_ => "---")) + "|");

                        foreach (var row in block.Rows)
                        {
                            lines.Add("| " + string.Join(" | ", headers.Select(h => row.ContainsKey(h) ? row[h] : "")) + " |");
                        }
                    }
                }
                lines.Add("");
            }

            return string.Join("\n", lines);
        }

        public override string ToString()
        {
            return $"Chunk #{Id} ({TokenCount} tokens, {Blocks.Count} blocks)";
        }
    }
}
