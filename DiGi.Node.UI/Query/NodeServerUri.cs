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
        /// Gets the server this program talks to. It is part of the program on purpose: no file, registry value or argument can change it.
        /// </summary>
        /// <returns>The address.</returns>
        public static Uri NodeServerUri()
        {
#if NODE_TRIAL
            // Only a trial build can have a development server; without one it uses the real server.
            if (typeof(Query).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(x => x.Key == "NodeTrialServer")?.Value is string { Length: > 0 } text)
            {
                return new Uri(text);
            }
#endif
            return new Uri(DiGi.Node.Constants.Default.NodeWebAPIUri);
        }
    }
}
