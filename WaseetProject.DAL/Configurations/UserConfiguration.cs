using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            // الفحص في AuthService بيمنع المكرر، والـ unique index بيمسك لو تسجيلين جم في نفس اللحظة.
            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasOne(u => u.Role)
                .WithMany(r => r.users)
                .HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
