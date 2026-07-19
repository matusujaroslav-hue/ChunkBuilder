using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ChunkBuilder.Utils
{
    /// <summary>
    /// Utility for splitting long paragraphs into sentences
    /// </summary>
    public static class ParagraphSplitter
    {
        private static readonly string[] SentenceDelimiters = { ".", "!", "?", ";", "\n" };
        private static readonly Regex SentencePattern = new Regex(@"[^\.!\?;]+[\.!\?;]+");

        /// <summary>
        /// Split paragraph into sentences
        /// </summary>
        public static List<string> SplitIntoSentences(string paragraph)
        {
            if (string.IsNullOrWhiteSpace(paragraph))
                return new List<string>();

            var sentences = new List<string>();
            var current = "";

            // Split by sentence delimiters while preserving them
            var matches = Regex.Split(paragraph, @"(?<=[.!?;])\s+");

            foreach (var part in matches)
            {
                if (string.IsNullOrWhiteSpace(part))
                    continue;

                current = part.Trim();
                if (!string.IsNullOrEmpty(current))
                {
                    sentences.Add(current);
                }
            }

            return sentences.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
        }

        /// <summary>
        /// Split paragraph into sentences and group by token count
        /// </summary>
        public static List<List<string>> SplitIntoSentenceGroups(string paragraph, int maxTokensPerGroup)
        {
            var sentences = SplitIntoSentences(paragraph);
            var groups = new List<List<string>>();
            var currentGroup = new List<string>();
            int currentTokens = 0;

            foreach (var sentence in sentences)
            {
                int sentenceTokens = TokenCounter.CountTokens(sentence);

                // If single sentence exceeds limit, still add it (will require token-level splitting)
                if (sentenceTokens > maxTokensPerGroup && currentGroup.Count > 0)
                {
                    groups.Add(new List<string>(currentGroup));
                    currentGroup = new List<string> { sentence };
                    currentTokens = sentenceTokens;
                }
                else if (currentTokens + sentenceTokens > maxTokensPerGroup && currentGroup.Count > 0)
                {
                    groups.Add(new List<string>(currentGroup));
                    currentGroup = new List<string> { sentence };
                    currentTokens = sentenceTokens;
                }
                else
                {
                    currentGroup.Add(sentence);
                    currentTokens += sentenceTokens;
                }
            }

            if (currentGroup.Count > 0)
                groups.Add(currentGroup);

            return groups;
        }

        /// <summary>
        /// Get reconstructed text from sentence group
        /// </summary>
        public static string ReconstructFromSentences(List<string> sentences)
        {
            return string.Join(" ", sentences.Select(s => s.TrimEnd()));
        }

        /// <summary>
        /// Split text by tokens if it's too long (last resort)
        /// Returns chunks of roughly equal token size
        /// </summary>
        public static List<string> SplitByTokens(string text, int maxTokens)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            var words = text.Split(new[] { " ", "\n", "\t" }, StringSplitOptions.None)
                .Where(w => !string.IsNullOrEmpty(w))
                .ToList();

            if (words.Count == 0)
                return new List<string>();

            var chunks = new List<string>();
            var currentChunk = new List<string>();
            int currentTokens = 0;

            foreach (var word in words)
            {
                int wordTokens = TokenCounter.CountTokens(word);

                if (currentTokens + wordTokens > maxTokens && currentChunk.Count > 0)
                {
                    chunks.Add(string.Join(" ", currentChunk));
                    currentChunk = new List<string> { word };
                    currentTokens = wordTokens;
                }
                else
                {
                    currentChunk.Add(word);
                    currentTokens += wordTokens;
                }
            }

            if (currentChunk.Count > 0)
                chunks.Add(string.Join(" ", currentChunk));

            return chunks;
        }
    }
}
