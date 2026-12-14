using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly WaseetDbContext dbContext;

        public PaymentRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void Add(Payment payment)
        {
            dbContext.Payments.Add(payment);
        }

        public Task<bool> HasPaidAsync(int propertyId, CancellationToken ct = default)
        {
            return dbContext.Payments.AnyAsync(p => p.PropertyId == propertyId && p.Status == PaymentStatus.Paid, ct);
        }

        public Task<bool> ReferenceExistsAsync(string reference, CancellationToken ct = default)
        {
            return dbContext.Payments.AnyAsync(p => p.Reference == reference, ct);
        }

        public Task<Payment?> GetByReferenceAsync(string reference, CancellationToken ct = default)
        {
            return dbContext.Payments.AsNoTracking()
                .Include(p => p.Property).ThenInclude(p => p.Area)
                .FirstOrDefaultAsync(p => p.Reference == reference, ct);
        }

        public Task<Payment?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return dbContext.Payments
                .Include(p => p.Property)
                .FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public Task<List<Payment>> GetByBuyerAsync(int buyerId, CancellationToken ct = default)
        {
            return dbContext.Payments.AsNoTracking()
                .Include(p => p.Property)
                .Where(p => p.BuyerId == buyerId && p.Status != PaymentStatus.Pending)
                .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
                .ToListAsync(ct);
        }

        public Task<List<Payment>> GetPaidForSellerAsync(int sellerId, CancellationToken ct = default)
        {
            return dbContext.Payments.AsNoTracking()
                .Include(p => p.Property)
                .Where(p => p.Status == PaymentStatus.Paid && (p.Property.UserId == sellerId || dbContext.PropertyAssignments.Any(a => a.PropertyId == p.PropertyId && a.AgentUserId == sellerId && a.EndedAt == null)))
                .OrderByDescending(p => p.PaidAt).ThenByDescending(p => p.Id)
                .ToListAsync(ct);
        }

        public Task<List<Payment>> GetAllAsync(int take, CancellationToken ct = default)
        {
            return dbContext.Payments.AsNoTracking()
                .Include(p => p.Property)
                .Include(p => p.Buyer)
                .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<int> CompleteAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}
