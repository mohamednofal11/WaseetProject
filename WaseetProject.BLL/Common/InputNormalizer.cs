namespace WaseetProject.BLL.Common
{
    // توحيد شكل البريد والموبايل قبل التخزين والمقارنة
    public static class InputNormalizer
    {
        public static string Email(string email) => email.Trim().ToLowerInvariant();

        // يحوّل +201xxxxxxxxx و 201xxxxxxxxx لـ 01xxxxxxxxx ويشيل المسافات والشرطات
        public static string Phone(string phone)
        {
            var value = new string(phone.Where(ch => !char.IsWhiteSpace(ch) && ch != '-').ToArray());
            if (value.StartsWith("+20")) return "0" + value[3..];
            if (value.StartsWith("20") && value.Length == 12) return "0" + value[2..];
            return value;
        }

        public static string? NullIfBlank(string? value)
        {
            var trimmed = value?.Trim();
            return string.IsNullOrEmpty(trimmed) ? null : trimmed;
        }
    }
}
