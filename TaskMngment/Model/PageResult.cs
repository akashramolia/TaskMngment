using Newtonsoft.Json;

namespace TaskMngment.Model
{
    public class PageResult<T> : BaseListResult<T> where T : class
    {
        #region property names

        /// <summary>
        /// The total count property name
        /// </summary>
        public const string TOTALCOUNT_PROPERTYNAME = "totalCount";

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="PageResult{T}"/> class.
        /// </summary>
        public PageResult() : base() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PageResult{T}"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="totalCount">The total count.</param>
        public PageResult(IEnumerable<T> data, int totalCount)
            : base(data)
        {
            this.TotalCount = totalCount;
        }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        [JsonProperty(TOTALCOUNT_PROPERTYNAME)]
        public int TotalCount { get; set; }
    }
}
