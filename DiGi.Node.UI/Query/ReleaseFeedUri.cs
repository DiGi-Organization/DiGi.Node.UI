using System;
#if NODE_TRIAL
using System.Linq;
using System.Reflection;
#endif

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the folder on the server that holds the release files (09 §4), with a slash at the end.
        /// </summary>
        /// <returns>The address.</returns>
        public static Uri ReleaseFeedUri()
        {
#if NODE_TRIAL
            // A trial build looks for its updates on this computer and never on the real server.
            return new Uri(typeof(Query).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().First(x => x.Key == "NodeTrialFeed").Value!);
#else
            return new Uri(new Uri(DiGi.Node.Constants.Default.NodeWebAPIUri), "node/releases/");
#endif
        }
    }
}
