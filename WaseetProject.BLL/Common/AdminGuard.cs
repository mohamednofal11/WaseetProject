using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Common
{
    public static class AdminGuard
    {
        public static async Task<ServiceResult?> CheckAsync(IUserRepository users, int adminId, CancellationToken ct)
        {
            var admin = await users.GetByIdWithDetailsAsync(adminId, ct);
            if (admin is null || !admin.IsActive || admin.Role.Name != RoleNames.Admin)
                return ServiceResult.Fail(ServiceErrorKind.Forbidden, "هذه العملية للأدمن فقط.");
            return null;
        }

        public static async Task<ServiceResult<T>?> CheckAsync<T>(IUserRepository users, int adminId, CancellationToken ct)
        {
            var failed = await CheckAsync(users, adminId, ct);
            return failed is null ? null : ServiceResult<T>.Fail(failed.Kind, failed.Error!);
        }
    }
}
