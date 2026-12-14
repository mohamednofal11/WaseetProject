using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Criteria;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IPropertyRepository
    {
        Task<IEnumerable<Entities.Property>> GetAll(bool IsTracked=false, CancellationToken ct=default);
        Task<Entities.Property?> GetById(int id, CancellationToken ct);
        void Add(Entities.Property property);
        void Update(Entities.Property property);
        void Delete(int id);
        Task<int> CompleteAsync();


        Task<PropertySearchResult> SearchPublicAsync(PropertySearchCriteria criteria, CancellationToken ct = default);

        Task<Entities.Property?> GetDetailsAsync(int id, CancellationToken ct = default);

        Task<Entities.Property?> GetWithImagesAsync(int id, CancellationToken ct = default);

        Task<List<Entities.Property>> GetRelatedPublicAsync(int propertyId, int propertyTypeId, int areaId, int take, CancellationToken ct = default);

        Task<PagedEntities<Entities.Property>> GetByUserAsync(int userId, string? search, PropertyStatus? status, int page, int pageSize, CancellationToken ct = default);

        Task<Dictionary<PropertyStatus, int>> GetStatusCountsByUserAsync(int userId, CancellationToken ct = default);

        Task<bool> IsPublicAsync(int id, CancellationToken ct = default);

        Task IncrementViewsAsync(int id, CancellationToken ct = default);

        Task<bool> RemoveWithDependenciesAsync(int id, CancellationToken ct = default);


        Task<PagedEntities<Entities.Property>> GetAdminListAsync(PropertyAdminCriteria criteria, CancellationToken ct = default);

        Task<Dictionary<PropertyStatus, int>> GetStatusCountsAsync(CancellationToken ct = default);
        Task<Entities.Property?> GetAdminDetailsAsync(int id, CancellationToken ct = default);
        Task<int> CountByUserAsync(int userId, CancellationToken ct = default);

        Task<int> GetTotalViewsByUserAsync(int userId, CancellationToken ct = default);
    }
}
