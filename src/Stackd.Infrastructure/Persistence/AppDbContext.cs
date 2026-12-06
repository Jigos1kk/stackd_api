using Microsoft.EntityFrameworkCore;
using Stackd.Domain.Entity;
using Stackd.Domain.Enums;

namespace Stackd.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<WorkspaceUser> WorkspaceUsers => Set<WorkspaceUser>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<WorkspaceGroup> WorkspaceGroups => Set<WorkspaceGroup>();
    public DbSet<WorkspaceGroupUser> WorkspaceGroupUsers => Set<WorkspaceGroupUser>();
    public DbSet<WorkflowScheme> WorkflowSchemes => Set<WorkflowScheme>();
    public DbSet<WorkflowStatus> WorkflowStatuses => Set<WorkflowStatus>();
    public DbSet<WorkflowTransition> WorkflowTransitions => Set<WorkflowTransition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // PG enum status_category: связывает CLR StatusCategory с PG-типом.
        // CamelCase-переводчик даёт метки todo/inProgress/done/archived,
        // как в схеме dbdiagram (Todo -> todo, InProgress -> inProgress, ...).
        modelBuilder.HasPostgresEnum<StatusCategory>(
            name: "status_category",
            nameTranslator: new CamelCaseEnumNameTranslator());

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
