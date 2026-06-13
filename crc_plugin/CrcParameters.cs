namespace crc_plugin
{
    /// <summary>
    /// Full "model" description of a CRC algorithm (per the RevEng CRC catalogue).
    /// </summary>
    public sealed class CrcParameters
    {
        public string Name   { get; }
        public int    Width  { get; }   // 8, 16, or 32
        public uint   Poly   { get; }   // generator polynomial (normal / non-reflected form)
        public uint   Init   { get; }   // initial register value
        public bool   RefIn  { get; }   // reflect each input byte before processing
        public bool   RefOut { get; }   // reflect the final register before XorOut
        public uint   XorOut { get; }   // final XOR mask

        public CrcParameters(int width, uint poly, uint init, bool refIn, bool refOut, uint xorOut, string name = "")
        {
            Width  = width;
            Poly   = poly;
            Init   = init;
            RefIn  = refIn;
            RefOut = refOut;
            XorOut = xorOut;
            Name   = name ?? string.Empty;
        }
    }
}
