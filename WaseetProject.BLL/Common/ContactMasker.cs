using System.Text.RegularExpressions;

namespace WaseetProject.BLL.Common
{
    public static class ContactMasker
    {
        public const string Placeholder = "[تم إخفاء بيانات التواصل]";

        private static readonly Regex Email = new(
            @"[\p{L}\p{Nd}._%+\-]+\s*(?:@|＠|\(at\)|\[at\])\s*[\p{L}\p{Nd}\-]+(?:\s*(?:\.|\(dot\)|\[dot\])\s*[\p{L}\p{Nd}\-]+)+",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(200));

        private static readonly Regex Phone = new(
            @"(?:\+|00)?\p{Nd}(?:[\s\-\.\(\)/]*\p{Nd}){6,}",
            RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(200));

        public static string Mask(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            try
            {
                var result = Email.Replace(text, Placeholder);
                return Phone.Replace(result, m => LooksLikePhone(m.Value) ? Placeholder : m.Value);
            }
            catch (RegexMatchTimeoutException)
            {
                return Placeholder;
            }
        }

        private static bool LooksLikePhone(string value)
        {
            var digits = value.Where(char.IsDigit).ToList();
            if (digits.Count == 0) return false;
            if (value.StartsWith('+') || value.StartsWith("00")) return digits.Count >= 7;
            if (digits.Count >= 10) return true;
            return digits.Count >= 8 && char.GetNumericValue(digits[0]) == 0;
        }
    }
}
