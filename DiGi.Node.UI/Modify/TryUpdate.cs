using DiGi.Node.UI.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Changes a copy of the settings and saves it at once. Settings that break a rule of <see cref="Query.NodeSettingErrors(NodeSettingOptions)"/> are not saved; the given instance is never changed.
        /// </summary>
        /// <param name="nodeSettingOptions">The settings in use.</param>
        /// <param name="action">The change to make.</param>
        /// <param name="path">The path of the settings file.</param>
        /// <param name="nodeSettingOptions_Updated">The saved settings, or null when nothing was saved.</param>
        /// <param name="errors">The English sentences that say why nothing was saved; empty on success.</param>
        /// <returns>true when the changed settings were written.</returns>
        public static bool TryUpdate(this NodeSettingOptions? nodeSettingOptions, Action<NodeSettingOptions>? action, string? path, out NodeSettingOptions? nodeSettingOptions_Updated, out List<string> errors)
        {
            nodeSettingOptions_Updated = null;
            errors = [];

            if (nodeSettingOptions is null || action is null)
            {
                errors.Add("There are no settings to change.");
                return false;
            }

            NodeSettingOptions nodeSettingOptions_New = new(nodeSettingOptions);
            action(nodeSettingOptions_New);

            if (Query.NodeSettingErrors(nodeSettingOptions_New) is { Count: > 0 } nodeSettingErrors)
            {
                errors = nodeSettingErrors;
                return false;
            }

            if (!nodeSettingOptions_New.Write(path))
            {
                errors.Add("The settings file could not be written.");
                return false;
            }

            nodeSettingOptions_Updated = nodeSettingOptions_New;
            return true;
        }
    }
}
