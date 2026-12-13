using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Configurations
{
    public class TaskAttachmentConfiguration : IEntityTypeConfiguration<TaskAttachment>
    {
        public void Configure(EntityTypeBuilder<TaskAttachment> builder)
        {
            builder.HasKey(attachment => attachment.Id);

            builder.Property(attachment => attachment.FileName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(attachment => attachment.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(attachment => attachment.CreatedAt)
                .IsRequired();

            builder.Property(attachment => attachment.FileSize)
                .IsRequired();

            builder.ToTable(table =>
                table.HasCheckConstraint("CK_TaskAttachments_FileSize", "\"FileSize\" >= 0"));

            builder.HasOne(attachment => attachment.Task)
                .WithMany(task => task.Attachments)
                .HasForeignKey(attachment => attachment.WorkTaskId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(attachment => attachment.UploadedBy)
                .WithMany(user => user.Attachments)
                .HasForeignKey(attachment => attachment.UploadedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
