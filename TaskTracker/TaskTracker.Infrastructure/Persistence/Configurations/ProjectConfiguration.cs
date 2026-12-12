using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.HasKey(project => project.Id);

            builder.Property(project => project.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(project => project.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.HasOne(project => project.CreatedBy)
                .WithMany(user => user.CreatedProjects)
                .HasForeignKey(project => project.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(project => project.Members)
                .WithMany(user => user.Projects)
                .UsingEntity(join => join.ToTable("ProjectMembers"));

            builder.HasMany(project => project.Tasks)
                .WithOne(task => task.Project)
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
