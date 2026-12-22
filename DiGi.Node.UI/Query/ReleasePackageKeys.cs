using DiGi.Node.Classes;
using System.Collections.Generic;
#if NODE_TRIAL
using System.Linq;
using System.Reflection;
#endif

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
#if NODE_TRIAL
            // A trial build trusts its own key and never a release key. SignNodeRelease.ps1 refuses it as a release.
            string[] texts = [.. typeof(Query).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().First(x => x.Key == "NodeTrialKey").Value!.Split('|')];
            return [new PackageKey(texts[0], texts[1])];
#else
            // TODO [NodeReleaseKey]: put the public halves of the current and the next release key here once the owner made them with NewNodeReleaseKey.ps1 (07 §5); until then no package and no update is accepted (DiGi-Organization/DiGi.Node#9).
            return [];
#endif
        }
    }
}
