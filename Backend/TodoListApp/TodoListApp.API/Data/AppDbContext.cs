using Microsoft.EntityFrameworkCore;
using TodoListApp.Domain;

namespace TodoListApp.API.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<TaskItem> Tasks { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<TaskItem>(entity =>
			{
				entity.HasKey(e => e.Id);
				entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
				entity.Property(e => e.Description).HasMaxLength(500);
				entity.Property(e => e.Priority).HasMaxLength(20);
				entity.HasIndex(e => e.CreatedAt);
			});

			// Seed data
			modelBuilder.Entity<TaskItem>().HasData(
				new TaskItem { Id = 1, Title = "Welcome to Task Manager", Description = "This is your first task!", Priority = "High" },
				new TaskItem { Id = 2, Title = "Learn Docker", Description = "Complete the Docker deployment tutorial", Priority = "Medium" },
				new TaskItem { Id = 3, Title = "Build React Components", Description = "Create reusable UI components", Priority = "Low", IsCompleted = true, CompletedAt = DateTime.UtcNow.AddDays(-1) }
			);
		}
	}
}
