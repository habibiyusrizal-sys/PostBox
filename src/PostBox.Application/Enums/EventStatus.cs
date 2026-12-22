using System;

namespace PostBox.Application.Enums;

public enum EventStatus
{
    Pending = 0,
    Processing = 1,
    Completed = 2,
    Failed = 3,
    DeadLetter = 4,
}
