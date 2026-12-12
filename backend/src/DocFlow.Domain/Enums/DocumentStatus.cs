namespace DocFlow.Domain.Enums;

public enum DocumentStatus
{
    Pending = 1,

    Queued = 2,

    Processing = 3,

    Downloaded = 4,

    Validated = 5,

    Protected = 6,

    Uploading = 7,

    Completed = 8,

    Failed = 9,

    DeadLettered = 10

}