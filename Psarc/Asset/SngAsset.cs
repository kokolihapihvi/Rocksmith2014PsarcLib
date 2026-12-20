using Rocksmith2014PsarcLib.Crypto;
using Rocksmith2014PsarcLib.Psarc.Models.Sng;
using Rocksmith2014PsarcLib.ReaderExtensions;
using System;
using System.IO;
using Action = Rocksmith2014PsarcLib.Psarc.Models.Sng.Action;

namespace Rocksmith2014PsarcLib.Psarc.Asset
{
    public class SngAsset : PsarcAsset
    {
        [Flags]
        public enum AssetFlags
        {
            None = 0,
            Compressed = 1,
            Encrypted = 2
        }

        // Native and stock arrangements can share the same PSXR archive.
        public (bool IsBass, int StringCount)? ExtendedRange { get; private set; }

        public Bpm[] BPMs;
        public Phrase[] Phrases;
        public Chord[] Chords;
        public ChordNotes[] ChordNotes;
        public Vocal[] Vocals;
        public SymbolsHeader[] SymbolHeaders;
        public SymbolsTexture[] SymbolTextures;
        public SymbolDefinition[] SymbolDefinitions;
        public PhraseIteration[] PhraseIterations;
        public PhraseExtraInfoByLevel[] PhraseExtraInfo;
        public NLinkedDifficulty[] NLD;
        public Action[] Actions;
        public Event[] Events;
        public Tone[] Tones;
        public Dna[] DNAs;
        public Section[] Sections;
        public Arrangement[] Arrangements;
        public Metadata Metadata;

        public override void ReadFrom(MemoryStream stream)
        {
            base.ReadFrom(stream);

            //Decrypt/uncompress
            using (var dcStream = new DecryptStream(stream, DecryptStream.DecryptMode.SNG, stream.Length))
            {
                ExtendedRange = ReadExtendedRangeHeader(dcStream.Reader);

                //Read beats
                BPMs = dcStream.Reader.ReadStructArray<Bpm>();

                //Read phrases
                Phrases = dcStream.Reader.ReadStructArray<Phrase>();

                // Only native chord templates and chord notes have variable-width records.
                if (ExtendedRange is { } native)
                {
                    var reader = dcStream.Reader;
                    int n = native.StringCount;
                    Chords = ReadRecords(reader, 36 + 6 * n, () => ReadChord(reader, n));
                    ChordNotes = ReadRecords(reader, 396 * n, () => ReadChordNotes(reader, n));
                }
                else
                {
                    Chords = dcStream.Reader.ReadStructArray<Chord>();
                    ChordNotes = dcStream.Reader.ReadStructArray<ChordNotes>();
                }

                //Read vocals
                Vocals = dcStream.Reader.ReadStructArray<Vocal>();

                //Read symbols if there were vocals
                if (Vocals.Length > 0)
                {
                    //Read symbols header
                    SymbolHeaders = dcStream.Reader.ReadStructArray<SymbolsHeader>();

                    //Read symbols texture
                    SymbolTextures = dcStream.Reader.ReadStructArray<SymbolsTexture>();

                    //Read symbols definition
                    SymbolDefinitions = dcStream.Reader.ReadStructArray<SymbolDefinition>();
                }

                //Read phrase iterations
                PhraseIterations = dcStream.Reader.ReadStructArray<PhraseIteration>();

                //Read phrase extra info
                PhraseExtraInfo = dcStream.Reader.ReadStructArray<PhraseExtraInfoByLevel>();

                //Read linked difficulties
                NLD = dcStream.Reader.ReadStructArray<NLinkedDifficulty>();

                //Read actions
                Actions = dcStream.Reader.ReadStructArray<Action>();

                //Read events
                Events = dcStream.Reader.ReadStructArray<Event>();

                //Read tones switch events
                Tones = dcStream.Reader.ReadStructArray<Tone>();

                //Read DNAs
                DNAs = dcStream.Reader.ReadStructArray<Dna>();

                //Read sections
                Sections = dcStream.Reader.ReadStructArray<Section>();

                //Read arrangements
                Arrangements = dcStream.Reader.ReadStructArray<Arrangement>();

                //Read metadata
                Metadata = new Metadata().Read(dcStream.Reader, ExtendedRange?.StringCount);
            }
        }

        private static (bool IsBass, int StringCount)? ReadExtendedRangeHeader(BinaryReader reader)
        {
            const uint snxrMagic = 0x52584e53; // "SNXR", little-endian
            if (reader.ReadUInt32() != snxrMagic)
            {
                reader.BaseStream.Position -= sizeof(uint);
                return null;
            }

            var version = reader.ReadByte();
            var instrument = reader.ReadByte();
            var stringCount = reader.ReadByte();
            var reserved = reader.ReadByte();
            var validWidth = instrument switch
            {
                0 => stringCount is >= 6 and <= 8,
                1 => stringCount is >= 4 and <= 6,
                _ => false
            };
            if (version != 1 || reserved != 0 || !validWidth)
                throw new InvalidDataException("Unsupported RSXR chart header.");

            return (instrument == 1, stringCount);
        }

        private static T[] ReadRecords<T>(BinaryReader reader, int recordSize, Func<T> readRecord)
        {
            var count = reader.ReadInt32();
            var remaining = reader.BaseStream.Length - reader.BaseStream.Position;
            if (count < 0 || count > remaining / recordSize)
                throw new InvalidDataException("Invalid RSXR chord record count.");

            var records = new T[count];
            for (var i = 0; i < records.Length; i++)
                records[i] = readRecord();

            return records;
        }

        private static Chord ReadChord(BinaryReader reader, int stringCount)
        {
            return new Chord
            {
                Mask = reader.ReadUInt32(),
                Frets = reader.ReadBytes(stringCount),
                Fingers = reader.ReadBytes(stringCount),
                Notes = reader.ReadIntArray(stringCount),
                Name = reader.ReadString(32)
            };
        }

        private static ChordNotes ReadChordNotes(BinaryReader reader, int stringCount)
        {
            return new ChordNotes
            {
                NoteMask = reader.ReadIntArray(stringCount),
                BendData = reader.ReadStructArray<BendData>(stringCount),
                SlideTo = reader.ReadBytes(stringCount),
                SlideUnpitchTo = reader.ReadBytes(stringCount),
                Vibrato = reader.ReadShortArray(stringCount)
            };
        }
    }
}
