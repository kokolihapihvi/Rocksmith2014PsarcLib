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

        public ExtendedRangeHeader ExtendedRange { get; private set; }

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
                var reader = dcStream.Reader;
                ExtendedRange = reader.ReadStruct<ExtendedRangeHeader>();
                var context = new SngReaderContext(ExtendedRange);

                //Read beats
                BPMs = reader.ReadStructArray<Bpm>(context);

                //Read phrases
                Phrases = reader.ReadStructArray<Phrase>(context);

                //Read chords
                Chords = reader.ReadStructArray<Chord>(context);

                //Read chord notes
                ChordNotes = reader.ReadStructArray<ChordNotes>(context);

                //Read vocals
                Vocals = reader.ReadStructArray<Vocal>(context);

                //Read symbols if there were vocals
                if (Vocals.Length > 0)
                {
                    //Read symbols header
                    SymbolHeaders = reader.ReadStructArray<SymbolsHeader>(context);

                    //Read symbols texture
                    SymbolTextures = reader.ReadStructArray<SymbolsTexture>(context);

                    //Read symbols definition
                    SymbolDefinitions = reader.ReadStructArray<SymbolDefinition>(context);
                }

                //Read phrase iterations
                PhraseIterations = reader.ReadStructArray<PhraseIteration>(context);

                //Read phrase extra info
                PhraseExtraInfo = reader.ReadStructArray<PhraseExtraInfoByLevel>(context);

                //Read linked difficulties
                NLD = reader.ReadStructArray<NLinkedDifficulty>(context);

                //Read actions
                Actions = reader.ReadStructArray<Action>(context);

                //Read events
                Events = reader.ReadStructArray<Event>(context);

                //Read tones switch events
                Tones = reader.ReadStructArray<Tone>(context);

                //Read DNAs
                DNAs = reader.ReadStructArray<Dna>(context);

                //Read sections
                Sections = reader.ReadStructArray<Section>(context);

                //Read arrangements
                Arrangements = reader.ReadStructArray<Arrangement>(context);

                //Read metadata
                Metadata = reader.ReadStruct<Metadata>(context);
            }
        }
    }
}
