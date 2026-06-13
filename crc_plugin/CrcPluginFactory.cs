namespace crc_plugin
{
    /// <summary>
    /// Returns built-in <see cref="ICrcPlugin"/> instances for common automotive CRC variants.
    /// </summary>
    public static class CrcPluginFactory
    {
        public static ICrcPlugin Crc8J1850()      => CrcCalculator.Crc8J1850().AsPlugin();
        public static ICrcPlugin Crc8Autosar()    => CrcCalculator.Crc8Autosar().AsPlugin();
        public static ICrcPlugin Crc16CcittFalse()=> CrcCalculator.Crc16CcittFalse().AsPlugin();
        public static ICrcPlugin Crc16Mcrf4Xx()   => CrcCalculator.Crc16Mcrf4Xx().AsPlugin();
        public static ICrcPlugin Crc32()          => CrcCalculator.Crc32().AsPlugin();
        public static ICrcPlugin Crc32Autosar()   => CrcCalculator.Crc32Autosar().AsPlugin();
    }
}
