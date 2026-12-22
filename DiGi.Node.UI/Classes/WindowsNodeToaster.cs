using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Interfaces;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using Windows.UI.Notifications;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The toasts of Windows. The first toast registers the application under HKCU (no admin), so create it only in the running application.
    /// <para>A click reaches <see cref="Activated"/> while this process runs; after it ended a click starts nothing.</para>
    /// </summary>
    public sealed class WindowsNodeToaster : INodeToaster
    {
        // A toast that is no longer referenced raises no events: the latest ones are kept.
        private const int Kept = 50;

        private readonly string applicationUserModelId;

        private readonly Lock @lock = new();

        private readonly Queue<ToastNotification> toastNotifications = new();

        private bool isRegistered;

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowsNodeToaster"/> class. Nothing is registered yet.
        /// </summary>
        /// <param name="applicationUserModelId">The application user model id, or null for <see cref="RegistryName.ApplicationUserModelId"/>.</param>
        public WindowsNodeToaster(string? applicationUserModelId = null)
        {
            this.applicationUserModelId = string.IsNullOrWhiteSpace(applicationUserModelId) ? RegistryName.ApplicationUserModelId : applicationUserModelId;
        }

        /// <summary>
        /// Occurs when the user clicks a toast or its Open button, with the id of the event.
        /// </summary>
        public event EventHandler<Guid>? Activated;

        /// <summary>
        /// Forgets the shown toasts.
        /// </summary>
        public void Dispose()
        {
            Activated = null;

            lock (@lock)
            {
                toastNotifications.Clear();
            }
        }

        /// <summary>
        /// Shows one toast. A failure is logged and never thrown.
        /// </summary>
        /// <param name="toastXml">The XML document of the toast.</param>
        /// <returns>true when Windows took the toast.</returns>
        public bool Show(string? toastXml)
        {
            if (string.IsNullOrWhiteSpace(toastXml))
            {
                return false;
            }

            try
            {
                Register();

                global::Windows.Data.Xml.Dom.XmlDocument xmlDocument = new();
                xmlDocument.LoadXml(toastXml);

                ToastNotification toastNotification = new(xmlDocument);
                toastNotification.Activated += OnActivated;

                lock (@lock)
                {
                    toastNotifications.Enqueue(toastNotification);
                    while (toastNotifications.Count > Kept)
                    {
                        toastNotifications.Dequeue();
                    }
                }

                ToastNotificationManager.CreateToastNotifier(applicationUserModelId).Show(toastNotification);

                return true;
            }
            catch (Exception exception)
            {
                // Notifications are decoration: the Activity list keeps the event.
                Serilog.Modify.Log(exception, "{Type}: a toast could not be shown", nameof(WindowsNodeToaster));
                return false;
            }
        }

        private void OnActivated(ToastNotification sender, object args)
        {
            if (args is ToastActivatedEventArgs toastActivatedEventArgs && Guid.TryParse(toastActivatedEventArgs.Arguments, out Guid id))
            {
                Activated?.Invoke(this, id);
            }
        }

        private void Register()
        {
            if (isRegistered)
            {
                return;
            }

            using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(RegistryName.ApplicationUserModelSubKey + "\\" + applicationUserModelId);
            registryKey.SetValue("DisplayName", "DiGi Node");

            isRegistered = true;
        }
    }
}
