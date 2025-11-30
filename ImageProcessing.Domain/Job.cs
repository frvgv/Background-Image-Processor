using System;

namespace ImageProcessing.Domain;

public class Job
{
    public Guid Id { get; protected set; }

    public DateTimeOffset CreatedAt { get; protected set; }

    public DateTimeOffset UpdatedAt { get; protected set; }

    public JobStatus Status { get; protected set; }

    public List<JobImage> Images { get; protected set; }

    public List<JobError> Errors { get; protected set; }

    public int Progress { get; protected set; }



    protected Job(IEnumerable<JobImage> images)
    {

        Id = Guid.NewGuid();
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
        Status = JobStatus.Pending;
        Images = new List<JobImage>();
        Errors = new List<JobError>();
        Images.AddRange(images);
        Progress = 0;
    }

    public static Job Create(IEnumerable<JobImage> images)
    {
        if (images == null || !images.Any())
        {
            throw new ArgumentException("A job must contain at least one image.", nameof(images));
        }

        Job job = new Job(images);
        return job;
    }

    public void StartProcessing()
    {
        if (Status != JobStatus.Pending)
        {
            throw new InvalidOperationException("Only pending jobs can be started.");
        }

        Status = JobStatus.Processing;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkImageAsProcessed(Guid imageId, FilePath processedFilePath)
    {
        JobImage? image = Images.FirstOrDefault(i => i.Id == imageId);
        if (image == null)
        {
            throw new ArgumentException("Image not found in the job.", nameof(imageId));
        }

        image.MarkAsProcessed(processedFilePath);
        UpdateProgress();
    }

    protected void UpdateProgress()
    {
        int count = Images.Count(i => i.Status == ImageStatus.Completed);

        Progress = count;
        UpdatedAt = DateTimeOffset.UtcNow;

        if (Progress == Images.Count)
        {
            CompleteJob();
        }
    }

    private void CompleteJob()
    {
        throw new NotImplementedException();
    }
}
