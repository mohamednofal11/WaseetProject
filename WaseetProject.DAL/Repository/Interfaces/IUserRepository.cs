using System;
using System.Collections.Generic;
using System.Text;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IUserRepository:IGenaricRepository<User>
    {
        // المستخدم بالبريد (مع الدور والملف المهني والمكتب)، والـ email لازم يكون lowercase
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

        // المستخدم بالـ Id (مع الدور والملف المهني والمكتب)
        Task<User?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);

        // قائمة المستخدمين للأدمن (فلاتر + paging)، الأحدث تسجيلاً الأول، مع عدد عقارات كل واحد
        Task<PagedEntities<UserListRow>> GetAdminListAsync(UserListCriteria criteria, CancellationToken ct = default);

        // عدد المستخدمين (isActive = null يعني الكل)
        Task<int> CountAsync(bool? isActive, CancellationToken ct = default);
    }
}
