using System.Buffers;
using Rocksmith2014PsarcLib.Psarc.Models;
using Rocksmith2014PsarcLib.Psarc.Models.Sng;
using System.IO;
using System.Runtime.InteropServices;

namespace Rocksmith2014PsarcLib.ReaderExtensions
{
    public static class StructReaderExtensions
    {
        /// <summary>
        /// Reads count structs from the stream
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reader"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public static T[] ReadStructArray<T>(this BinaryReader reader, int count) where T : struct
        {
            return reader.ReadStructArray<T>(count, SngReaderContext.Stock);
        }

        /// <summary>
        /// Reads count structs from the stream
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reader"></param>
        /// <param name="count"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public static T[] ReadStructArray<T>(this BinaryReader reader, int count, SngReaderContext context) where T : struct
        {
            if (count < 0) throw new InvalidDataException("Negative struct count.");

            // Each struct takes at least one byte
            var stream = reader.BaseStream;
            if (stream.CanSeek && count > stream.Length - stream.Position)
                throw new InvalidDataException("Struct count exceeds the remaining data.");

            var arr = new T[count];

            for (var i = 0; i < arr.Length; i++)
            {
                arr[i] = reader.ReadStruct<T>(context);
            }

            return arr;
        }

        /// <summary>
        /// Reads first 4 bytes as n, then reads n structs from the stream
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reader"></param>
        /// <returns></returns>
        public static T[] ReadStructArray<T>(this BinaryReader reader) where T : struct
        {
            return reader.ReadStructArray<T>(SngReaderContext.Stock);
        }

        /// <summary>
        /// Reads first 4 bytes as n, then reads n structs from the stream
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reader"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public static T[] ReadStructArray<T>(this BinaryReader reader, SngReaderContext context) where T : struct
        {
            var count = reader.ReadInt32();

            return reader.ReadStructArray<T>(count, context);
        }

        /// <summary>
        /// Reads a struct from the stream
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reader"></param>
        /// <returns></returns>
        public static T ReadStruct<T>(this BinaryReader reader) where T : struct
        {
            return reader.ReadStruct<T>(SngReaderContext.Stock);
        }

        /// <summary>
        /// Reads a struct from the stream
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reader"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public static T ReadStruct<T>(this BinaryReader reader, SngReaderContext context) where T : struct
        {
            T _struct;

            //Some structs need more advanced logic, for example dynamic length arrays
            if (typeof(IBinarySerializable).IsAssignableFrom(typeof(T)))
            {
                _struct = new T();
                return (T)((IBinarySerializable)_struct).Read(reader, context);
            }

            var size = Marshal.SizeOf(typeof(T));

            var readBuffer = ArrayPool<byte>.Shared.Rent(size);
            reader.Read(readBuffer, 0, size);

            var handle = GCHandle.Alloc(readBuffer, GCHandleType.Pinned);

            _struct = Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());

            handle.Free();
            
            ArrayPool<byte>.Shared.Return(readBuffer);

            return _struct;
        }
    }
}
