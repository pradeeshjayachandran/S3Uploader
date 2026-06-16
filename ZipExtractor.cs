using System.IO.Compression;

namespace S3Uploader;

public static class ZipExtractor
{
    public static string Extract(string zipPath, string? outputDir = null)
    {
        if (!File.Exists(zipPath))
            throw new FileNotFoundException($"Zip file not found: {zipPath}");

        var extractTo = outputDir ?? Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(extractTo);

        Console.WriteLine($"Extracting {zipPath} -> {extractTo}");
        ZipFile.ExtractToDirectory(zipPath, extractTo, overwriteFiles: true);

        return extractTo;
    }

    public static IEnumerable<string> GetFiles(string directory) =>
        Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories);
}
