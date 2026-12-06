using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stackd.Domain.Entity;

namespace Stackd.Infrastructure.Persistence.Configurations;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.ToTable("groups");

        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id).HasColumnName("id");
        builder.Property(g => g.Guid).HasColumnName("guid").IsRequired();
        builder.Property(g => g.Name).HasColumnName("name").IsRequired();
        builder.Property(g => g.Description).HasColumnName("description");
        builder.Property(g => g.Weight).HasColumnName("weight").IsRequired();
        builder.Property(g => g.IsSystemDefault).HasColumnName("is_system_default").HasDefaultValue(false).IsRequired();
        builder.Property(g => g.IsGlobalGroup).HasColumnName("is_global_group").HasDefaultValue(false).IsRequired();
        builder.Property(g => g.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(g => g.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(g => g.Guid).IsUnique();
    }
}
