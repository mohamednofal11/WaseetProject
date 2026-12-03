using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class CompanyRepository : GenaricRepository<Company>, ICompanyRepository
    {
        private readonly WaseetDbContext dbContext;

        public CompanyRepository(WaseetDbContext _dbContext) : base(_dbContext)
        {
            dbContext = _dbContext;
        }

        public async Task<PagedEntities<CompanyListRow>> GetAdminListAsync(CompanyListCriteria c, CancellationToken ct = default)
        {
            var query = dbContext.Companies.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(c.Search))
            {
                var term = c.Search.Trim();
                query = query.Where(x => x.Name.Contains(term) || (x.Address != null && x.Address.Contains(term)));
            }
            if (c.IsApproved.HasValue)
            {
                var approved = c.IsApproved.Value;
                query = query.Where(x => x.IsApproved == approved);
            }

            var total = await query.CountAsync(ct);
            var page = Math.Max(1, c.Page);
            var size = Math.Max(1, c.PageSize);

            var items = await query
                .OrderBy(x => x.IsApproved).ThenBy(x => x.Name).ThenBy(x => x.Id)
                .Skip((page - 1) * size).Take(size)
                .Select(x => new CompanyListRow { Company = x, BrokersCount = x.brokerProfiles.Count })
                .ToListAsync(ct);

            return new PagedEntities<CompanyListRow> { Items = items, TotalCount = total };
        }

        public Task<int> CountAsync(bool? isApproved, CancellationToken ct = default)
        {
            var query = dbContext.Companies.AsQueryable();
            if (isApproved.HasValue)
            {
                var approved = isApproved.Value;
                query = query.Where(x => x.IsApproved == approved);
            }
            return query.CountAsync(ct);
        }
    }
}
