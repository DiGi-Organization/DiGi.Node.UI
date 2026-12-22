namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The answer of one call of an HTTP client.
    /// </summary>
    /// <typeparam name="T">The type of the parsed body of a successful answer</typeparam>
    public class NodeWebAPIResult<T>
        where T : class
    {
        /// <summary>
        /// Creates a new <see cref="NodeWebAPIResult{T}"/> from the pieces of one answer.
        /// </summary>
        /// <param name="statusCode">The HTTP status; 0 when no answer arrived</param>
        /// <param name="value">The parsed body of a successful answer</param>
        /// <param name="code">The refusal code of the server</param>
        /// <param name="message">The refusal text</param>
        /// <param name="retryAfter">How long the server asks to wait</param>
        /// <param name="minimumVersion">The lowest version of the tray the server accepts, from a 426 answer</param>
        public NodeWebAPIResult(int statusCode, T? value, string? code, string? message, System.TimeSpan? retryAfter, string? minimumVersion = null)
        {
            StatusCode = statusCode;
            Value = value;
            Code = code;
            Message = message;
            RetryAfter = retryAfter;
            MinimumVersion = minimumVersion;
        }

        /// <summary>
        /// The HTTP status; 0 when no answer arrived
        /// </summary>
        public int StatusCode { get; }

        /// <summary>
        /// The parsed body of a successful answer
        /// </summary>
        public T? Value { get; }

        /// <summary>
        /// The refusal code of the server
        /// </summary>
        public string? Code { get; }

        /// <summary>
        /// The refusal text
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// How long the server asks to wait
        /// </summary>
        public System.TimeSpan? RetryAfter { get; }

        /// <summary>
        /// The lowest version of the tray the server accepts, from a 426 answer
        /// </summary>
        public string? MinimumVersion { get; }

        /// <summary>
        /// True when <see cref="StatusCode"/> is from 200 to 299 and <see cref="Value"/> is not null
        /// </summary>
        public bool IsSuccess => StatusCode >= 200 && StatusCode <= 299 && Value != null;

        /// <summary>
        /// True when <see cref="StatusCode"/> is 0
        /// </summary>
        public bool IsNetworkFailure => StatusCode == 0;
    }
}