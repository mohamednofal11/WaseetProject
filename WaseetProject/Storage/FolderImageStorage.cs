namespace WaseetProject.Storage
{
    // فحص الصور المرفوعة: النوع بيتحدد من أول بايتات الملف (مش الاسم ولا Content-Type)
    public static class ImageFiles
    {
        public static string? DetectExtension(ReadOnlySpan<byte> h)
        {
            if (h.Length < 12) return null;
            if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";
            if (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47 && h[4] == 0x0D && h[5] == 0x0A && h[6] == 0x1A && h[7] == 0x0A) return ".png";
            // WEBP: "RIFF" .... "WEBP"
            if (h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46 && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50) return ".webp";
            return null;
        }
    }

    // أساس كل تخزين صور: مجلد فرعي تحت wwwroot/uploads، حد حجم للملف، وفحص محتوى، ومسح آمن (مفيش path traversal)
    public abstract class FolderImageStorage
    {
        private readonly string root;
        private readonly string folder;
        private readonly long maxBytes;

        protected FolderImageStorage(IWebHostEnvironment env, string subfolder, long maxFileBytes)
        {
            folder = subfolder;
            maxBytes = maxFileBytes;
            root = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads", subfolder);
        }

        public string UrlPrefix => $"/uploads/{folder}/";

        protected async Task<(string? Url, string? Error)> SaveImageAsync(IFormFile file, string namePrefix, CancellationToken ct)
        {
            if (file.Length == 0) return (null, "الملف فارغ.");
            if (file.Length > maxBytes) return (null, $"حجم الصورة يجب ألا يزيد عن {maxBytes / (1024 * 1024)} ميجابايت.");

            var header = new byte[12];
            await using (var probe = file.OpenReadStream())
            {
                var read = await probe.ReadAsync(header.AsMemory(0, header.Length), ct);
                if (read < header.Length) return (null, "الملف ليس صورة صالحة.");
            }

            var ext = ImageFiles.DetectExtension(header);
            if (ext is null) return (null, "الصيغة غير مدعومة. ارفع صورة JPG أو PNG أو WEBP.");

            Directory.CreateDirectory(root);
            var name = $"{namePrefix}-{Guid.NewGuid():N}{ext}";
            await using (var target = File.Create(Path.Combine(root, name)))
            await using (var source = file.OpenReadStream())
            {
                await source.CopyToAsync(target, ct);
            }

            return (UrlPrefix + name, null);
        }

        // يمسح الملف لو كان من اللي اترفع عندنا (مبيلمسش روابط خارجية)
        public void DeleteIfOurs(string? url)
        {
            if (string.IsNullOrEmpty(url) || !url.StartsWith(UrlPrefix, StringComparison.Ordinal)) return;

            var name = Path.GetFileName(url);
            if (string.IsNullOrEmpty(name) || name != url[UrlPrefix.Length..]) return;

            var path = Path.Combine(root, name);
            try { if (File.Exists(path)) File.Delete(path); } catch (IOException) { /* مش مهم لو فشل المسح */ }
        }
    }

    public interface IAvatarStorage
    {
        Task<(string? Url, string? Error)> SaveAsync(IFormFile file, int userId, CancellationToken ct = default);
        void DeleteIfOurs(string? url);
    }

    public sealed class AvatarStorage : FolderImageStorage, IAvatarStorage
    {
        public AvatarStorage(IWebHostEnvironment env) : base(env, "avatars", 2 * 1024 * 1024) { }

        public Task<(string? Url, string? Error)> SaveAsync(IFormFile file, int userId, CancellationToken ct = default)
            => SaveImageAsync(file, userId.ToString(), ct);
    }

    // لوجو المكتب
    public interface ILogoStorage
    {
        Task<(string? Url, string? Error)> SaveAsync(IFormFile file, int userId, CancellationToken ct = default);
        void DeleteIfOurs(string? url);
    }

    public sealed class LogoStorage : FolderImageStorage, ILogoStorage
    {
        public LogoStorage(IWebHostEnvironment env) : base(env, "logos", 2 * 1024 * 1024) { }

        public Task<(string? Url, string? Error)> SaveAsync(IFormFile file, int userId, CancellationToken ct = default)
            => SaveImageAsync(file, userId.ToString(), ct);
    }
}
