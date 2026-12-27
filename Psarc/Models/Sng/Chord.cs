using Rocksmith2014PsarcLib.ReaderExtensions;
using System.IO;

namespace Rocksmith2014PsarcLib.Psarc.Models.Sng
{
    public struct Chord : IBinarySerializable
    {
        public uint Mask;
        public byte[] Frets;
        public byte[] Fingers;
        public int[] Notes;
        public string Name;

        internal static int RecordSize(SngReaderContext context) => 36 + 6 * context.ChordWidth;

        public IBinarySerializable Read(BinaryReader reader) => Read(reader, SngReaderContext.Stock);

        public IBinarySerializable Read(BinaryReader reader, SngReaderContext context)
        {
            var width = context.ChordWidth;
            Mask = reader.ReadUInt32();
            Frets = reader.ReadBytes(width);
            Fingers = reader.ReadBytes(width);
            Notes = reader.ReadIntArray(width);
            Name = reader.ReadString(32);
            return this;
        }
    }
}
