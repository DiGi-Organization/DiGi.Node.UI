using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace DiGi.Node.Worker.Classes
{
    /// <summary>
    /// Reads and writes DiGi objects with the DiGi.Core the package brings. The worker has none of its own, so only bytes, texts and types of the runtime cross the border.
    /// <para>DiGi.Core skips an object whose type it does not find, and makes a placeholder for it in some places. So every type is looked up before the first object is made (18 §4.4).</para>
    /// </summary>
    internal sealed class NodePackageSerializer
    {
        private const string AssemblyName_Core = "DiGi.Core";

        private const int BufferBytes = 64 * 1024;

        private const string TypeName_Wrapper = "DiGi.Core.Classes.SerializableObjectWrapper";

        private readonly Lazy<(Type Type, MethodInfo MethodInfo_Read, MethodInfo MethodInfo_Write)> core;
        private readonly NodePackageLoadContext nodePackageLoadContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageSerializer"/> class. DiGi.Core is loaded at the first use, so a step for files alone needs none.
        /// </summary>
        /// <param name="nodePackageLoadContext">The assemblies of the package.</param>
        public NodePackageSerializer(NodePackageLoadContext nodePackageLoadContext)
        {
            this.nodePackageLoadContext = nodePackageLoadContext;
            core = new(LoadCore);
        }

        /// <summary>
        /// Reads the objects of an unpacked artifact.
        /// </summary>
        /// <typeparam name="T">The type every object must have.</typeparam>
        /// <param name="path">The file, a JSON array of objects.</param>
        /// <param name="maxCount">The most objects the caller takes.</param>
        /// <param name="cancellationToken">The token that cancels the reading.</param>
        /// <returns>The objects in their order, or null and why there are none. Nothing was made when a type does not fit.</returns>
        public (List<T>? Values, string? Message) Read<T>(string path, int maxCount, CancellationToken cancellationToken) where T : class
        {
            using FileStream fileStream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferBytes);

            (List<(long Start, int Length, Type Type)>? elements, string? message) = Elements(fileStream, maxCount, cancellationToken);
            if (elements is null)
            {
                return (null, message);
            }

            if (elements.Find(x => !typeof(T).IsAssignableFrom(x.Type)).Type is Type type_Other)
            {
                return (null, string.Concat("It holds an object of the type ", type_Other.FullName, " and not ", typeof(T).FullName));
            }

            List<T> result = new(elements.Count);
            foreach ((long start, int length, Type type) in elements)
            {
                cancellationToken.ThrowIfCancellationRequested();

                // One at a time: a whole artifact may be larger than the longest text of .NET.
                byte[] bytes = new byte[length];
                fileStream.Position = start;
                fileStream.ReadExactly(bytes);

                object? value = Invoke(core.Value.MethodInfo_Read, bytes) is IList { Count: 1 } values ? values[0] : null;
                if (value?.GetType() != type)
                {
                    return (null, string.Concat("DiGi.Core could not make an object of the type ", type.FullName));
                }

                result.Add((T)value);
            }

            return (result, null);
        }

        /// <summary>
        /// Writes an object as JSON.
        /// </summary>
        /// <param name="value">The object, which must be one of the DiGi.Core of the package.</param>
        /// <returns>The UTF-8 text.</returns>
        public byte[] Write(object? value)
        {
            if (!core.Value.Type.IsInstanceOfType(value))
            {
                throw new ArgumentException(string.Concat("An output takes only an ISerializableObject of the DiGi.Core in the package, and not ", value?.GetType().FullName ?? "null", "."), nameof(value));
            }

            return Invoke(core.Value.MethodInfo_Write, value!) is string json ? Encoding.UTF8.GetBytes(json) : throw new InvalidOperationException(string.Concat("The object of the type ", value!.GetType().FullName, " could not be written."));
        }

        // What a constructor of the package throws is the error the user needs, not that it was called by its name.
        private static object? Invoke(MethodInfo methodInfo, object value)
        {
            try
            {
                return methodInfo.Invoke(null, [value]);
            }
            catch (TargetInvocationException exception)
            {
                Exception exception_Inner = exception;
                while (exception_Inner is TargetInvocationException && exception_Inner.InnerException is not null)
                {
                    exception_Inner = exception_Inner.InnerException;
                }

                ExceptionDispatchInfo.Throw(exception_Inner);
                throw;
            }
        }

        // Finds the objects in the file and the type of each, and looks every type in it up. No code of a type runs for that.
        private (List<(long Start, int Length, Type Type)>? Elements, string? Message) Elements(FileStream fileStream, int maxCount, CancellationToken cancellationToken)
        {
            Dictionary<string, Type?> types = new(StringComparer.Ordinal);
            List<(long Start, int Length, Type Type)> result = [];

            byte[] buffer = new byte[BufferBytes];
            int length = 0;
            long offset = 0;
            JsonReaderState jsonReaderState = default;

            long start = 0;
            Type? type_Element = null;
            bool isTypeNext = false;
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int read = fileStream.Read(buffer, length, buffer.Length - length);
                length += read;
                Utf8JsonReader utf8JsonReader = new(new ReadOnlySpan<byte>(buffer, 0, length), read == 0, jsonReaderState);
                while (utf8JsonReader.Read())
                {
                    int depth = utf8JsonReader.CurrentDepth;
                    if (isTypeNext)
                    {
                        isTypeNext = false;
                        string typeName = (utf8JsonReader.TokenType == JsonTokenType.String ? utf8JsonReader.GetString() : null) ?? string.Empty;
                        if (!types.TryGetValue(typeName, out Type? type))
                        {
                            type = FindType(typeName);
                            types[typeName] = type;
                        }

                        if (type is null)
                        {
                            return (null, string.Concat("The package has no type ", typeName));
                        }

                        // The array is at 0, an element at 1, its members at 2.
                        type_Element = depth == 2 ? type : type_Element;
                        continue;
                    }

                    switch (utf8JsonReader.TokenType)
                    {
                        case JsonTokenType.PropertyName:
                            isTypeNext = utf8JsonReader.ValueTextEquals("_type"u8);
                            break;

                        case JsonTokenType.StartObject when depth == 1:
                            start = offset + utf8JsonReader.TokenStartIndex;
                            type_Element = null;
                            break;

                        case JsonTokenType.EndObject when depth == 1:
                            if (type_Element is null)
                            {
                                return (null, "It holds an object without a type");
                            }

                            if (result.Count == maxCount)
                            {
                                return (null, "It holds more objects than one");
                            }

                            result.Add((start, checked((int)(offset + utf8JsonReader.BytesConsumed - start)), type_Element));
                            break;

                        case JsonTokenType.StartArray when depth == 0:
                        case JsonTokenType.EndArray when depth == 0:
                            break;

                        default:
                            if (depth < 2)
                            {
                                return (null, "It is not a list of objects");
                            }

                            break;
                    }
                }

                jsonReaderState = utf8JsonReader.CurrentState;
                int consumed = (int)utf8JsonReader.BytesConsumed;
                offset += consumed;
                length -= consumed;
                if (read == 0)
                {
                    return (result, null);
                }

                Buffer.BlockCopy(buffer, consumed, buffer, 0, length);
                if (length == buffer.Length)
                {
                    // A token that is longer than the buffer. The tray checked how long one may be.
                    Array.Resize(ref buffer, buffer.Length * 2);
                }
            }
        }

        // The type as DiGi.Core will find it: in the assembly its name says, and only when the package brings that one.
        private Type? FindType(string typeName)
        {
            try
            {
                Type? result = Type.GetType(typeName, x => nodePackageLoadContext.LoadFromAssemblyName(new AssemblyName(x.Name!)), (assembly, name, ignoreCase) => assembly?.GetType(name, false, ignoreCase), false);
                return result is { IsAbstract: false, ContainsGenericParameters: false } && nodePackageLoadContext.Contains(result.Assembly) && core.Value.Type.IsAssignableFrom(result) && result.FullName != TypeName_Wrapper ? result : null;
            }
            catch (Exception exception) when (exception is ArgumentException or IOException or BadImageFormatException or TypeLoadException)
            {
                return null;
            }
        }

        private (Type Type, MethodInfo MethodInfo_Read, MethodInfo MethodInfo_Write) LoadCore()
        {
            Assembly assembly = nodePackageLoadContext.LoadFromAssemblyName(new AssemblyName(AssemblyName_Core));
            Type? type = assembly.GetType("DiGi.Core.Interfaces.ISerializableObject");
            Type? type_Convert = assembly.GetType("DiGi.Core.Convert");
            if (type is null || type_Convert is null || !nodePackageLoadContext.Contains(assembly))
            {
                throw new InvalidOperationException("The DiGi.Core of the package is not one the worker can use.");
            }

            MethodInfo? methodInfo_Read = Array.Find(type_Convert.GetMethods(BindingFlags.Public | BindingFlags.Static), x => x.Name == "ToDiGi" && x.IsGenericMethodDefinition && x.GetParameters().Select(y => y.ParameterType).SequenceEqual([typeof(byte[])]));
            MethodInfo? methodInfo_Write = type_Convert.GetMethod("ToSystem_String", BindingFlags.Public | BindingFlags.Static, [type]);
            return methodInfo_Read is null || methodInfo_Write is null
                ? throw new InvalidOperationException("The DiGi.Core of the package is not one the worker can use.")
                : (type, methodInfo_Read.MakeGenericMethod(type), methodInfo_Write);
        }
    }
}
