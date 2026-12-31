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
            // Stock charts start with the beat count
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

            if (Version != 1) throw new InvalidDataException("Unsupported SNXR version.");
            if (reserved != 0) throw new InvalidDataException("Invalid SNXR reserved byte.");
            if (instrument > 1) throw new InvalidDataException("Invalid SNXR instrument.");

            IsBass = instrument == 1;

            var minStrings = IsBass ? 4 : 6;
            var maxStrings = IsBass ? 6 : 8;
            if (StringCount < minStrings || StringCount > maxStrings)
                throw new InvalidDataException("Invalid SNXR string count.");

            return this;
        }
    }
}
