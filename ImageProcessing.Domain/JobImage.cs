using System;

namespace ImageProcessing.Domain;

public class JobImage
{
    public Guid Id { get; protected set; }

    public FilePath OriginalFilePath { get; protected set; }

    public FilePath? ProcessedFilePath { get; protected set; }

    public ImageStatus Status { get; protected set; }

    public int Order { get; protected set; }

    public JobError? Error { get; protected set; }



    protected JobImage(Guid id, FilePath originalFilePath, int order)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Image ID cannot be an empty GUID.", nameof(id));
        }

        Id = id;
        OriginalFilePath = originalFilePath;
        Order = order;
        Status = ImageStatus.Pending;
    }

    public static JobImage Create(FilePath originalFilePath, int order)
    {
        JobImage image = new JobImage(new Guid(), originalFilePath, order);
        return image;
    }


    public void StartProcessing()
    {
        if (Status != ImageStatus.Pending)
        {
            throw new InvalidOperationException("Only pending images can be started.");
        }

        Status = ImageStatus.Processing;
    }

    public void MarkAsProcessed(FilePath processedFilePath)
    {
        if (Status != ImageStatus.Processing)
        {
            throw new InvalidOperationException("Only processing images can be marked as processed.");
        }

        ProcessedFilePath = processedFilePath;
        Status = ImageStatus.Completed;
    }


}
