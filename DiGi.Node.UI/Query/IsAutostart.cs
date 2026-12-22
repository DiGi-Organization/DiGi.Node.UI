using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether Windows started the application, which the Run entry states with <see cref="Argument.Autostart"/>.
        /// </summary>
        /// <param name="arguments">The command line arguments of this start.</param>
        /// <returns>true when the arguments hold the autostart argument, in any letter case.</returns>
        public static bool IsAutostart(IEnumerable<string>? arguments)
        {
            return arguments is not null && arguments.Contains(Argument.Autostart, StringComparer.OrdinalIgnoreCase);
        }
    }
}
