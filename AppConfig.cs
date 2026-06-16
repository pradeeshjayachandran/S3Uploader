using Tomlyn;

namespace S3Uploader;

public class AppConfig
{
    public string Bucket { get; set; } = string.Empty;
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string Region { get; set; } = "us-east-1";
    public string? Prefix { get; set; }

    public static AppConfig? LoadFromFile(string path)
    {
        if (!File.Exists(path))
            return null;

        var toml = File.ReadAllText(path);
        var model = TomlSerializer.Deserialize<TomlConfigModel>(toml, new TomlSerializerOptions());

        if (model is null)
            return null;

        return new AppConfig
        {
            Bucket = model.bucket ?? string.Empty,
            AccessKey = model.access_key ?? string.Empty,
            SecretKey = model.secret_key ?? string.Empty,
            Region = model.region ?? "us-east-1",
            Prefix = model.prefix
        };
    }

    public static string DefaultConfigPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".s3uploader.toml");

    private sealed class TomlConfigModel
    {
        public string? bucket { get; set; }
        public string? access_key { get; set; }
        public string? secret_key { get; set; }
        public string? region { get; set; }
        public string? prefix { get; set; }
    }
}
