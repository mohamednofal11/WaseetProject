using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Configurations
{
    public class PropertyAssignmentConfiguration : IEntityTypeConfiguration<PropertyAssignment>
    {
        public void Configure(EntityTypeBuilder<PropertyAssignment> builder)
        {
            
            builder.HasOne(a => a.Property).WithMany(p => p.Assignments)
                .HasForeignKey(a => a.PropertyId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(a => a.AgentUser).WithMany()
                .HasForeignKey(a => a.AgentUserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(a => a.AssignedByUser).WithMany()
                .HasForeignKey(a => a.AssignedByUserId).OnDelete(DeleteBehavior.Restrict);

            
            builder.HasIndex(a => a.PropertyId).IsUnique().HasFilter("[EndedAt] IS NULL");
            builder.HasIndex(a => new { a.AgentUserId, a.EndedAt });
        }
    }
}
