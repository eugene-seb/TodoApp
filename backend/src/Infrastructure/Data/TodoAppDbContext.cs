using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class TodoAppDbContext : IdentityDbContext<IdentityUser>
{
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<TaskTodo> TaskTodos => Set<TaskTodo>();

    public TodoAppDbContext(DbContextOptions<TodoAppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureUsers(builder);
        ConfigureTaskTodo(builder);
    }

    private static void ConfigureUsers(ModelBuilder builder)
    {
        builder.Entity<UserAccount>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity
                .Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity
                .Property(u => u.LastName)
                .HasMaxLength(100);

            entity
                .Property(u => u.CreatedAt)
                .IsRequired();

            entity.HasIndex(u => new { u.FirstName, u.LastName });

            entity.HasData(
                new UserAccount
                {
                    Id = "1",
                    FirstName = "Eugène",
                    LastName = "ETOUNDI",
                    CreatedAt = new DateTime(2025, 12, 4)
                }
            );
        });
    }

    private static void ConfigureTaskTodo(ModelBuilder builder)
    {
        builder.Entity<TaskTodo>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity
                .Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity
                .Property(t => t.Description)
                .HasMaxLength(1000);

            entity
                .Property(t => t.Completed)
                .IsRequired();

            entity
                .Property(t => t.Priority)
                .IsRequired();

            entity
                .Property(t => t.CreatedAt)
                .IsRequired();

            entity
                .Property(t => t.UpdatedAt)
                .IsRequired();

            entity.HasIndex(t => t.Title);

            entity
                .HasOne(t => t.UserAccount)
                .WithMany(u => u.TaskTodos)
                .HasForeignKey(t => t.UserAccountId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasData(
                new TaskTodo
                {
                    Id = 1,
                    Title = "Task 1 todo",
                    Description = "A lot to do",
                    Completed = false,
                    Priority = Priority.HIGH,
                    UserAccountId = "1"
                }
            );
        });
    }
}
