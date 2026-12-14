using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            builder.Property(p => p.CommissionAmount).HasColumnType("decimal(18,2)");
            builder.Property(p => p.NetToAdvertiser).HasColumnType("decimal(18,2)");
            builder.HasIndex(p => p.Reference).IsUnique();
            builder.HasIndex(p => p.PropertyId).IsUnique().HasFilter("[Status] = 2");
            builder.HasOne(p => p.Property)
                .WithMany()
                .HasForeignKey(p => p.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.Buyer)
                .WithMany()
                .HasForeignKey(p => p.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
