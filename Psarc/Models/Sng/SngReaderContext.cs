namespace Rocksmith2014PsarcLib.Psarc.Models.Sng
{
    public sealed class SngReaderContext(ExtendedRangeHeader header)
    {
        public static SngReaderContext Stock { get; } = new(default);
        public ExtendedRangeHeader Header { get; } = header;

        // Stock chord records always contain six slots, including on bass.
        public int ChordWidth => Header.IsPresent ? Header.StringCount : 6;
    }
}
