using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Configurations
{
    public class WorkTaskConfiguration : IEntityTypeConfiguration<WorkTask>
    {
        public void Configure(EntityTypeBuilder<WorkTask> builder)
        {
            builder.HasKey(task => task.Id);

            builder.Property(task => task.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(task => task.Description)
                .IsRequired()
                .HasMaxLength(4000);

            builder.Property(t => t.CreatedAt)
            .IsRequired();

            builder.HasOne(task => task.Status)
                .WithMany(status => status.Tasks)
                .HasForeignKey(task => task.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(task => task.CreatedBy)
                .WithMany(user => user.CreatedTasks)
                .HasForeignKey(task => task.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(task => task.Assignees)
                .WithMany(user => user.AssignedTasks)
                .UsingEntity(join => join.ToTable("WorkTaskAssignees"));

            builder.HasMany(task => task.Comments)
                .WithOne(comment => comment.Task)
                .HasForeignKey(comment => comment.WorkTaskId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(task => task.Attachments)
                .WithOne(attachment => attachment.Task)
                .HasForeignKey(attachment => attachment.WorkTaskId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
