namespace ChunkBuilder.Models
{
    /// <summary>
    /// Configuration for chunking process
    /// </summary>
    public class ChunkingConfig
    {
        public int MaxChunkTokens { get; set; } = 1000;
        public int MaxOverlapTokens { get; set; } = 120;
        
        /// <summary>
        /// Threshold for considering a paragraph "long" (in tokens)
        /// </summary>
        public int LongParagraphThreshold { get; set; } = 300;
        
        /// <summary>
        /// Threshold for considering a table "large" (in rows)
        /// </summary>
        public int LargeTableRowThreshold { get; set; } = 20;
        
        /// <summary>
        /// Rows to repeat at the beginning of each table chunk (headers + context)
        /// </summary>
        public int TableHeaderRepeatRows { get; set; } = 1;
        
        /// <summary>
        /// Number of rows for overlap in table chunks
        /// </summary>
        public int TableOverlapRows { get; set; } = 1;

        public ChunkingConfig Clone()
        {
            return new ChunkingConfig
            {
                MaxChunkTokens = this.MaxChunkTokens,
                MaxOverlapTokens = this.MaxOverlapTokens,
                LongParagraphThreshold = this.LongParagraphThreshold,
                LargeTableRowThreshold = this.LargeTableRowThreshold,
                TableHeaderRepeatRows = this.TableHeaderRepeatRows,
                TableOverlapRows = this.TableOverlapRows
            };
        }
    }
}
