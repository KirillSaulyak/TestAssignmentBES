namespace TaskTracker.Infrastructure.Persistence.Seed;

internal static class SeedIds
{
    public static readonly Guid StatusToDo = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid StatusInProgress = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid StatusDone = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static readonly Guid UserAlice = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid UserBob = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid UserCarol = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

    public static readonly Guid ProjectWebsite = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid ProjectMobile = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

    public static readonly Guid TaskLanding = Guid.Parse("a1a1a1a1-a1a1-a1a1-a1a1-a1a1a1a1a1a1");
    public static readonly Guid TaskAuth = Guid.Parse("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2");
    public static readonly Guid TaskPush = Guid.Parse("c3c3c3c3-c3c3-c3c3-c3c3-c3c3c3c3c3c3");
    public static readonly Guid TaskRelease = Guid.Parse("d4d4d4d4-d4d4-d4d4-d4d4-d4d4d4d4d4d4");

    public static readonly Guid CommentLanding = Guid.Parse("e5e5e5e5-e5e5-e5e5-e5e5-e5e5e5e5e5e5");
    public static readonly Guid CommentAuth = Guid.Parse("f6f6f6f6-f6f6-f6f6-f6f6-f6f6f6f6f6f6");

    public static readonly Guid AttachmentSpec = Guid.Parse("17171717-1717-1717-1717-171717171717");
}
