namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// One row of the table "About this machine's data" (17 §4.1).
    /// </summary>
    public class NodeDataRow
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeDataRow"/> class.
        /// </summary>
        /// <param name="information">What is kept.</param>
        /// <param name="source">Where it is collected from, or a dash.</param>
        /// <param name="visibility">Who can see it, or a dash.</param>
        /// <param name="retention">How long it is kept, or a dash.</param>
        public NodeDataRow(string information, string source, string visibility, string retention)
        {
            Information = information;
            Source = source;
            Visibility = visibility;
            Retention = retention;
        }

        /// <summary>
        /// Gets what is kept.
        /// </summary>
        public string Information { get; }

        /// <summary>
        /// Gets how long it is kept.
        /// </summary>
        public string Retention { get; }

        /// <summary>
        /// Gets where it is collected from.
        /// </summary>
        public string Source { get; }

        /// <summary>
        /// Gets who can see it.
        /// </summary>
        public string Visibility { get; }
    }
}
