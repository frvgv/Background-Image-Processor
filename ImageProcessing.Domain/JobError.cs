using System;

namespace ImageProcessing.Domain;

public record JobError
{
    public string Message { get; }

    public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;

    public Guid? ImageId { get; }
    private JobError(string message, Guid? imageId)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Error message cannot be null or empty.", nameof(message));
        }

        Message = message;

        if (imageId != null && imageId != Guid.Empty)
        {
            ImageId = imageId;
        }
    }

    public static JobError ForJob(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Error message cannot be null or empty.", nameof(message));
        }

        JobError error = new JobError(message, null);
        return error;
    }

    public static JobError ForImage(string message, Guid imageId)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Error message cannot be null or empty.", nameof(message));
        }

        if (imageId == Guid.Empty)
        {
            throw new ArgumentException("Image ID cannot be an empty GUID.", nameof(imageId));
        }

        JobError error = new JobError(message, imageId);
        return error;
    }
}
