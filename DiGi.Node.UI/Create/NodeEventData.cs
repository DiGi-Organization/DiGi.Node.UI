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
        /// Reads events.json. A missing file gives nothing read yet; a file that cannot be read or that is not a JSON object is logged at Error and gives the same.
        /// </summary>
        /// <param name="path">The path of the file.</param>
        /// <returns>What was read before; never null. Its NodeId is empty when nothing was read.</returns>
        public static NodeEventData NodeEventData(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return new NodeEventData(Guid.Empty, null, 0, null);
            }

            try
            {
                if (JsonNode.Parse(File.ReadAllText(path)) is JsonObject jsonObject)
                {
                    return new NodeEventData(jsonObject);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException or ArgumentException or NotSupportedException or InvalidCastException)
            {
            }

            DiGi.Serilog.Modify.Log(typeof(Create).Assembly, DiGi.Serilog.Enums.LogEventLevel.Error, "{Type}: the events file is damaged; it is started again", nameof(Classes.NodeEventData));

            return new NodeEventData(Guid.Empty, null, 0, null);
        }
    }
}
