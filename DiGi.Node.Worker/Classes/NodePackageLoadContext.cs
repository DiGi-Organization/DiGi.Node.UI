using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace DiGi.Node.Worker.Classes
{
    /// <summary>
    /// Loads the assemblies of one package from the package cache, where a file is named by its hash and keeps its extension: Windows loads no library without one. Only the file map of the manifest decides; no folder is searched.
    /// </summary>
    internal sealed class NodePackageLoadContext : AssemblyLoadContext
    {
        private const string Extension = ".dll";

        private const string Runtime = "DiGi.Node.Runtime";

        private readonly Dictionary<string, string> dictionary = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageLoadContext"/> class.
        /// </summary>
        /// <param name="paths">The place of each file on this computer, by its path in the manifest.</param>
        public NodePackageLoadContext(IReadOnlyDictionary<string, string> paths)
            : base("Package")
        {
            foreach (KeyValuePair<string, string> keyValuePair in paths)
            {
                string name = Path.GetFileName(keyValuePair.Key);

                // Two languages have resource files of one name, told apart by their folder.
                if (name.EndsWith(".resources.dll", StringComparison.OrdinalIgnoreCase))
                {
                    name = string.Concat(Path.GetFileName(Path.GetDirectoryName(keyValuePair.Key)), "/", name);
                }

                dictionary.TryAdd(name, keyValuePair.Value);
            }
        }

        /// <summary>
        /// Gets whether an assembly is one of the package, and not one of .NET or the worker.
        /// </summary>
        /// <param name="assembly">The assembly.</param>
        /// <returns>True when it was loaded from the files of the package.</returns>
        public bool Contains(Assembly assembly)
        {
            return GetLoadContext(assembly) == this;
        }

        /// <summary>
        /// Loads the assembly of the entry point.
        /// </summary>
        /// <param name="fileName">The file name of the assembly in the package.</param>
        /// <returns>The assembly.</returns>
        public Assembly LoadEntry(string fileName)
        {
            return dictionary.TryGetValue(fileName, out string? path) ? LoadFromAssemblyPath(path) : throw new FileNotFoundException("The assembly of the entry point is not in the package.", fileName);
        }

        /// <inheritdoc/>
        protected override Assembly? Load(AssemblyName assemblyName)
        {
            // The contract always comes from the worker, or the interface of the package would be another type than the worker's.
            if (string.Equals(assemblyName.Name, Runtime, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string name = string.Concat(assemblyName.Name, Extension);
            if (!string.IsNullOrEmpty(assemblyName.CultureName))
            {
                name = string.Concat(assemblyName.CultureName, "/", name);
            }

            // What is not in the package comes from .NET, else the load fails with the name of the assembly.
            return dictionary.TryGetValue(name, out string? path) ? LoadFromAssemblyPath(path) : null;
        }

        /// <inheritdoc/>
        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            string name = Path.GetFileName(unmanagedDllName);
            if (!dictionary.TryGetValue(name, out string? path) && !dictionary.TryGetValue(string.Concat(name, Extension), out path))
            {
                return IntPtr.Zero;
            }

            return LoadUnmanagedDllFromPath(path);
        }
    }
}
