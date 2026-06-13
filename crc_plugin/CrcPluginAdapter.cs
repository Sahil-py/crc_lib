using System;

namespace crc_plugin
{
    /// <summary>
    /// Wraps a <see cref="CrcCalculator"/> as an <see cref="ICrcPlugin"/>.
    /// Obtain instances via <see cref="CrcPluginFactory"/> or <see cref="CrcCalculator.AsPlugin"/>.
    /// </summary>
    public sealed class CrcPluginAdapter : ICrcPlugin
    {
        private readonly CrcCalculator _calc;

        public string AlgorithmName => _calc.Parameters.Name;
        public string PluginVersion => "1.0.0";

        public CrcPluginAdapter(CrcCalculator calculator)
        {
            if (calculator == null) throw new ArgumentNullException(nameof(calculator));
            _calc = calculator;
        }

        public uint Compute(byte[] data, int offset, int length)
            => _calc.Compute(data, offset, length);

        public uint Compute(byte[] data)
            => _calc.Compute(data);

        public bool Verify(byte[] data, int offset, int length, uint expectedCrc)
            => _calc.Compute(data, offset, length) == expectedCrc;
    }
}
