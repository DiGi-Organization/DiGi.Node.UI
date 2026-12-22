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
        /// Reads the identity file of a paired machine. A file that cannot be read or that is not a JSON object is logged at Error and treated as absent.
        /// </summary>
        /// <param name="path">The path of the identity file.</param>
        /// <returns>The identity, or null when there is no usable file, so the machine is not paired.</returns>
        public static NodeIdentity? NodeIdentity(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return null;
            }

            try
            {
                if (Query.FileText(path) is string text && JsonNode.Parse(text) is JsonObject jsonObject)
                {
                    return new NodeIdentity(jsonObject);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException or ArgumentException)
            {
            }

            DiGi.Serilog.Modify.Log(typeof(Create).Assembly, DiGi.Serilog.Enums.LogEventLevel.Error, "{Type}: the identity file is damaged; the machine counts as not paired", nameof(Classes.NodeIdentity));

            return null;
        }
    }
}
