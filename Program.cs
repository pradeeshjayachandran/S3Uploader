using System.CommandLine;
using S3Uploader;

var zipArgument = new Argument<FileInfo>("zip-file") { Description = "Path to the zip file to extract and upload" };

var bucketOption = new Option<string?>("--bucket", ["-b"]) { Description = "S3 bucket name" };
var accessKeyOption = new Option<string?>("--access-key", ["-a"]) { Description = "AWS access key ID" };
var secretKeyOption = new Option<string?>("--secret-key", ["-s"]) { Description = "AWS secret access key" };
var regionOption = new Option<string?>("--region", ["-r"]) { Description = "AWS region (default: us-east-1)" };
var prefixOption = new Option<string?>("--prefix", ["-p"]) { Description = "S3 key prefix (folder) for uploaded files" };
var configOption = new Option<FileInfo?>("--config", ["-c"]) { Description = "Path to TOML config file (default: ~/.s3uploader.toml)" };
var extractDirOption = new Option<DirectoryInfo?>("--extract-dir", ["-e"]) { Description = "Directory to extract zip into (default: temp directory)" };

var uploadCommand = new Command("upload", "Extract a zip file and upload its contents to S3")
{
    zipArgument,
    bucketOption,
    accessKeyOption,
    secretKeyOption,
    regionOption,
    prefixOption,
    configOption,
    extractDirOption,
};

uploadCommand.SetAction(async (parseResult, ct) =>
{
    var zipFile = parseResult.GetValue(zipArgument)!;
    var configFile = parseResult.GetValue(configOption);
    var extractDir = parseResult.GetValue(extractDirOption);

    if (configFile != null && !configFile.Exists)
    {
        Console.Error.WriteLine($"Config file not found: {configFile.FullName}");
        Environment.Exit(1);
    }

    var configPath = configFile?.FullName ?? AppConfig.DefaultConfigPath;
    var config = AppConfig.LoadFromFile(configPath) ?? new AppConfig();

    var bucket = parseResult.GetValue(bucketOption) ?? config.Bucket;
    var accessKey = parseResult.GetValue(accessKeyOption) ?? config.AccessKey;
    var secretKey = parseResult.GetValue(secretKeyOption) ?? config.SecretKey;
    var region = parseResult.GetValue(regionOption) ?? config.Region;
    var prefix = parseResult.GetValue(prefixOption) ?? config.Prefix;

    if (string.IsNullOrWhiteSpace(bucket))
    {
        Console.Error.WriteLine("Error: S3 bucket name is required (--bucket or config file).");
        Environment.Exit(1);
    }
    if (string.IsNullOrWhiteSpace(accessKey))
    {
        Console.Error.WriteLine("Error: AWS access key is required (--access-key or config file).");
        Environment.Exit(1);
    }
    if (string.IsNullOrWhiteSpace(secretKey))
    {
        Console.Error.WriteLine("Error: AWS secret key is required (--secret-key or config file).");
        Environment.Exit(1);
    }

    var resolvedConfig = new AppConfig
    {
        Bucket = bucket,
        AccessKey = accessKey,
        SecretKey = secretKey,
        Region = region,
        Prefix = prefix
    };

    bool createdTempDir = false;
    string? extractedPath = null;

    try
    {
        extractedPath = ZipExtractor.Extract(zipFile.FullName, extractDir?.FullName);
        createdTempDir = extractDir == null;

        var files = ZipExtractor.GetFiles(extractedPath).ToList();
        Console.WriteLine($"Found {files.Count} file(s) to upload.");

        var uploader = new S3UploaderService(resolvedConfig);
        await uploader.UploadFilesAsync(files, extractedPath, ct);

        Console.WriteLine($"\nDone. {files.Count} file(s) uploaded to s3://{bucket}/.");
    }
    finally
    {
        if (createdTempDir && extractedPath != null && Directory.Exists(extractedPath))
            Directory.Delete(extractedPath, recursive: true);
    }
});

var initConfigCommand = new Command("init-config", "Create a sample TOML config file")
{
    configOption
};

initConfigCommand.SetAction((parseResult) =>
{
    var configFile = parseResult.GetValue(configOption);
    var outputPath = configFile?.FullName ?? AppConfig.DefaultConfigPath;

    if (File.Exists(outputPath))
    {
        Console.WriteLine($"Config file already exists: {outputPath}");
        return;
    }

    File.WriteAllText(outputPath, """
        bucket     = "my-s3-bucket"
        access_key = "AKIAIOSFODNN7EXAMPLE"
        secret_key = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY"
        region     = "us-east-1"
        # prefix   = "uploads"
        """);

    Console.WriteLine($"Sample config written to: {outputPath}");
    Console.WriteLine("Edit it with your real credentials before use.");
});

var rootCommand = new RootCommand("S3Uploader — extract a zip file and upload its contents to an S3 bucket")
{
    uploadCommand,
    initConfigCommand,
};

await rootCommand.Parse(args).InvokeAsync();
