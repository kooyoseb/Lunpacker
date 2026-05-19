namespace Lunpacker
{
    public static class Lun
    {
        public static string T(string value)
        {
            if (LunToken.TryParse(value, out var token))
            {
                return Lunpark.Translate(token);
            }

            return value;
        }

        public static string Text(string value)
        {
            return T(value);
        }

        public static string Resolve(string value)
        {
            return T(value);
        }
    }
}
