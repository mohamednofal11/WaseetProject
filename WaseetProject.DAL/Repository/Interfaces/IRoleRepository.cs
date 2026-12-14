using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IRoleRepository : IGenaricRepository<Role>
    {
        Task<Role?> GetByNameAsync(string name, CancellationToken ct = default);
    }
}
