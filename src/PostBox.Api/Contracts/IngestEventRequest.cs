using System.ComponentModel.DataAnnotations;

namespace PostBox.Api.Contracts;

public sealed record IngestEventRequest(
    [Required, MaxLength(150)] string EventType,
    [Required, MaxLength(100)] string SourceSystem,
    [Required] string Payload
);
