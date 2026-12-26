using System;
using System.Text.Json;
using FluentValidation;
using PostBox.Api.Contracts;

namespace PostBox.Api.Validators;

public class IngestEventRequestValidator : AbstractValidator<IngestEventRequest>
{
    public IngestEventRequestValidator()
    {
        RuleFor(x => x.EventType)
            .NotEmpty()
            .WithMessage("EventType is required.")
            .MaximumLength(150)
            .WithMessage("EventType must not exceed 150 characters.");

        RuleFor(x => x.SourceSystem)
            .NotEmpty()
            .WithMessage("SourceSystem is required.")
            .MaximumLength(100)
            .WithMessage("SourceSystem must not exceed 100 characters.");

        RuleFor(x => x.Payload)
            .NotEmpty()
            .WithMessage("Payload is required.")
            .Must(BeValidJson)
            .WithMessage("Payload must be valid JSON.");
    }

    private static bool BeValidJson(string payload)
    {
        if (string.IsNullOrWhiteSpace(payload))
        {
            return false;
        }

        try
        {
            using JsonDocument _ = JsonDocument.Parse(payload);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
