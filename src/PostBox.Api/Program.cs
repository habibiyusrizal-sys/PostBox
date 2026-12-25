using Microsoft.EntityFrameworkCore;
using PostBox.Api.Contracts;
using PostBox.Application.Entities;
using PostBox.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
string connectionString =
    builder.Configuration.GetConnectionString("PostBoxDb")
    ?? throw new InvalidOperationException("Connection string 'PostBoxDb' not found");

builder.Services.AddDbContext<PostBoxDbContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost(
    "/api/events",
    async (
        IngestEventRequest request,
        PostBoxDbContext dbContext,
        CancellationToken cancellationToken
    ) =>
    {
        IntegrationEvent integrationEvent = IntegrationEvent.Create(
            request.EventType,
            request.SourceSystem,
            request.Payload
        );

        dbContext.IntegrationEvents.Add(integrationEvent);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Created(
            $"/api/events/{integrationEvent.Id}",
            new
            {
                integrationEvent.Id,
                Status = integrationEvent.Status.ToString(),
                integrationEvent.CreatedAt,
            }
        );
    }
);

app.MapGet(
    "/api/events/{id:guid}",
    async (Guid id, PostBoxDbContext dbContext, CancellationToken cancellationToken) =>
    {
        IntegrationEvent? integrationEvent = await dbContext
            .IntegrationEvents.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (integrationEvent is null)
        {
            return Results.NotFound();
        }

        return Results.Ok(
            new
            {
                integrationEvent.Id,
                integrationEvent.EventType,
                integrationEvent.SourceSystem,
                integrationEvent.Payload,
                Status = integrationEvent.Status.ToString(),
                integrationEvent.CreatedAt,
                integrationEvent.UpdatedAt,
            }
        );
    }
);

app.Run();
