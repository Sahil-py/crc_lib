using System;
using System.IO;
using System.Reflection;

namespace crc_plugin
{
    /// <summary>
    /// Loads an external CRC plugin DLL at runtime via reflection.
    /// The DLL must export a public concrete class implementing <see cref="ICrcPlugin"/>.
    /// </summary>
    public static class CrcPluginLoader
    {
        public static ICrcPlugin Load(string dllPath)
        {
            if (dllPath == null) throw new ArgumentNullException(nameof(dllPath));
            if (!File.Exists(dllPath))
                throw new FileNotFoundException("CRC plugin DLL not found.", dllPath);

            // If loading our own DLL (same assembly that defines ICrcPlugin), return built-in CRC-32.
            string asmName = AssemblyName.GetAssemblyName(dllPath).Name;
            if (string.Equals(asmName, typeof(ICrcPlugin).Assembly.GetName().Name,
                    StringComparison.OrdinalIgnoreCase))
                return CrcPluginFactory.Crc32();

            Assembly asm       = Assembly.LoadFrom(dllPath);
            string   ifaceName = typeof(ICrcPlugin).FullName;

            foreach (Type t in asm.GetExportedTypes())
            {
                if (t.IsAbstract || t.IsInterface) continue;
                bool implements = Array.Exists(t.GetInterfaces(),
                    i => string.Equals(i.FullName, ifaceName, StringComparison.Ordinal));
                if (!implements) continue;

                object raw = Activator.CreateInstance(t);
                return new ReflectionCrcProxy(raw, t);
            }

            throw new InvalidOperationException(
                $"No type implementing ICrcPlugin found in '{Path.GetFileName(dllPath)}'.");
        }

        // ── Reflection proxy ────────────────────────────────────────────────
        private sealed class ReflectionCrcProxy : ICrcPlugin
        {
            private readonly object     _inner;
            private readonly MethodInfo _compute2, _compute1, _verify;
            private readonly string     _algo, _version;

            internal ReflectionCrcProxy(object inner, Type t)
            {
                _inner   = inner;
                _algo    = t.GetProperty("AlgorithmName")?.GetValue(inner) as string ?? "?";
                _version = t.GetProperty("PluginVersion") ?.GetValue(inner) as string ?? "?";
                _compute2 = t.GetMethod("Compute", new[] { typeof(byte[]), typeof(int), typeof(int) });
                _compute1 = t.GetMethod("Compute", new[] { typeof(byte[]) });
                _verify   = t.GetMethod("Verify",  new[] { typeof(byte[]), typeof(int), typeof(int), typeof(uint) });
            }

            public string AlgorithmName => _algo;
            public string PluginVersion => _version;

            public uint Compute(byte[] data, int offset, int length)
                => (uint)_compute2.Invoke(_inner, new object[] { data, offset, length });

            public uint Compute(byte[] data)
                => (uint)_compute1.Invoke(_inner, new object[] { data });

            public bool Verify(byte[] data, int offset, int length, uint expected)
                => (bool)_verify.Invoke(_inner, new object[] { data, offset, length, expected });
        }
    }
}
