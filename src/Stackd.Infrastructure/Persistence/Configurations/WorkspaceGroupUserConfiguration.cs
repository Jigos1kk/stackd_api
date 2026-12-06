using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stackd.Domain.Entity;

namespace Stackd.Infrastructure.Persistence.Configurations;

public class WorkspaceGroupUserConfiguration : IEntityTypeConfiguration<WorkspaceGroupUser>
{
    public void Configure(EntityTypeBuilder<WorkspaceGroupUser> builder)
    {
        builder.ToTable("workspace_group_users");

        builder.HasKey(wgu => wgu.Id);
        builder.Property(wgu => wgu.Id).HasColumnName("id");
        builder.Property(wgu => wgu.Pid).HasColumnName("pid").IsRequired();
        builder.Property(wgu => wgu.WorkspaceId).HasColumnName("workspace_id").IsRequired();
        builder.Property(wgu => wgu.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(wgu => wgu.GroupId).HasColumnName("group_id").IsRequired();
        builder.Property(wgu => wgu.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(wgu => wgu.Pid).IsUnique();

        builder.HasOne(wgu => wgu.Workspace)
            .WithMany(w => w.WorkspaceGroupUsers)
            .HasForeignKey(wgu => wgu.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(wgu => wgu.User)
            .WithMany(u => u.WorkspaceGroupUsers)
            .HasForeignKey(wgu => wgu.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(wgu => wgu.Group)
            .WithMany(g => g.WorkspaceGroupUsers)
            .HasForeignKey(wgu => wgu.GroupId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
