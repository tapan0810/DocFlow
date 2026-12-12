
using DocFlow.Domain.Enums;
using DockFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

/// <summary>
/// Represents one Excel upload request submitted to DocFlow.
/// </summary>
public class UploadRequest
{
    public Guid Id { get; private set; }

    public string OriginalFileName { get; private set; } = string.Empty;

    public RequestStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? CompletedAtUtc { get; private set; }

    // Required by Entity Framework Core.
    // EF Core uses this constructor when materializing entities.
    private UploadRequest()
    {
    }

    public UploadRequest(string originalFileName)
    {
        if (string.IsNullOrWhiteSpace(originalFileName))
        {
            throw new ArgumentException(
                "Original file name cannot be empty.",
                nameof(originalFileName));
        }

        Id = Guid.NewGuid();
        OriginalFileName = originalFileName;
        Status = RequestStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void StartProcessing()
    {
        if (Status != RequestStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Cannot start processing a request in {Status} status.");
        }

        Status = RequestStatus.Processing;
    }

    public void Complete()
    {
        EnsureProcessing();

        Status = RequestStatus.Completed;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void CompletePartially()
    {
        EnsureProcessing();

        Status = RequestStatus.PartiallyCompleted;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void Fail()
    {
        EnsureProcessing();

        Status = RequestStatus.Failed;
        CompletedAtUtc = DateTime.UtcNow;
    }

    private void EnsureProcessing()
    {
        if (Status != RequestStatus.Processing)
        {
            throw new InvalidOperationException(
                $"Cannot complete a request in {Status} status.");
        }
    }
}
