using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using TaskTracker.Infrastructure;
using TaskTracker.Infrastructure.Persistence;
using TaskTracker.Infrastructure.Persistence.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "TaskTracker API";
        document.Info.Version = "v1";
        document.Info.Description =
            """
            Engineering project task tracker API.

            Base URL (Docker Compose): http://localhost:8080
            Base URL (local `dotnet run`): http://localhost:5080
            OpenAPI JSON: /openapi/v1.json
            Swagger UI: /swagger

            Authentication is specified as JWT Bearer for the frontend contract.
            The token is not validated in this assignment; endpoints currently return stubs.
            When calling from Swagger UI you may leave Authorize empty.

            Error responses use RFC 9110 Problem Details (`application/problem+json`):
            `type`, `title`, `status`, `detail`.
            Typical codes: 400 validation, 401 missing/invalid token (after JWT is implemented), 404 not found.
            """;

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description =
                "JWT Bearer token. Example: `Authorization: Bearer {token}`. " +
                "Not enforced yet; documented for the frontend contract."
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

        return Task.CompletedTask;
    });
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TaskTrackerDbContext>();
    await dbContext.Database.MigrateAsync();

    if (app.Environment.IsDevelopment())
    {
        await DbSeeder.SeedAsync(dbContext);
    }
}

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "TaskTracker API v1");
    options.RoutePrefix = "swagger";
});

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
