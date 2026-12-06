using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stackd.Domain.Entity;

namespace Stackd.Infrastructure.Persistence.Configurations;

public class WorkspaceUserConfiguration : IEntityTypeConfiguration<WorkspaceUser>
{
    public void Configure(EntityTypeBuilder<WorkspaceUser> builder)
    {
        builder.ToTable("workspace_users");

        builder.HasKey(wu => wu.Id);
        builder.Property(wu => wu.Id).HasColumnName("id");
        builder.Property(wu => wu.Guid).HasColumnName("guid").IsRequired();
        builder.Property(wu => wu.Pid).HasColumnName("pid").IsRequired();
        builder.Property(wu => wu.WorkspaceId).HasColumnName("workspace_id").IsRequired();
        builder.Property(wu => wu.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(wu => wu.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(wu => wu.Guid).IsUnique();
        builder.HasIndex(wu => wu.Pid).IsUnique();

        builder.HasOne(wu => wu.Workspace)
            .WithMany(w => w.WorkspaceUsers)
            .HasForeignKey(wu => wu.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(wu => wu.User)
            .WithMany(u => u.WorkspaceUsers)
            .HasForeignKey(wu => wu.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
