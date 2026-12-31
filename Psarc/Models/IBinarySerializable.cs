using Rocksmith2014PsarcLib.Psarc.Models.Sng;
using System.IO;

namespace Rocksmith2014PsarcLib.Psarc.Models
{
    public interface IBinarySerializable
    {
        IBinarySerializable Read(BinaryReader reader);

        IBinarySerializable Read(BinaryReader reader, SngReaderContext context)
        {
            return Read(reader);
        }
    }
}
