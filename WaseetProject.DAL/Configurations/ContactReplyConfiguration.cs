using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Configurations
{
    public class ContactReplyConfiguration : IEntityTypeConfiguration<ContactReply>
    {
        public void Configure(EntityTypeBuilder<ContactReply> builder)
        {
            builder.HasOne(r => r.ContactMessage)
                .WithMany(m => m.Replies)
                .HasForeignKey(r => r.ContactMessageId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(r => r.Sender)
                .WithMany()
                .HasForeignKey(r => r.SenderId)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasIndex(r => new { r.ContactMessageId, r.Id });
            builder.HasIndex(r => new { r.SenderId, r.CreatedAt });
        }
    }
}
