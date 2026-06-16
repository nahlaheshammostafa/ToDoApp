using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Permissions.Core.Entities;

namespace Permissions.Data.EfCore.Configurations;

public class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
{
    public void Configure(EntityTypeBuilder<UserPermission> builder)
    {
        builder.ToTable("UserPermissions");
        builder.HasKey(up => up.Id);
        builder.Property(up => up.Id).ValueGeneratedOnAdd();
        builder.Property(up => up.IsGranted).IsRequired();
        builder.HasIndex(up => new { up.UserId, up.PermissionId }).IsUnique();
    }
}
