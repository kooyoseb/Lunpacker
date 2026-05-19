using System;
using System.IO;
using System.Text;

namespace Lunpacker
{
    public static class LunparkCodec
    {
        private static readonly byte[] Magic = new byte[] { (byte)'L', (byte)'U', (byte)'N', (byte)'P', (byte)'A', (byte)'R', (byte)'K' };
        private const byte FormatVersion = 1;
        private const byte CipherXor = 1;

        public static byte[] PackJson(string json)
        {
            if (json == null)
            {
                throw new ArgumentNullException(nameof(json));
            }

            return PackJsonBytes(Encoding.UTF8.GetBytes(json));
        }

        public static byte[] PackJsonBytes(byte[] jsonBytes)
        {
            if (jsonBytes == null)
            {
                throw new ArgumentNullException(nameof(jsonBytes));
            }

            var encrypted = ApplyXor(jsonBytes);
            using (var output = new MemoryStream())
            {
                output.Write(Magic, 0, Magic.Length);
                output.WriteByte(FormatVersion);
                output.WriteByte(CipherXor);
                WriteInt32(output, encrypted.Length);
                output.Write(encrypted, 0, encrypted.Length);
                return output.ToArray();
            }
        }

        public static string UnpackJson(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var magic = ReadExact(stream, Magic.Length);
            for (var i = 0; i < Magic.Length; i++)
            {
                if (magic[i] != Magic[i])
                {
                    throw new FormatException("This is not a Lunpark encrypted file.");
                }
            }

            var version = stream.ReadByte();
            if (version != FormatVersion)
            {
                throw new FormatException("Unsupported Lunpark file version: " + version + ".");
            }

            var cipher = stream.ReadByte();
            if (cipher != CipherXor)
            {
                throw new FormatException("Unsupported Lunpark cipher: " + cipher + ".");
            }

            var length = ReadInt32(stream);
            if (length < 0)
            {
                throw new FormatException("Invalid Lunpark payload length.");
            }

            var encrypted = ReadExact(stream, length);
            var jsonBytes = ApplyXor(encrypted);
            return Encoding.UTF8.GetString(jsonBytes);
        }

        public static void PackJsonFile(string jsonPath, string lunparkPath)
        {
            if (jsonPath == null)
            {
                throw new ArgumentNullException(nameof(jsonPath));
            }

            if (lunparkPath == null)
            {
                throw new ArgumentNullException(nameof(lunparkPath));
            }

            File.WriteAllBytes(lunparkPath, PackJsonBytes(File.ReadAllBytes(jsonPath)));
        }

        private static byte[] ApplyXor(byte[] input)
        {
            var output = new byte[input.Length];
            var key = GetKey();
            for (var i = 0; i < input.Length; i++)
            {
                output[i] = (byte)(input[i] ^ key[i % key.Length] ^ (byte)(i * 31));
            }

            return output;
        }

        private static byte[] GetKey()
        {
            return new byte[]
            {
                0x4c, 0x75, 0x6e, 0x70, 0x61, 0x63, 0x6b, 0x65,
                0x72, 0x2d, 0x53, 0x44, 0x4b, 0x2d, 0x31
            };
        }

        private static byte[] ReadExact(Stream stream, int length)
        {
            var buffer = new byte[length];
            var offset = 0;
            while (offset < length)
            {
                var read = stream.Read(buffer, offset, length - offset);
                if (read == 0)
                {
                    throw new EndOfStreamException("Unexpected end of Lunpark file.");
                }

                offset += read;
            }

            return buffer;
        }

        private static int ReadInt32(Stream stream)
        {
            var bytes = ReadExact(stream, 4);
            return bytes[0] | (bytes[1] << 8) | (bytes[2] << 16) | (bytes[3] << 24);
        }

        private static void WriteInt32(Stream stream, int value)
        {
            stream.WriteByte((byte)value);
            stream.WriteByte((byte)(value >> 8));
            stream.WriteByte((byte)(value >> 16));
            stream.WriteByte((byte)(value >> 24));
        }
    }
}
