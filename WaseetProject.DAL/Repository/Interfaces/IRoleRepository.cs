using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IRoleRepository : IGenaricRepository<Role>
    {
        // الدور بالاسم زي ما هو متخزن (seeker / owner / broker / agency / agent / admin)
        Task<Role?> GetByNameAsync(string name, CancellationToken ct = default);
    }
}
