using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Configurations
{
    public class TaskCommentConfiguration : IEntityTypeConfiguration<TaskComment>
    {
        public void Configure(EntityTypeBuilder<TaskComment> builder)
        {
            builder.HasKey(comment => comment.Id);

            builder.Property(comment => comment.Content)
                .IsRequired()
                .HasMaxLength(5000);

            builder.Property(comment => comment.CreatedAt)
            .IsRequired();

            builder.HasOne(comment => comment.Task)
            .WithMany(task => task.Comments)
            .HasForeignKey(comment => comment.WorkTaskId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(comment => comment.Author)
                .WithMany(user => user.Comments)
                .HasForeignKey(comment => comment.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
