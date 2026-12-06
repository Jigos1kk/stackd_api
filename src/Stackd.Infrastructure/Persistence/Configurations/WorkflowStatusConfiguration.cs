using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stackd.Domain.Entity;

namespace Stackd.Infrastructure.Persistence.Configurations;

public class WorkflowStatusConfiguration : IEntityTypeConfiguration<WorkflowStatus>
{
    public void Configure(EntityTypeBuilder<WorkflowStatus> builder)
    {
        builder.ToTable("workflow_statuses");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.Guid).HasColumnName("guid").IsRequired();
        builder.Property(s => s.WorkspaceId).HasColumnName("workspace_id").IsRequired();
        builder.Property(s => s.SchemeId).HasColumnName("scheme_id").IsRequired();
        builder.Property(s => s.Name).HasColumnName("name").IsRequired();

        // Category маппится на PG enum status_category (объявлен в AppDbContext).
        builder.Property(s => s.Category).HasColumnName("category").IsRequired();

        builder.Property(s => s.Color).HasColumnName("color");
        builder.Property(s => s.SortOrder).HasColumnName("sort_order").IsRequired();
        builder.Property(s => s.IsHidden).HasColumnName("is_hidden").HasDefaultValue(false).IsRequired();
        builder.Property(s => s.IsInit).HasColumnName("is_init").HasDefaultValue(false).IsRequired();
        builder.Property(s => s.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(s => s.Guid).IsUnique();

        builder.HasOne(s => s.Workspace)
            .WithMany(w => w.WorkflowStatuses)
            .HasForeignKey(s => s.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Scheme)
            .WithMany(sc => sc.Statuses)
            .HasForeignKey(s => s.SchemeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
