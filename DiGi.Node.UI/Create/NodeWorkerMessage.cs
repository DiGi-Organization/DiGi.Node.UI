using DiGi.Node.Enums;
using DiGi.Node.Runtime.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using System;
using System.Text;
using System.Text.Json;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads a line of the worker. Job code can write anything there, so every member is checked and every text has a limit.
        /// </summary>
        /// <param name="line">The line, or null.</param>
        /// <returns>The message, or null when the line is not one the worker writes.</returns>
        public static Classes.NodeWorkerMessage? NodeWorkerMessage(string? line)
        {
            if (string.IsNullOrEmpty(line))
            {
                return null;
            }

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(line);
                JsonElement jsonElement = jsonDocument.RootElement;
                if (jsonElement.ValueKind != JsonValueKind.Object)
                {
                    return null;
                }

                string? message = text(WorkerMessage.Message);
                string? json = text(WorkerMessage.Json);
                switch (text(WorkerMessage.Type))
                {
                    case WorkerMessage.Started:
                        // Compared before the cast, which would cut a large number down to a valid one.
                        long? sandbox = number(WorkerMessage.Sandbox);
                        return sandbox is (long)NodeSandboxMode.AppContainer or (long)NodeSandboxMode.Lpac
                            ? new Classes.NodeWorkerMessage() { NodeWorkerMessageType = NodeWorkerMessageType.Started, NodeSandboxMode = (NodeSandboxMode)sandbox }
                            : null;

                    case WorkerMessage.Progress:
                        long? total = number(WorkerMessage.Total);
                        return number(WorkerMessage.Current) is long current && current >= 0 && total is not < 0
                            ? new Classes.NodeWorkerMessage() { NodeWorkerMessageType = NodeWorkerMessageType.Progress, Current = current, Total = total, Message = Query.TruncatedUtf8(message, DiGi.Node.Constants.Limit.LogLineLength) }
                            : null;

                    case WorkerMessage.Log:
                        long level = number(WorkerMessage.Level) ?? 0;
                        return message is not null && level is >= (long)NodeLogLevel.Debug and <= (long)NodeLogLevel.Error
                            ? new Classes.NodeWorkerMessage() { NodeWorkerMessageType = NodeWorkerMessageType.Log, NodeLogLevel = (NodeLogLevel)level, Message = Query.TruncatedUtf8(message, DiGi.Node.Constants.Limit.LogLineLength) }
                            : null;

                    case WorkerMessage.Checkpoint:
                        return number(WorkerMessage.Id) is long id && json is not null && isJson(json, DiGi.Node.Constants.Limit.CheckpointJsonBytes)
                            ? new Classes.NodeWorkerMessage() { NodeWorkerMessageType = NodeWorkerMessageType.Checkpoint, Id = id, Json = json }
                            : null;

                    case WorkerMessage.Result:
                        return json is null || isJson(json, DiGi.Node.Constants.Limit.ResultJsonBytes)
                            ? new Classes.NodeWorkerMessage() { NodeWorkerMessageType = NodeWorkerMessageType.Result, Json = json }
                            : null;

                    case WorkerMessage.Output:
                        // The name of the file is judged with the output itself, where the user gets a reason.
                        string? fileName = text(WorkerMessage.FileName);
                        string? mediaType = text(WorkerMessage.MediaType);
                        return DiGi.Node.Query.IsPortName(text(WorkerMessage.Name)) && number(WorkerMessage.Id) is >= 0 and < WorkerMessage.OutputFiles && (fileName is null) == (mediaType is null) && !(fileName?.Length > DiGi.Node.Constants.Limit.ArtifactFileNameLength) && (mediaType is null || DiGi.Node.Query.IsMediaType(mediaType))
                            ? new Classes.NodeWorkerMessage() { NodeWorkerMessageType = NodeWorkerMessageType.Output, Name = text(WorkerMessage.Name), Id = number(WorkerMessage.Id)!.Value, FileName = fileName, MediaType = mediaType }
                            : null;

                    case WorkerMessage.Error:
                        bool isOutOfMemory = jsonElement.TryGetProperty(WorkerMessage.OutOfMemory, out JsonElement jsonElement_OutOfMemory) && jsonElement_OutOfMemory.ValueKind == JsonValueKind.True;
                        return new Classes.NodeWorkerMessage()
                        {
                            NodeWorkerMessageType = NodeWorkerMessageType.Error,
                            ErrorType = Query.TruncatedUtf8(text(WorkerMessage.ErrorType), DiGi.Node.Constants.Limit.LogLineLength),
                            Message = Query.TruncatedUtf8(message, DiGi.Node.Constants.Limit.ErrorMessageBytes),
                            IsOutOfMemory = isOutOfMemory,
                        };

                    default:
                        return null;
                }

                // A member of another kind counts as broken, a missing one as null.
                string? text(string name)
                {
                    return jsonElement.TryGetProperty(name, out JsonElement jsonElement_Member) && jsonElement_Member.ValueKind != JsonValueKind.Null ? jsonElement_Member.GetString() : null;
                }

                long? number(string name)
                {
                    return jsonElement.TryGetProperty(name, out JsonElement jsonElement_Member) && jsonElement_Member.ValueKind != JsonValueKind.Null ? jsonElement_Member.GetInt64() : null;
                }
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException)
            {
                return null;
            }

            static bool isJson(string json, int bytes)
            {
                if (Encoding.UTF8.GetByteCount(json) > bytes)
                {
                    return false;
                }

                using JsonDocument jsonDocument_Json = JsonDocument.Parse(json);
                return true;
            }
        }
    }
}
