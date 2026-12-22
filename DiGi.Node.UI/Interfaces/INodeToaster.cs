using System;

namespace DiGi.Node.UI.Interfaces
{
    /// <summary>
    /// Shows notifications of Windows.
    /// </summary>
    public interface INodeToaster : IDisposable
    {
        /// <summary>
        /// Occurs when the user clicks a toast or its Open button, with the id of the event. It is raised on any thread.
        /// </summary>
        event EventHandler<Guid>? Activated;

        /// <summary>
        /// Shows one toast.
        /// </summary>
        /// <param name="toastXml">The XML document of the toast; its launch and button arguments are the id of the event.</param>
        /// <returns>true when Windows took the toast.</returns>
        bool Show(string? toastXml);
    }
}
