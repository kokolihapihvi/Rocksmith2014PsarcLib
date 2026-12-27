using System.IO;

namespace Rocksmith2014PsarcLib.Psarc.Models.Sng
{
    public struct ExtendedRangeHeader : IBinarySerializable
    {
        public bool IsPresent => StringCount != 0;
        public byte Version { get; private set; }
        public bool IsBass { get; private set; }
        public byte StringCount { get; private set; }

        public IBinarySerializable Read(BinaryReader reader)
        {
            // Stock charts start directly with the beat count.
            const uint magic = 0x52584e53; // "SNXR", little-endian
            if (reader.ReadUInt32() != magic)
            {
                reader.BaseStream.Position -= sizeof(uint);
                return default(ExtendedRangeHeader);
            }

            Version = reader.ReadByte();
            var instrument = reader.ReadByte();
            StringCount = reader.ReadByte();
            var reserved = reader.ReadByte();
            var validWidth = instrument switch
            {
                0 => StringCount is >= 6 and <= 8,
                1 => StringCount is >= 4 and <= 6,
                _ => false
            };
            if (Version != 1 || reserved != 0 || !validWidth)
                throw new InvalidDataException("Unsupported RSXR chart header.");

            IsBass = instrument == 1;
            return this;
        }
    }
}
