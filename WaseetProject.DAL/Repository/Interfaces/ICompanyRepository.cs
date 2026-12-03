using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface ICompanyRepository : IGenaricRepository<Company>
    {
        // قائمة المكاتب للأدمن: اللي لسه مش معتمدة الأول ثم بالاسم، مع عدد الوسطاء
        Task<PagedEntities<CompanyListRow>> GetAdminListAsync(CompanyListCriteria criteria, CancellationToken ct = default);

        // عدد المكاتب (isApproved = null يعني الكل)
        Task<int> CountAsync(bool? isApproved, CancellationToken ct = default);
    }
}
