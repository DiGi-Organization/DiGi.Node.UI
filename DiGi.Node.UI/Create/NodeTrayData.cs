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
        /// Reads state.json. A missing file gives the empty state; a file that cannot be read or that is not a JSON object is logged at Error and gives the empty state too.
        /// </summary>
        /// <param name="path">The path of the file.</param>
        /// <returns>What the tray remembers; never null.</returns>
        public static NodeTrayData NodeTrayData(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return new NodeTrayData(false, null);
            }

            try
            {
                if (JsonNode.Parse(File.ReadAllText(path)) is JsonObject jsonObject)
                {
                    return new NodeTrayData(jsonObject);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException or ArgumentException)
            {
            }

            DiGi.Serilog.Modify.Log(typeof(Create).Assembly, DiGi.Serilog.Enums.LogEventLevel.Error, "{Type}: the state file is damaged; it is started again", nameof(Classes.NodeTrayData));

            return new NodeTrayData(false, null);
        }
    }
}
