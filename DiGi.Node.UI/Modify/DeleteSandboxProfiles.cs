namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Deletes the sandbox profiles of this user whose names start with a text: those that workers of an earlier run left behind. No worker may run meanwhile.
        /// </summary>
        /// <param name="prefix">The start of the names.</param>
        /// <returns>True when none is left.</returns>
        internal static bool DeleteSandboxProfiles(string prefix)
        {
            bool result = true;
            foreach (string name in Query.SandboxProfileNames(prefix))
            {
                result &= TryDeleteSandboxProfile(name);
            }

            return result;
        }
    }
}
