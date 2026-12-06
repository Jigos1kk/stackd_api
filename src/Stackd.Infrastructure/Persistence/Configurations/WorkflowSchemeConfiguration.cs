using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stackd.Domain.Entity;

namespace Stackd.Infrastructure.Persistence.Configurations;

public class WorkflowSchemeConfiguration : IEntityTypeConfiguration<WorkflowScheme>
{
    public void Configure(EntityTypeBuilder<WorkflowScheme> builder)
    {
        builder.ToTable("workflow_schemes");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.Guid).HasColumnName("guid").IsRequired();
        builder.Property(s => s.Name).HasColumnName("name").IsRequired();
        builder.Property(s => s.Description).HasColumnName("description");
        builder.Property(s => s.IsSystemDefault).HasColumnName("is_system_default").HasDefaultValue(false).IsRequired();
        builder.Property(s => s.IsGlobalTemplate).HasColumnName("is_global_template").HasDefaultValue(false).IsRequired();
        builder.Property(s => s.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(s => s.Guid).IsUnique();
    }
}
