using System.Globalization;

namespace WaseetProject.BLL.Common
{
    public static class NumberFormat
    {
        private const decimal Million = 1_000_000m;
        private const decimal Billion = 1_000_000_000m;

        public static string Full(decimal value) => value.ToString("N0", CultureInfo.InvariantCulture);

        public static string Compact(decimal value)
        {
            var abs = Math.Abs(value);
            if (abs >= Billion) return Scaled(value, Billion) + " مليار";
            if (abs >= Million) return Scaled(value, Million) + " مليون";
            return Full(value);
        }

        public static bool IsCompacted(decimal value) => Math.Abs(value) >= Million;

        private static string Scaled(decimal value, decimal unit)
        {
            var scaled = Math.Truncate(value / unit * 10m) / 10m;
            return scaled.ToString("#,0.#", CultureInfo.InvariantCulture);
        }
    }
}
