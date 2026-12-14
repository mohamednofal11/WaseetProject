using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface ICompanyRepository : IGenaricRepository<Company>
    {
        Task<PagedEntities<CompanyListRow>> GetAdminListAsync(CompanyListCriteria criteria, CancellationToken ct = default);

        Task<int> CountAsync(bool? isApproved, CancellationToken ct = default);
    }
}
