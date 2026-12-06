using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stackd.Domain.Entity;

namespace Stackd.Infrastructure.Persistence.Configurations;

public class WorkflowTransitionConfiguration : IEntityTypeConfiguration<WorkflowTransition>
{
    public void Configure(EntityTypeBuilder<WorkflowTransition> builder)
    {
        builder.ToTable("workflow_transitions");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.Guid).HasColumnName("guid").IsRequired();
        builder.Property(t => t.WorkspaceId).HasColumnName("workspace_id").IsRequired();
        builder.Property(t => t.SchemeId).HasColumnName("scheme_id").IsRequired();
        builder.Property(t => t.FromStatusId).HasColumnName("from_status_id").IsRequired();
        builder.Property(t => t.ToStatusId).HasColumnName("to_status_id").IsRequired();
        builder.Property(t => t.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(t => t.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(t => t.Guid).IsUnique();

        builder.HasOne(t => t.Workspace)
            .WithMany(w => w.WorkflowTransitions)
            .HasForeignKey(t => t.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Scheme)
            .WithMany(s => s.Transitions)
            .HasForeignKey(t => t.SchemeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.FromStatus)
            .WithMany()
            .HasForeignKey(t => t.FromStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ToStatus)
            .WithMany()
            .HasForeignKey(t => t.ToStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
