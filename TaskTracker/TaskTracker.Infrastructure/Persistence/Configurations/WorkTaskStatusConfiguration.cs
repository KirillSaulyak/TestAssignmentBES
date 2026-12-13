using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskTracker.Domain.Entities;
using TaskTracker.Infrastructure.Persistence.Seed;

namespace TaskTracker.Infrastructure.Persistence.Configurations
{
    public class WorkTaskStatusConfiguration : IEntityTypeConfiguration<WorkTaskStatus>
    {
        public void Configure(EntityTypeBuilder<WorkTaskStatus> builder)
        {
            builder.HasKey(status => status.Id);

            builder.Property(status => status.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(status => status.Description)
                .HasMaxLength(500);

            builder.HasIndex(status => status.Name)
                .IsUnique();

            builder.HasData(
                new WorkTaskStatus
                {
                    Id = SeedIds.StatusToDo,
                    Name = "To Do",
                    Description = "Task is ready to be started."
                },
                new WorkTaskStatus
                {
                    Id = SeedIds.StatusInProgress,
                    Name = "In Progress",
                    Description = "Task is currently being worked on."
                },
                new WorkTaskStatus
                {
                    Id = SeedIds.StatusDone,
                    Name = "Done",
                    Description = "Task is completed."
                });
        }
    }
}
