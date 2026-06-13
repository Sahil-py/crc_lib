using System;

namespace crc_plugin
{
    /// <summary>
    /// Table-driven CRC calculator supporting 8-, 16-, and 32-bit widths.
    /// Use the static factory methods for pre-configured automotive variants.
    /// Implements <see cref="ICrcPlugin"/> via <see cref="AsPlugin"/>.
    /// </summary>
    public sealed class CrcCalculator
    {
        private readonly CrcParameters _p;
        private readonly uint[]        _table;
        private readonly uint          _mask;

        public CrcParameters Parameters => _p;

        public CrcCalculator(CrcParameters parameters)
        {
            if (parameters == null) throw new ArgumentNullException(nameof(parameters));
            if (parameters.Width != 8 && parameters.Width != 16 && parameters.Width != 32)
                throw new ArgumentException("Width must be 8, 16, or 32.", nameof(parameters));

            _p     = parameters;
            _mask  = parameters.Width == 8  ? 0x000000FFu
                   : parameters.Width == 16 ? 0x0000FFFFu
                   :                          0xFFFFFFFFu;
            _table = BuildTable(parameters);
        }

        // ── Compute ───────────────────────────────────────────────────────────

        public uint Compute(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            return Compute(data, 0, data.Length);
        }

        public uint Compute(byte[] data, int offset, int length)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (offset < 0)   throw new ArgumentOutOfRangeException(nameof(offset), "Must be >= 0.");
            if (length < 0)   throw new ArgumentOutOfRangeException(nameof(length), "Must be >= 0.");
            if (offset + length > data.Length)
                throw new ArgumentException("offset + length exceeds array bounds.");

            uint crc      = _p.Init & _mask;
            int  topShift = _p.Width - 8;

            for (int i = offset; i < offset + length; i++)
            {
                byte b        = _p.RefIn ? Reflect8(data[i]) : data[i];
                byte tableIdx = (byte)((crc >> topShift) ^ b);
                crc = ((_table[tableIdx] ^ (crc << 8)) & _mask);
            }

            if (_p.RefOut) crc = ReflectN(crc, _p.Width);
            crc ^= _p.XorOut;
            return crc & _mask;
        }

        /// <summary>Wrap this calculator as an <see cref="ICrcPlugin"/>.</summary>
        public ICrcPlugin AsPlugin() => new CrcPluginAdapter(this);

        // ── Pre-configured factory methods ────────────────────────────────────

        /// <summary>CRC-8/SAE-J1850 (ISO 15765, UDS). poly=0x1D, init=0xFF, xorOut=0xFF</summary>
        public static CrcCalculator Crc8J1850()
            => new CrcCalculator(new CrcParameters(8, 0x1D, 0xFF, false, false, 0xFF, "CRC-8/SAE-J1850"));

        /// <summary>CRC-8/AUTOSAR. poly=0x2F, init=0xFF, xorOut=0xFF</summary>
        public static CrcCalculator Crc8Autosar()
            => new CrcCalculator(new CrcParameters(8, 0x2F, 0xFF, false, false, 0xFF, "CRC-8/AUTOSAR"));

        /// <summary>CRC-16/CCITT-FALSE. poly=0x1021, init=0xFFFF, no reflection</summary>
        public static CrcCalculator Crc16CcittFalse()
            => new CrcCalculator(new CrcParameters(16, 0x1021, 0xFFFF, false, false, 0x0000, "CRC-16/CCITT-FALSE"));

        /// <summary>CRC-16/MCRF4XX (reflected CCITT). poly=0x1021, refIn/Out=true</summary>
        public static CrcCalculator Crc16Mcrf4Xx()
            => new CrcCalculator(new CrcParameters(16, 0x1021, 0xFFFF, true, true, 0x0000, "CRC-16/MCRF4XX"));

        /// <summary>CRC-32/ISO-HDLC (standard CRC-32 / PKzip / Ethernet). poly=0x04C11DB7</summary>
        public static CrcCalculator Crc32()
            => new CrcCalculator(new CrcParameters(32, 0x04C11DB7, 0xFFFFFFFF, true, true, 0xFFFFFFFF, "CRC-32/ISO-HDLC"));

        /// <summary>CRC-32/AUTOSAR (AUTOSAR CRC library CRC32P4). poly=0xF4ACFB13</summary>
        public static CrcCalculator Crc32Autosar()
            => new CrcCalculator(new CrcParameters(32, 0xF4ACFB13, 0xFFFFFFFF, true, true, 0xFFFFFFFF, "CRC-32/AUTOSAR"));

        // ── Table construction ────────────────────────────────────────────────

        private static uint[] BuildTable(CrcParameters p)
        {
            var  table  = new uint[256];
            int  topBit = 1 << (p.Width - 1);
            uint mask   = p.Width == 8  ? 0xFFu
                        : p.Width == 16 ? 0xFFFFu
                        :                 0xFFFFFFFFu;

            for (int i = 0; i < 256; i++)
            {
                uint crc = (uint)(i << (p.Width - 8));
                for (int bit = 0; bit < 8; bit++)
                    crc = ((crc & (uint)topBit) != 0) ? ((crc << 1) ^ p.Poly) & mask : (crc << 1) & mask;
                table[i] = crc;
            }
            return table;
        }

        private static byte Reflect8(byte b)
        {
            byte r = 0;
            for (int i = 0; i < 8; i++, b >>= 1)
                r = (byte)((r << 1) | (b & 1));
            return r;
        }

        private static uint ReflectN(uint value, int bits)
        {
            uint r = 0;
            for (int i = 0; i < bits; i++, value >>= 1)
                r = (r << 1) | (value & 1u);
            return r;
        }
    }
}
