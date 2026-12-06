using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stackd.Domain.Entity;

namespace Stackd.Infrastructure.Persistence.Configurations;

public class WorkspaceGroupConfiguration : IEntityTypeConfiguration<WorkspaceGroup>
{
    public void Configure(EntityTypeBuilder<WorkspaceGroup> builder)
    {
        builder.ToTable("workspace_groups");

        builder.HasKey(wg => wg.Id);
        builder.Property(wg => wg.Id).HasColumnName("id");
        builder.Property(wg => wg.Guid).HasColumnName("guid").IsRequired();
        builder.Property(wg => wg.Pid).HasColumnName("pid").IsRequired();
        builder.Property(wg => wg.WorkspaceId).HasColumnName("workspace_id").IsRequired();
        builder.Property(wg => wg.GroupId).HasColumnName("group_id").IsRequired();
        builder.Property(wg => wg.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(wg => wg.Guid).IsUnique();
        builder.HasIndex(wg => wg.Pid).IsUnique();

        builder.HasOne(wg => wg.Workspace)
            .WithMany(w => w.WorkspaceGroups)
            .HasForeignKey(wg => wg.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(wg => wg.Group)
            .WithMany(g => g.WorkspaceGroups)
            .HasForeignKey(wg => wg.GroupId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
