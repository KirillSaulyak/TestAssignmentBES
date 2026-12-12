using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskTracker.Domain.Entities;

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
        }
    }
}
