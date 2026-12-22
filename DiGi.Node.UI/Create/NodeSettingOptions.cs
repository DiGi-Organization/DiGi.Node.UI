using DiGi.Node.UI.Classes;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the settings file. A missing file gives the defaults. A file that cannot be read, that is not a JSON object or that breaks a rule of <see cref="Query.NodeSettingErrors(NodeSettingOptions)"/> is replaced by the defaults, which share nothing, with an Error in the log. A setting the file does not name keeps its default.
        /// </summary>
        /// <param name="path">The path of the settings file.</param>
        /// <returns>The settings to work with; never null.</returns>
        public static NodeSettingOptions NodeSettingOptions(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return new NodeSettingOptions();
            }

            try
            {
                if (Query.FileText(path) is string text && JsonNode.Parse(text) is JsonObject jsonObject)
                {
                    NodeSettingOptions nodeSettingOptions = new(jsonObject);
                    if (Query.NodeSettingErrors(nodeSettingOptions) is { Count: 0 })
                    {
                        return nodeSettingOptions;
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException or ArgumentException)
            {
            }

            DiGi.Serilog.Modify.Log(typeof(Create).Assembly, DiGi.Serilog.Enums.LogEventLevel.Error, "{Type}: the settings file is damaged or out of range; the defaults are used", nameof(Classes.NodeSettingOptions));

            return new NodeSettingOptions();
        }
    }
}
