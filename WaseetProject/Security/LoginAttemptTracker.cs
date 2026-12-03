using Microsoft.Extensions.Caching.Memory;

namespace WaseetProject.Security
{
    // حماية من تخمين كلمة المرور:
    // 5 محاولات فاشلة لنفس (البريد + الـ IP) = قفل 15 دقيقة
    // 20 محاولة فاشلة من نفس الـ IP (أي بريد) = قفل 15 دقيقة
    // الحساب نفسه مبيتقفلش عشان محدش يقفل حساب حد تاني بمحاولات غلط
    // الحالة في الذاكرة فبتتصفّر لو السيرفر عمل restart
    public interface ILoginAttemptTracker
    {
        // لو مقفول: الوقت المتبقي، غير كده null
        TimeSpan? GetLockout(string email, string? ip);
        void RegisterFailure(string email, string? ip);
        void RegisterSuccess(string email, string? ip);
    }

    public sealed class LoginAttemptTracker : ILoginAttemptTracker
    {
        public const int MaxAttemptsPerAccount = 5;
        public const int MaxAttemptsPerIp = 20;
        public static readonly TimeSpan Window = TimeSpan.FromMinutes(15);

        private sealed class Counter
        {
            public int Failures;
            public DateTimeOffset? LockedUntil;
            public DateTimeOffset WindowEnds;
            public readonly object Gate = new();
        }

        private readonly IMemoryCache cache;

        public LoginAttemptTracker(IMemoryCache _cache)
        {
            cache = _cache;
        }

        public TimeSpan? GetLockout(string email, string? ip)
        {
            var now = DateTimeOffset.UtcNow;
            var a = Remaining(AccountKey(email, ip), now);
            var b = Remaining(IpKey(ip), now);
            if (a is null) return b;
            if (b is null) return a;
            return a > b ? a : b;
        }

        public void RegisterFailure(string email, string? ip)
        {
            Fail(AccountKey(email, ip), MaxAttemptsPerAccount);
            Fail(IpKey(ip), MaxAttemptsPerIp);
        }

        public void RegisterSuccess(string email, string? ip)
        {
            cache.Remove(AccountKey(email, ip));
        }

        private TimeSpan? Remaining(string key, DateTimeOffset now)
        {
            if (!cache.TryGetValue(key, out Counter? c) || c is null) return null;
            lock (c.Gate)
            {
                return c.LockedUntil is { } until && until > now ? until - now : null;
            }
        }

        private void Fail(string key, int max)
        {
            var now = DateTimeOffset.UtcNow;
            var c = cache.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = Window * 2;
                return new Counter { WindowEnds = now + Window };
            })!;

            lock (c.Gate)
            {
                if (now > c.WindowEnds && (c.LockedUntil is null || c.LockedUntil <= now))
                {
                    c.Failures = 0;
                    c.LockedUntil = null;
                    c.WindowEnds = now + Window;
                }

                c.Failures++;
                if (c.Failures >= max)
                    c.LockedUntil = now + Window;
            }
        }

        private static string AccountKey(string email, string? ip) => $"login:acct:{email.Trim().ToLowerInvariant()}|{ip ?? "?"}";
        private static string IpKey(string? ip) => $"login:ip:{ip ?? "?"}";
    }
}
