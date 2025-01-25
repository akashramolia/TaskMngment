using Newtonsoft.Json;

namespace TaskMngment.Model
{
    public class BaseResult<T> where T : class
    {
        #region property names

        /// <summary>
        /// The data property name
        /// </summary>
        public const string DATA_PROPERTYNAME = "data";

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseResult{T}"/> class.
        /// </summary>
        public BaseResult()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseResult{T}"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public BaseResult(T data)
            : this()
        {
            this.Data = data;
        }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        [JsonProperty(DATA_PROPERTYNAME)]
        public T Data { get; set; }
    }

    /// <summary>
    /// Base List Result
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseListResult<T> : BaseResult<IEnumerable<T>> where T : class
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseListResult{T}"/> class.
        /// </summary>
        public BaseListResult() : base() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseListResult{T}"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public BaseListResult(IEnumerable<T> data) : base(data) { }
    }
}
