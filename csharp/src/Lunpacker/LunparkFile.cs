using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Lunpacker
{
    public sealed class LunparkFile
    {
        private readonly Dictionary<string, Dictionary<string, string>> _locales;

        private LunparkFile(Dictionary<string, Dictionary<string, string>> locales)
        {
            _locales = locales;
        }

        public IReadOnlyDictionary<string, Dictionary<string, string>> Locales => _locales;

        public static LunparkFile Load(string path)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            using (var stream = File.OpenRead(path))
            {
                return Load(stream);
            }
        }

        public static LunparkFile Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            return LoadEncrypted(stream);
        }

        public static LunparkFile LoadEncrypted(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            return LoadJsonText(LunparkCodec.UnpackJson(stream));
        }

        public static LunparkFile LoadEncryptedBytes(byte[] bytes)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }

            using (var stream = new MemoryStream(bytes, writable: false))
            {
                return LoadEncrypted(stream);
            }
        }

        public static LunparkFile LoadJsonText(string json)
        {
            if (json == null)
            {
                throw new ArgumentNullException(nameof(json));
            }

            using (var document = JsonDocument.Parse(json, new JsonDocumentOptions
            {
                AllowTrailingCommas = true,
                CommentHandling = JsonCommentHandling.Skip
            }))
            {
                return FromJson(document.RootElement);
            }
        }

        public static LunparkFile LoadUtf8(byte[] bytes)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }

            return LoadEncryptedBytes(bytes);
        }

        public static LunparkFile LoadText(string json)
        {
            return LoadJsonText(json);
        }

        public string GetText(string locale, string textId)
        {
            if (TryGetText(locale, textId, out var value))
            {
                return value;
            }

            return "lun:missing:" + locale + ":" + textId;
        }

        public bool TryGetText(string locale, string textId, out string value)
        {
            value = string.Empty;
            if (locale == null || textId == null)
            {
                return false;
            }

            if (!_locales.TryGetValue(locale, out var texts))
            {
                return false;
            }

            if (!texts.TryGetValue(textId, out var found))
            {
                return false;
            }

            value = found;
            return true;
        }

        private static LunparkFile FromJson(JsonElement root)
        {
            JsonElement localesElement;
            if (root.TryGetProperty("locales", out localesElement))
            {
                return new LunparkFile(ReadLocales(localesElement));
            }

            if (root.TryGetProperty("translations", out localesElement))
            {
                return new LunparkFile(ReadLocales(localesElement));
            }

            return new LunparkFile(ReadLocales(root));
        }

        private static Dictionary<string, Dictionary<string, string>> ReadLocales(JsonElement localesElement)
        {
            if (localesElement.ValueKind != JsonValueKind.Object)
            {
                throw new FormatException(".Lunpark JSON must contain an object of locales.");
            }

            var locales = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var localeProperty in localesElement.EnumerateObject())
            {
                if (localeProperty.Value.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                var texts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var textProperty in localeProperty.Value.EnumerateObject())
                {
                    texts[textProperty.Name] = ReadTextValue(textProperty.Value);
                }

                locales[localeProperty.Name] = texts;
            }

            return locales;
        }

        private static string ReadTextValue(JsonElement value)
        {
            if (value.ValueKind == JsonValueKind.String)
            {
                return value.GetString() ?? string.Empty;
            }

            if (value.ValueKind == JsonValueKind.Object && value.TryGetProperty("text", out var textElement))
            {
                return textElement.GetString() ?? string.Empty;
            }

            return value.ToString();
        }
    }
}

