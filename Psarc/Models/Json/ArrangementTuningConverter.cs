using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using ArrangementTuning = Rocksmith2014PsarcLib.Psarc.Models.Json.SongArrangement.ArrangementAttributes.ArrangementTuning;

namespace Rocksmith2014PsarcLib.Psarc.Models.Json
{
    internal class ArrangementTuningConverter : JsonConverter<ArrangementTuning>
    {
        public override ArrangementTuning? ReadJson(JsonReader reader, Type objectType, ArrangementTuning? existingValue,
            bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;

            var json = JObject.Load(reader);
            var count = json.Properties().Count(p => IsStringOffset(p.Name));
            var offsets = new int[count];

            // The strings can appear in any order in the manifest
            for (var i = 0; i < count; i++)
            {
                var offset = json.GetValue($"string{i}", StringComparison.OrdinalIgnoreCase);
                if (offset?.Type != JTokenType.Integer)
                    throw new JsonSerializationException($"Invalid tuning offset for string{i}");

                offsets[i] = offset.ToObject<int>(serializer);
            }

            return new ArrangementTuning
            {
                Offsets = offsets
            };
        }

        private static bool IsStringOffset(string name)
        {
            const string prefix = "string";
            if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;

            return int.TryParse(name.Substring(prefix.Length), out _);
        }

        public override void WriteJson(JsonWriter writer, ArrangementTuning? value, JsonSerializer serializer)
        {
            throw new NotSupportedException();
        }
    }
}
