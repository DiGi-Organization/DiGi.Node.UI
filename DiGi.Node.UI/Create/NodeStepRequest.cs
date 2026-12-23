using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the input of a claimed job as the one of a step.
        /// </summary>
        /// <param name="inputJson">The input as JSON text, or null.</param>
        /// <returns>The parameters and inputs of the step, or null when the text is not one.</returns>
        internal static DiGi.Node.Classes.NodeStepRequest? NodeStepRequest(string? inputJson)
        {
            try
            {
                return inputJson is not null && JsonNode.Parse(inputJson) is JsonObject jsonObject ? new DiGi.Node.Classes.NodeStepRequest(jsonObject) : null;
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException or ArgumentException or NotSupportedException)
            {
                return null;
            }
        }
    }
}
