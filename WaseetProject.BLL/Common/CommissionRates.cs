using System.Globalization;

namespace WaseetProject.BLL.Common
{
    public static class CommissionRates
    {
        public const decimal Platform = 0.015m;

        public static string PlatformPercent => (Platform * 100).ToString("0.##", CultureInfo.InvariantCulture) + "%";

        public static decimal CommissionOf(decimal amount) => Math.Round(amount * Platform, 2, MidpointRounding.AwayFromZero);

        public static decimal NetOf(decimal amount) => amount - CommissionOf(amount);
    }
}
