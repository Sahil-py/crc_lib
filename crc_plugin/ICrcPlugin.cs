namespace crc_plugin
{
    /// <summary>
    /// Plugin interface for CRC calculation.
    /// Built-in implementations are obtained via <see cref="CrcPluginFactory"/>.
    /// External DLL plugins must export a public class implementing this interface.
    /// </summary>
    public interface ICrcPlugin
    {
        string AlgorithmName { get; }
        string PluginVersion { get; }

        uint Compute(byte[] data, int offset, int length);
        uint Compute(byte[] data);
        bool Verify(byte[] data, int offset, int length, uint expectedCrc);
    }
}
