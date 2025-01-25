namespace TaskMngment.Model
{
    public class PageParam
    {
        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int? Start { get; set; }

        /// <summary>
        /// Gets or sets the length.
        /// </summary>
        /// <value>
        /// The length.
        /// </value>
        public int? Length { get; set; }

        /// <summary>
        /// Offsets this instance.
        /// </summary>
        /// <returns></returns>
        public int? Offset()
        {
            return this.Start;
        }

        /// <summary>
        /// Sizes this instance.
        /// </summary>
        /// <returns></returns>
        public int? Size()
        {
            return this.Length;
        }
    }
}
