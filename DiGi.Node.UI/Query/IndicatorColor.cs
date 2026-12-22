namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the colour of the dot drawn on the tray icon for the given tray state.
        /// </summary>
        /// <param name="nodeTrayState">The state of this machine as the tray icon, the hover text and the main window show it.</param>
        /// <returns>The colour of the dot, or <see langword="null"/> when the state draws no dot.</returns>
        public static System.Drawing.Color? IndicatorColor(Enums.NodeTrayState nodeTrayState)
        {
            return nodeTrayState switch
            {
                Enums.NodeTrayState.Available => System.Drawing.Color.FromArgb(22, 163, 74),
                Enums.NodeTrayState.Busy => System.Drawing.Color.FromArgb(37, 99, 235),
                Enums.NodeTrayState.Paused => System.Drawing.Color.FromArgb(107, 114, 128),
                Enums.NodeTrayState.Disconnected => System.Drawing.Color.FromArgb(220, 38, 38),
                Enums.NodeTrayState.UpdateAvailable or Enums.NodeTrayState.WindowsTooOld => System.Drawing.Color.FromArgb(217, 119, 6),
                _ => null
            };
        }
    }
}