using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ChunkBuilder.Models
{
    /// <summary>
    /// Represents a content block from MinerU's content_list.json
    /// </summary>
    public class ContentBlock
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("level")]
        public int? Level { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("rows")]
        public List<Dictionary<string, string>> Rows { get; set; }

        [JsonPropertyName("html")]
        public string Html { get; set; }

        [JsonPropertyName("uri")]
        public string Uri { get; set; }

        // Additional metadata
        [JsonIgnore]
        public int TokenCount { get; set; }

        [JsonIgnore]
        public int BlockIndex { get; set; }

        public ContentBlock()
        {
            Rows = new List<Dictionary<string, string>>();
        }

        public bool IsHeading => Type?.ToLower() == "heading";
        public bool IsParagraph => Type?.ToLower() == "paragraph";
        public bool IsTable => Type?.ToLower() == "table";
        public bool IsImage => Type?.ToLower() == "image";

        public override string ToString()
        {
            if (IsHeading)
                return $"[Heading L{Level}] {Text?.Substring(0, Math.Min(50, Text?.Length ?? 0))}";
            if (IsTable)
                return $"[Table] {Name} ({Rows?.Count ?? 0} rows)";
            if (IsImage)
                return $"[Image] {Uri}";
            return $"[Paragraph] {Text?.Substring(0, Math.Min(50, Text?.Length ?? 0))}...";
        }
    }
}
