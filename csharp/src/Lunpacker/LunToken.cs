using System;

namespace Lunpacker
{
    public readonly struct LunToken
    {
        public const string DefaultSlotName = "ltn";

        public LunToken(string slot, string locale, string textId)
        {
            Slot = string.IsNullOrWhiteSpace(slot) ? DefaultSlotName : slot;
            Locale = locale ?? throw new ArgumentNullException(nameof(locale));
            TextId = textId ?? throw new ArgumentNullException(nameof(textId));
        }

        public string Slot { get; }

        public string Locale { get; }

        public string TextId { get; }

        public static LunToken Parse(string value)
        {
            if (!TryParse(value, out var token))
            {
                throw new FormatException("Lun token must look like 'lun:1:ko_kr:3234' or 'lun:ltn:ko_kr:3234'.");
            }

            return token;
        }

        public static bool TryParse(string? value, out LunToken token)
        {
            token = default;

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var parts = value.Split(':');
            if (parts.Length != 4 || !parts[0].Equals("lun", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(parts[2]) || string.IsNullOrWhiteSpace(parts[3]))
            {
                return false;
            }

            token = new LunToken(parts[1], parts[2], parts[3]);
            return true;
        }

        public override string ToString()
        {
            return "lun:" + Slot + ":" + Locale + ":" + TextId;
        }
    }
}
