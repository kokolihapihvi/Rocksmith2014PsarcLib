namespace Rocksmith2014PsarcLib.Psarc.Models.Sng
{
    public class SngReaderContext
    {
        public static SngReaderContext Stock { get; } = new SngReaderContext(default);

        public ExtendedRangeHeader Header { get; }

        // Stock bass charts also have six slots per chord
        public int ChordWidth => Header.IsPresent ? Header.StringCount : 6;

        public SngReaderContext(ExtendedRangeHeader header)
        {
            Header = header;
        }
    }
}
