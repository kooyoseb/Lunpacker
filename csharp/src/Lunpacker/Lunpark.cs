using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Lunpacker
{
    public static class Lunpark
    {
        private static readonly object Gate = new object();
        private static readonly Dictionary<int, LunparkFile> Files = new Dictionary<int, LunparkFile>();
        private static int _nextSlot = 1;
        private static int? _defaultSlot;

        public static int Load(string path)
        {
            return Register(LunparkFile.Load(path));
        }

        public static int Lood(string path)
        {
            return Load(path);
        }

        public static int PakLoad(Stream stream)
        {
            return Register(LunparkFile.Load(stream));
        }

        public static int PakLood(Stream stream)
        {
            return PakLoad(stream);
        }

        public static int PakLoadUtf8(byte[] bytes)
        {
            return Register(LunparkFile.LoadUtf8(bytes));
        }

        public static int PakLoodUtf8(byte[] bytes)
        {
            return PakLoadUtf8(bytes);
        }

        public static byte[] PackJson(string json)
        {
            return LunparkCodec.PackJson(json);
        }

        public static void PackJsonFile(string jsonPath, string lunparkPath)
        {
            LunparkCodec.PackJsonFile(jsonPath, lunparkPath);
        }

        public static int PakLoadResource(Assembly assembly, string resourceName)
        {
            if (assembly == null)
            {
                throw new ArgumentNullException(nameof(assembly));
            }

            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    throw new FileNotFoundException("Embedded .Lunpark resource was not found.", resourceName);
                }

                return PakLoad(stream);
            }
        }

        public static int PakLoodResource(Assembly assembly, string resourceName)
        {
            return PakLoadResource(assembly, resourceName);
        }

        public static void Clear()
        {
            lock (Gate)
            {
                Files.Clear();
                _nextSlot = 1;
                _defaultSlot = null;
            }
        }

        public static string Translate(LunToken token)
        {
            var slot = ResolveSlot(token.Slot);
            lock (Gate)
            {
                if (!Files.TryGetValue(slot, out var file))
                {
                    return "lun:missing-slot:" + token.Slot + ":" + token.Locale + ":" + token.TextId;
                }

                return file.GetText(token.Locale, token.TextId);
            }
        }

        public static bool TryTranslate(LunToken token, out string value)
        {
            value = string.Empty;
            var slot = ResolveSlot(token.Slot);
            lock (Gate)
            {
                if (!Files.TryGetValue(slot, out var file))
                {
                    return false;
                }

                return file.TryGetText(token.Locale, token.TextId, out value);
            }
        }

        private static int Register(LunparkFile file)
        {
            lock (Gate)
            {
                var slot = _nextSlot++;
                Files[slot] = file;
                if (_defaultSlot == null)
                {
                    _defaultSlot = slot;
                }

                return slot;
            }
        }

        private static int ResolveSlot(string slot)
        {
            if (string.Equals(slot, LunToken.DefaultSlotName, StringComparison.OrdinalIgnoreCase))
            {
                lock (Gate)
                {
                    return _defaultSlot ?? 1;
                }
            }

            if (!int.TryParse(slot, out var slotNumber))
            {
                throw new FormatException("Lun slot must be a number or 'ltn'.");
            }

            return slotNumber;
        }
    }
}
