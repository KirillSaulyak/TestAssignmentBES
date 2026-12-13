using Microsoft.EntityFrameworkCore;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    private static readonly DateTimeOffset SeededAt =
        new(2026, 1, 15, 10, 0, 0, TimeSpan.Zero);

    public static async Task SeedAsync(TaskTrackerDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Users.AnyAsync(user => user.Id == SeedIds.UserAlice, cancellationToken))
        {
            return;
        }

        var alice = new User
        {
            Id = SeedIds.UserAlice,
            Name = "Alice Johnson",
            Email = "alice@tasktracker.local",
            CreatedAt = SeededAt
        };
        var bob = new User
        {
            Id = SeedIds.UserBob,
            Name = "Bob Smith",
            Email = "bob@tasktracker.local",
            CreatedAt = SeededAt.AddHours(1)
        };
        var carol = new User
        {
            Id = SeedIds.UserCarol,
            Name = "Carol Davis",
            Email = "carol@tasktracker.local",
            CreatedAt = SeededAt.AddHours(2)
        };

        var website = new Project
        {
            Id = SeedIds.ProjectWebsite,
            Name = "Company Website",
            Description = "Public marketing site and CMS.",
            CreatedAt = SeededAt.AddDays(1),
            UpdatedAt = SeededAt.AddDays(3),
            CreatedById = alice.Id,
            CreatedBy = alice
        };
        website.Members.Add(alice);
        website.Members.Add(bob);

        var mobile = new Project
        {
            Id = SeedIds.ProjectMobile,
            Name = "Mobile App",
            Description = "Customer-facing iOS and Android application.",
            CreatedAt = SeededAt.AddDays(2),
            UpdatedAt = SeededAt.AddDays(4),
            CreatedById = bob.Id,
            CreatedBy = bob
        };
        mobile.Members.Add(bob);
        mobile.Members.Add(carol);

        var landing = new WorkTask
        {
            Id = SeedIds.TaskLanding,
            ProjectId = website.Id,
            Project = website,
            StatusId = SeedIds.StatusDone,
            Title = "Design landing page",
            Description = "Create the first-screen layout and copy.",
            DueDate = SeededAt.AddDays(10),
            CreatedAt = SeededAt.AddDays(2),
            UpdatedAt = SeededAt.AddDays(8),
            CreatedById = alice.Id,
            CreatedBy = alice
        };
        landing.Assignees.Add(alice);

        var auth = new WorkTask
        {
            Id = SeedIds.TaskAuth,
            ProjectId = website.Id,
            Project = website,
            StatusId = SeedIds.StatusInProgress,
            Title = "Implement authentication",
            Description = "Add sign-in and session handling for editors.",
            DueDate = SeededAt.AddDays(14),
            CreatedAt = SeededAt.AddDays(3),
            UpdatedAt = SeededAt.AddDays(5),
            CreatedById = alice.Id,
            CreatedBy = alice
        };
        auth.Assignees.Add(bob);

        var push = new WorkTask
        {
            Id = SeedIds.TaskPush,
            ProjectId = mobile.Id,
            Project = mobile,
            StatusId = SeedIds.StatusToDo,
            Title = "Push notifications",
            Description = "Send order status updates to mobile clients.",
            DueDate = SeededAt.AddDays(21),
            CreatedAt = SeededAt.AddDays(4),
            UpdatedAt = SeededAt.AddDays(4),
            CreatedById = bob.Id,
            CreatedBy = bob
        };
        push.Assignees.Add(carol);

        var release = new WorkTask
        {
            Id = SeedIds.TaskRelease,
            ProjectId = mobile.Id,
            Project = mobile,
            StatusId = SeedIds.StatusToDo,
            Title = "Prepare store release",
            Description = "Collect screenshots, privacy text, and build artifacts.",
            DueDate = SeededAt.AddDays(30),
            CreatedAt = SeededAt.AddDays(5),
            UpdatedAt = SeededAt.AddDays(5),
            CreatedById = carol.Id,
            CreatedBy = carol
        };
        release.Assignees.Add(bob);
        release.Assignees.Add(carol);

        var landingComment = new TaskComment
        {
            Id = SeedIds.CommentLanding,
            WorkTaskId = landing.Id,
            Task = landing,
            Content = "Hero section approved. Ready to mark as done.",
            CreatedAt = SeededAt.AddDays(7),
            UpdatedAt = SeededAt.AddDays(7),
            CreatedById = bob.Id,
            Author = bob
        };

        var authComment = new TaskComment
        {
            Id = SeedIds.CommentAuth,
            WorkTaskId = auth.Id,
            Task = auth,
            Content = "OAuth provider is wired; session cookies still need tests.",
            CreatedAt = SeededAt.AddDays(6),
            UpdatedAt = SeededAt.AddDays(6),
            CreatedById = alice.Id,
            Author = alice
        };

        var specAttachment = new TaskAttachment
        {
            Id = SeedIds.AttachmentSpec,
            WorkTaskId = landing.Id,
            Task = landing,
            UploadedById = alice.Id,
            UploadedBy = alice,
            FileName = "landing-spec.pdf",
            ContentType = "application/pdf",
            FileSize = 248_832,
            CreatedAt = SeededAt.AddDays(2).AddHours(3)
        };

        dbContext.Users.AddRange(alice, bob, carol);
        dbContext.Projects.AddRange(website, mobile);
        dbContext.WorkTasks.AddRange(landing, auth, push, release);
        dbContext.TaskComments.AddRange(landingComment, authComment);
        dbContext.TaskAttachments.Add(specAttachment);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
