using System;

namespace ImageProcessing.Domain;

public record FilePath
{
    public string Path { get; init; }

    public FilePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("File path cannot be null or empty.", nameof(path));
        }

        Path = path;
    }

    public override string ToString() => Path;
}
