#:project ../Rocksmith2014PsarcLib.csproj
#:property PublishAot=false

// Run with dotnet run --file tests/ExtendedRange.cs. All inputs are synthetic.
using System.IO.Compression;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Rocksmith2014PsarcLib.Psarc.Asset;
using Rocksmith2014PsarcLib.Psarc.Models.Json;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

static MemoryStream Chart(int strings, bool bass, bool native, int? tuningCount = null, int chordCount = 1)
{
    var width = native ? strings : 6;
    using var body = new MemoryStream();
    using var writer = new BinaryWriter(body);
    if (native)
    {
        writer.Write("SNXR"u8);
        writer.Write((byte)1);
        writer.Write((byte)(bass ? 1 : 0));
        writer.Write((byte)strings);
        writer.Write((byte)0);
    }
    writer.Write(0); // beats
    writer.Write(0); // phrases
    writer.Write(chordCount);
    writer.Write(new byte[36 + 6 * width]);
    writer.Write(1); // chord notes
    writer.Write(new byte[396 * width - 2]);
    writer.Write((short)17); // vibrato on the last string
    writer.Write(new byte[40]); // empty arrays through arrangements
    writer.Write(new byte[79]); // metadata through song length
    writer.Write(tuningCount ?? strings);
    writer.Write(new byte[2 * strings]);
    writer.Write(new byte[8]);
    writer.Write(3); // max difficulty

    var stream = new MemoryStream();
    using var wrapper = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true);
    wrapper.Write(0x4a);
    wrapper.Write(1); // compressed, plain
    wrapper.Write(new byte[16]);
    wrapper.Write((int)body.Length);
    using (var zlib = new ZLibStream(stream, CompressionLevel.Optimal, leaveOpen: true))
        body.WriteTo(zlib);
    wrapper.Write(new byte[56]);
    stream.Position = 0;
    return stream;
}

var asset = new SngAsset();
foreach (var (strings, bass, native) in new[] {
    (7, false, true), (4, true, false), (8, false, true),
    (5, true, true), (6, true, true), (6, false, false) })
{
    using var stream = Chart(strings, bass, native);
    asset.ReadFrom(stream);
    Check(asset.ExtendedRange.IsPresent == native, "Header carried over between charts");
    var width = native ? strings : 6;
    Check(asset.Chords.Single().Notes.Length == width, "Chord width");
    Check(asset.ChordNotes.Single().Vibrato.Length == width && asset.ChordNotes[0].Vibrato[^1] == 17, "Chord notes");
    Check(asset.Metadata.Tuning.Length == strings && asset.Metadata.MaxDifficulty == 3, "Metadata alignment");
}

foreach (var bad in new[] { Chart(9, false, true), Chart(7, false, true, int.MaxValue),
                            Chart(5, true, true, chordCount: int.MaxValue) })
{
    using (bad)
    {
        try { asset.ReadFrom(bad); }
        catch (InvalidDataException) { continue; }
        throw new Exception("Accepted an invalid width or count");
    }
}

var attributes = JsonConvert.DeserializeObject<SongArrangement.ArrangementAttributes>("""
    {
        "ExtendedRange": { "Version": 1 },
        "SongAsset": "urn:application:physx-terrain:lead",
        "SongXml": "urn:application:xml:showlights",
        "Tuning": { "string0": 0, "string1": 0, "string2": 0, "string3": 0,
                    "string4": 0, "string5": 0, "string6": -1, "string7": 2 }
    }
    """)!;
Check(attributes.ExtendedRange?.Version == 1, "Missing marker");
Check(attributes.ChartPath == "songs/bin/generic/lead.tpx", "Shared package chart path");
Check(attributes.Tuning.String6 == -1 && attributes.Tuning.String7 == 2, "Extra strings");

var bassTuning = JsonConvert.DeserializeObject<SongArrangement.ArrangementAttributes.ArrangementTuning>(
    """{"string0":-2,"string1":0,"string2":0,"string3":0,"string4":0}""")!;
Check(JObject.FromObject(bassTuning).Count == 5, "Unexpected extra bass string");
Console.WriteLine("Extended range checks passed.");
