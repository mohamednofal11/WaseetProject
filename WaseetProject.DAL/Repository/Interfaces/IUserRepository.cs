using System;
using System.Collections.Generic;
using System.Text;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IUserRepository:IGenaricRepository<User>
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

        Task<User?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);

        Task<PagedEntities<UserListRow>> GetAdminListAsync(UserListCriteria criteria, CancellationToken ct = default);

        Task<int> CountAsync(bool? isActive, CancellationToken ct = default);
    }
}
