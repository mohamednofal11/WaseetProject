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

        // بحث وعرض

        // بحث في العقارات المتاحة للعامة فقط (Available + معلن نشط + منطقة نشطة) مع الفلاتر والترتيب والـ paging
        Task<PropertySearchResult> SearchPublicAsync(PropertySearchCriteria criteria, CancellationToken ct = default);

        // عقار بكل تفاصيله للعرض (النوع+التصنيف، المنطقة، المعلن+دوره+ملفه المهني، الصور)
        Task<Entities.Property?> GetDetailsAsync(int id, CancellationToken ct = default);

        // عقار مع صوره للتعديل
        Task<Entities.Property?> GetWithImagesAsync(int id, CancellationToken ct = default);

        // عقارات مشابهة متاحة للعامة (نفس النوع أولاً ثم نفس المنطقة ثم الأحدث)
        Task<List<Entities.Property>> GetRelatedPublicAsync(int propertyId, int propertyTypeId, int areaId, int take, CancellationToken ct = default);

        // عقارات مستخدم معين (كل الحالات) لصفحة "عقاراتي"، الأحدث الأول
        Task<PagedEntities<Entities.Property>> GetByUserAsync(int userId, string? search, PropertyStatus? status, int page, int pageSize, CancellationToken ct = default);

        // عدد عقارات المستخدم في كل حالة
        Task<Dictionary<PropertyStatus, int>> GetStatusCountsByUserAsync(int userId, CancellationToken ct = default);

        Task<bool> IsPublicAsync(int id, CancellationToken ct = default);

        // زيادة عدد المشاهدات بشكل atomic
        Task IncrementViewsAsync(int id, CancellationToken ct = default);

        // حذف العقار مع المفضلة المرتبطة بيه (FavoriteConfiguration معمول Restrict) وصوره
        Task<bool> RemoveWithDependenciesAsync(int id, CancellationToken ct = default);

        // الأدمن والداشبورد

        // قائمة الإعلانات للأدمن (كل الحالات): المعلقة الأول ثم الأحدث
        Task<PagedEntities<Entities.Property>> GetAdminListAsync(PropertyAdminCriteria criteria, CancellationToken ct = default);

        // عدد كل الإعلانات في كل حالة (على مستوى الموقع)
        Task<Dictionary<PropertyStatus, int>> GetStatusCountsAsync(CancellationToken ct = default);

        // مجموع مشاهدات كل عقارات المستخدم
        Task<int> GetTotalViewsByUserAsync(int userId, CancellationToken ct = default);
    }
}
