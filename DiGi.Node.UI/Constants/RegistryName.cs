namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// The registry names the tray application uses under HKEY_CURRENT_USER.
    /// </summary>
    public static class RegistryName
    {
        /// <summary>
        /// The sub key whose values Windows starts when the user signs in.
        /// </summary>
        public const string RunSubKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

        /// <summary>
        /// The name of the value of this application in <see cref="RunSubKey"/>.
        /// </summary>
        public const string RunValue = ProductName.Id + ".UI";

        /// <summary>
        /// The sub key under which Windows looks up the applications that show notifications.
        /// </summary>
        public const string ApplicationUserModelSubKey = @"Software\Classes\AppUserModelId";

        /// <summary>
        /// The application user model id of the toasts of this application.
        /// </summary>
        public const string ApplicationUserModelId = ProductName.Id + ".UI";
    }
}
