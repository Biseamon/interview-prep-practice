using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Data.Configurations;

/// <summary>
/// Configuration for TaskItem entity.
///
/// INTERVIEW CONCEPT: Optimistic Concurrency
/// - RowVersion is a concurrency token
/// - EF Core checks this value on UPDATE
/// - If changed, throws DbUpdateConcurrencyException
/// - CRITICAL for fintech to prevent lost updates
/// </summary>
public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(4000);

        // Optimistic concurrency - critical for fintech!
        // PostgreSQL uses xmin for row versioning
        builder.Property(t => t.RowVersion)
            .IsRowVersion();

        // One-to-Many: Project has many Tasks
        builder.HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many: User reports many Tasks
        builder.HasOne(t => t.Reporter)
            .WithMany()
            .HasForeignKey(t => t.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);

        // One-to-Many: User assigned to many Tasks (optional)
        builder.HasOne(t => t.Assignee)
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes for common queries
        builder.HasIndex(t => t.ProjectId);
        builder.HasIndex(t => t.AssigneeId);
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => new { t.ProjectId, t.Status });
    }
}
