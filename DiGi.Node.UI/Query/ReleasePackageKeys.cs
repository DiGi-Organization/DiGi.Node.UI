using DiGi.Node.Classes;
using System.Collections.Generic;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the public keys of the release that this version trusts (07 §5). They are part of the program on purpose: nothing on the computer or the server can add one.
        /// </summary>
        /// <returns>The keys. Without one every downloaded package is refused.</returns>
        public static List<PackageKey> ReleasePackageKeys()
        {
            // TODO [NodeReleaseKey]: put the public release key here once the owner created it offline (07 §5); until then no package runs (DiGi-Organization/DiGi.Node#8).
            return [];
        }
    }
}
