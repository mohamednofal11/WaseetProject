using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class UserRepository:GenaricRepository<User>,IUserRepository
    {
        private readonly WaseetDbContext dbContext;

        public UserRepository(WaseetDbContext _dbContext):base(_dbContext)
        {
            dbContext = _dbContext;
        }

        public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            return dbContext.Users
                .Include(u => u.Role)
                .Include(u => u.BrokerProfile).ThenInclude(b => b.Company)
                .FirstOrDefaultAsync(u => u.Email == email, ct);
        }

        public Task<User?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
        {
            return dbContext.Users
                .Include(u => u.Role)
                .Include(u => u.BrokerProfile).ThenInclude(b => b.Company)
                .FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            return dbContext.Users.AnyAsync(u => u.Email == email, ct);
        }

        public async Task<PagedEntities<UserListRow>> GetAdminListAsync(UserListCriteria c, CancellationToken ct = default)
        {
            var query = dbContext.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(c.Search))
            {
                var term = c.Search.Trim();
                query = query.Where(u => u.FullName.Contains(term) || u.Email.Contains(term) || (u.Phone != null && u.Phone.Contains(term)));
            }
            if (c.RoleId.HasValue) { var v = c.RoleId.Value; query = query.Where(u => u.RoleId == v); }
            if (c.IsActive.HasValue) { var v = c.IsActive.Value; query = query.Where(u => u.IsActive == v); }
            if (c.IsVerified.HasValue) { var v = c.IsVerified.Value; query = query.Where(u => u.IsVerified == v); }
            if (c.IsBanned.HasValue) { var v = c.IsBanned.Value; query = query.Where(u => u.IsBanned == v); }

            var total = await query.CountAsync(ct);
            var page = Math.Max(1, c.Page);
            var size = Math.Max(1, c.PageSize);

            var items = await query
                .OrderByDescending(u => u.CreatedAt).ThenByDescending(u => u.Id)
                .Skip((page - 1) * size).Take(size)
                .Select(u => new UserListRow { User = u, RoleName = u.Role.Name, PropertiesCount = u.properties.Count })
                .ToListAsync(ct);

            return new PagedEntities<UserListRow> { Items = items, TotalCount = total };
        }

        public Task<int> CountAsync(bool? isActive, CancellationToken ct = default)
        {
            var query = dbContext.Users.AsQueryable();
            if (isActive.HasValue)
            {
                var v = isActive.Value;
                query = query.Where(u => u.IsActive == v);
            }
            return query.CountAsync(ct);
        }
    }
}
