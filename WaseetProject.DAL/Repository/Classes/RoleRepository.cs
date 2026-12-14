using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class RoleRepository : GenaricRepository<Role>, IRoleRepository
    {
        private readonly WaseetDbContext dbContext;

        public RoleRepository(WaseetDbContext _dbContext) : base(_dbContext)
        {
            dbContext = _dbContext;
        }

        public Task<Role?> GetByNameAsync(string name, CancellationToken ct = default)
        {
            return dbContext.Roles.FirstOrDefaultAsync(r => r.Name == name, ct);
        }
    }
}
