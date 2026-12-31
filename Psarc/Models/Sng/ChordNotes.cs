using Rocksmith2014PsarcLib.ReaderExtensions;
using System.IO;

namespace Rocksmith2014PsarcLib.Psarc.Models.Sng
{
    public struct ChordNotes : IBinarySerializable
    {
        public int[] NoteMask;
        public BendData[] BendData;
        public byte[] SlideTo;
        public byte[] SlideUnpitchTo;
        public short[] Vibrato;

        public IBinarySerializable Read(BinaryReader reader)
        {
            return Read(reader, SngReaderContext.Stock);
        }

        public IBinarySerializable Read(BinaryReader reader, SngReaderContext context)
        {
            var width = context.ChordWidth;

            NoteMask = reader.ReadIntArray(width);
            BendData = reader.ReadStructArray<BendData>(width, context);
            SlideTo = reader.ReadBytes(width);
            SlideUnpitchTo = reader.ReadBytes(width);
            Vibrato = reader.ReadShortArray(width);

            return this;
        }
    }
}
