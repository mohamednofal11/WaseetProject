using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Configurations
{
    public class InquiryMessageConfiguration : IEntityTypeConfiguration<InquiryMessage>
    {
        public void Configure(EntityTypeBuilder<InquiryMessage> builder)
        {
            builder.HasOne(m => m.Inquiry)
                .WithMany(i => i.Messages)
                .HasForeignKey(m => m.InquiryId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(m => new { m.InquiryId, m.Id });
            builder.HasIndex(m => new { m.SenderId, m.CreatedAt });
        }
    }
}
