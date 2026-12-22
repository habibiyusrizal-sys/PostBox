using System;
using PostBox.Application.Enums;

namespace PostBox.Application.Entities;

public class IntegrationEvent
{
    public Guid Id { get; private set; }
    public string EventType { get; private set; }
    public string SourceSystem { get; private set; }
    public string Payload { get; private set; }
    public EventStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private IntegrationEvent()
    {
        EventType = string.Empty;
        SourceSystem = string.Empty;
        Payload = string.Empty;
    }

    public static IntegrationEvent Create(string eventType, string sourceSystem, string payLoad)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        return new IntegrationEvent
        {
            Id = Guid.NewGuid(),
            EventType = eventType,
            SourceSystem = sourceSystem,
            Payload = payLoad,
            Status = EventStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    public void MarkAsProcessing()
    {
        Status = EventStatus.Processing;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsCompleted()
    {
        Status = EventStatus.Completed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsFailed()
    {
        Status = EventStatus.Failed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsDeadLetter()
    {
        Status = EventStatus.DeadLetter;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
