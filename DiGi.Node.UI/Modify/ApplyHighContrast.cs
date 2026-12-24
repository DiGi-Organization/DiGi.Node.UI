using System;
using System.Windows;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Replaces the DiGi palette of a window by the colours of the contrast theme of Windows. It does nothing while no contrast theme is on.
        /// </summary>
        /// <param name="frameworkElement">The window whose resources hold the theme of DiGi Node, after its markup was read; null is ignored.</param>
        /// <returns>true when the palette was replaced.</returns>
        public static bool ApplyHighContrast(this FrameworkElement? frameworkElement)
        {
            if (frameworkElement is null || !SystemParameters.HighContrast)
            {
                return false;
            }

            // The dictionary merged last wins.
            frameworkElement.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri(Constants.ResourceName.HighContrast, UriKind.Relative) });

            return true;
        }
    }
}
