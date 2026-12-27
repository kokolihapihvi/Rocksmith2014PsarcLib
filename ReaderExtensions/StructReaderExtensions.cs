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
            => reader.ReadStructArray<T>(count, SngReaderContext.Stock);

        public static T[] ReadStructArray<T>(this BinaryReader reader, int count, SngReaderContext context) where T : struct
        {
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

        public static T[] ReadStructArray<T>(this BinaryReader reader, SngReaderContext context, int? recordSize = null) where T : struct
        {
            var count = reader.ReadInt32();
            if (count < 0 || (recordSize is int size &&
                (size <= 0 || count > (reader.BaseStream.Length - reader.BaseStream.Position) / size)))
                throw new InvalidDataException($"Invalid {typeof(T).Name} record count.");

            return reader.ReadStructArray<T>(count, context);
        }

        /// <summary>
        /// Reads a struct from the stream
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reader"></param>
        /// <returns></returns>
        public static T ReadStruct<T>(this BinaryReader reader) where T : struct
            => reader.ReadStruct<T>(SngReaderContext.Stock);

        public static T ReadStruct<T>(this BinaryReader reader, SngReaderContext context) where T : struct
        {
            // Some structs need more advanced logic, for example dynamic length arrays.
            if (typeof(IBinarySerializable).IsAssignableFrom(typeof(T)))
                return (T)((IBinarySerializable)new T()).Read(reader, context);

            var size = Marshal.SizeOf(typeof(T));

            var readBuffer = ArrayPool<byte>.Shared.Rent(size);
            reader.Read(readBuffer, 0, size);

            var handle = GCHandle.Alloc(readBuffer, GCHandleType.Pinned);

            var value = Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());

            handle.Free();
            
            ArrayPool<byte>.Shared.Return(readBuffer);

            return value;
        }
    }
}
