using Amazon.S3;
using Amazon.S3.Model;
using Amazon;

namespace S3Uploader;

public class S3UploaderService
{
    private readonly AmazonS3Client _client;
    private readonly string _bucket;
    private readonly string? _prefix;

    public S3UploaderService(AppConfig config)
    {
        _bucket = config.Bucket;
        _prefix = config.Prefix;

        var credentials = new Amazon.Runtime.BasicAWSCredentials(config.AccessKey, config.SecretKey);
        var region = RegionEndpoint.GetBySystemName(config.Region);
        _client = new AmazonS3Client(credentials, region);
    }

    public async Task UploadFilesAsync(IEnumerable<string> filePaths, string baseDirectory, CancellationToken ct = default)
    {
        foreach (var filePath in filePaths)
        {
            ct.ThrowIfCancellationRequested();

            var relativePath = Path.GetRelativePath(baseDirectory, filePath);
            var s3Key = string.IsNullOrEmpty(_prefix)
                ? relativePath.Replace('\\', '/')
                : $"{_prefix.TrimEnd('/')}/{relativePath.Replace('\\', '/')}";

            Console.WriteLine($"Uploading: {relativePath} -> s3://{_bucket}/{s3Key}");

            await using var stream = File.OpenRead(filePath);
            var request = new PutObjectRequest
            {
                BucketName = _bucket,
                Key = s3Key,
                InputStream = stream,
                ContentType = GetContentType(filePath)
            };

            var response = await _client.PutObjectAsync(request, ct);
            Console.WriteLine($"  OK ({(int)response.HttpStatusCode})");
        }
    }

    private static string GetContentType(string filePath) =>
        Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".json" => "application/json",
            ".xml" => "application/xml",
            ".txt" => "text/plain",
            ".zip" => "application/zip",
            _ => "application/octet-stream"
        };
}
