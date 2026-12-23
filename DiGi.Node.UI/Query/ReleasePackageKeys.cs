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
            // The current and the next release key (07 §5).
            return
            [
                new PackageKey("key-1", "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEL53Mxs2WR0etSheT69hsdMCkgSClDxIJIaw3sbVqjF5etJj3UTihhRpLq35Nk1avXIwUMVSYwCykc+c0AIRbCA=="),
                new PackageKey("key-2", "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEk2QO9OPSmBmHijw0F4FlHuqSAZbgPUZukaF4kU24U7KN7DmIKP/RcIHDzAqhjZByf8PZRz/CWhykc0rH+lEdGA=="),
            ];
#endif
        }
    }
}
