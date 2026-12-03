using System.Text.RegularExpressions;

namespace WaseetProject.Models
{
    // روابط الاتصال والواتساب من أرقام الموبايل المتخزنة (01xxxxxxxxx)
    public static class ContactLinks
    {
        private static readonly Regex PhonePattern = new(@"^\+?\d{8,15}$", RegexOptions.Compiled);
        private static readonly Regex WhatsappPattern = new(@"^[1-9]\d{7,14}$", RegexOptions.Compiled);

        public static string? Tel(string? phone)
        {
            var value = Strip(phone, keepPlus: true);
            return PhonePattern.IsMatch(value) ? "tel:" + value : null;
        }

        public static string? WhatsApp(string? number, string text)
        {
            var value = Strip(number, keepPlus: false);
            // 01xxxxxxxxx -> 201xxxxxxxxx (صيغة wa.me بدون صفر ولا +)
            if (value.StartsWith('0') && !value.StartsWith("00")) value = "20" + value[1..];
            return WhatsappPattern.IsMatch(value)
                ? $"https://wa.me/{value}?text={Uri.EscapeDataString(text)}"
                : null;
        }

        private static string Strip(string? value, bool keepPlus)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            return new string(value.Where(ch => char.IsDigit(ch) || (keepPlus && ch == '+')).ToArray());
        }
    }
}
