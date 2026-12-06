using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stackd.Domain.Entity;

namespace Stackd.Infrastructure.Persistence.Configurations;

public class WorkspaceConfiguration : IEntityTypeConfiguration<Workspace>
{
    public void Configure(EntityTypeBuilder<Workspace> builder)
    {
        builder.ToTable("workspaces");

        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).HasColumnName("id");
        builder.Property(w => w.Guid).HasColumnName("guid").IsRequired();
        builder.Property(w => w.Name).HasColumnName("name").IsRequired();
        builder.Property(w => w.Slug).HasColumnName("slug").IsRequired();
        builder.Property(w => w.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(w => w.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(w => w.Guid).IsUnique();
        builder.HasIndex(w => w.Slug).IsUnique();
    }
}
