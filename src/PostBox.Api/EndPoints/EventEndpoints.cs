using System;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PostBox.Api.Contracts;
using PostBox.Application.Entities;
using PostBox.Infrastructure.Persistence;

namespace PostBox.Api.EndPoints;

public static class EventEndpoints
{
    public static IEndpointRouteBuilder MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/events");

        group.MapPost("/", IngestEventAsync).WithName("IngestEvent");
        group.MapGet("/{id:guid}", GetEventByIdAsync);

        return app;
    }

    private static async Task<IResult> IngestEventAsync(
        IngestEventRequest request,
        IValidator<IngestEventRequest> validator,
        PostBoxDbContext dbContext,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken
    )
    {
        ILogger logger = loggerFactory.CreateLogger("PostBox.Api.EventEndpoints.");

        ValidationResult validationResult = await validator.ValidateAsync(
            request,
            cancellationToken
        );

        if (!validationResult.IsValid)
        {
            logger.LogWarning(
                "Validation failed for incoming event {EventType} from {SourceSystem}",
                request.EventType,
                request.SourceSystem
            );

            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        try
        {
            IntegrationEvent integrationEvent = IntegrationEvent.Create(
                request.EventType,
                request.SourceSystem,
                request.Payload
            );

            dbContext.IntegrationEvents.Add(integrationEvent);
            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "Ingested integration event {EventId} ({EventType}) from {SourceSystem}",
                integrationEvent.Id,
                integrationEvent.EventType,
                integrationEvent.SourceSystem
            );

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
        catch (DbUpdateException ex)
        {
            logger.LogError(
                ex,
                "Database error while persisting event {EventType} from {SourceSystem}",
                request.EventType,
                request.SourceSystem
            );

            return Results.Problem(
                title: "Failed to persist integrastion event. ",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    private static async Task<IResult> GetEventByIdAsync(
        Guid id,
        PostBoxDbContext dbContext,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken
    )
    {
        ILogger logger = loggerFactory.CreateLogger("PostBox.Api.EventEndpoints");

        try
        {
            IntegrationEvent integrationEvent =
                await dbContext
                    .IntegrationEvents.AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
                ?? throw new InvalidOperationException($"integration result not found for id {id}");

            if (integrationEvent is null)
                return Results.NotFound();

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
        catch (System.Exception ex)
        {
            logger.LogError(
                ex,
                "Unexpected error while retrieving integration event {EventId}",
                id
            );

            return Results.Problem(
                title: "Failed to retrieve integration event.",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }
}
