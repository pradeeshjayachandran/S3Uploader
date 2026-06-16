# S3Uploader

A .NET CLI tool that extracts a zip file and uploads its contents to an AWS S3 bucket.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download) — or publish as a self-contained executable (no SDK needed on target machine)

## Installation

```bash
git clone <repo-url>
cd S3Uploader
dotnet build
```

To produce a standalone executable that requires no .NET installation:

```bash
# Linux
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true

# macOS
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=true

# Windows
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

The binary is written to `bin/Release/net10.0/<rid>/publish/`.

## Configuration

Credentials and bucket settings can be provided via CLI flags or a TOML config file. CLI flags take precedence over the config file.

### Config file (recommended)

The default config path is `~/.s3uploader.toml`. Generate a starter file with:

```bash
dotnet run -- init-config
```

Then edit it with your real values:

```toml
bucket     = "my-s3-bucket"
access_key = "AKIAIOSFODNN7EXAMPLE"
secret_key = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY"
region     = "us-east-1"
# prefix   = "uploads"   # optional: folder prefix inside the bucket
```

You can also point to a custom config file with `--config`.

## Usage

### `upload` — extract and upload a zip

```
S3Uploader upload <zip-file> [options]
```

| Option | Short | Description |
|--------|-------|-------------|
| `--bucket` | `-b` | S3 bucket name |
| `--access-key` | `-a` | AWS access key ID |
| `--secret-key` | `-s` | AWS secret access key |
| `--region` | `-r` | AWS region (default: `us-east-1`) |
| `--prefix` | `-p` | Key prefix (folder) inside the bucket |
| `--config` | `-c` | Path to TOML config file |
| `--extract-dir` | `-e` | Directory to extract zip into (default: temp dir, auto-cleaned) |

**Examples:**

```bash
# Using a config file (auto-loaded from ~/.s3uploader.toml)
dotnet run -- upload archive.zip

# Passing credentials directly
dotnet run -- upload archive.zip --bucket my-bucket --access-key AKIA... --secret-key ...

# Upload under a folder prefix
dotnet run -- upload archive.zip --prefix releases/v1.0

# Use a custom config file
dotnet run -- upload archive.zip --config ./my-config.toml
```

### `init-config` — create a sample config file

```bash
# Write to ~/.s3uploader.toml (default)
dotnet run -- init-config

# Write to a custom path
dotnet run -- init-config --config ./my-config.toml
```

## Project structure

```
S3Uploader/
├── Program.cs            # CLI commands and entry point
├── AppConfig.cs          # TOML config loading and model
├── ZipExtractor.cs       # Zip extraction
├── S3UploaderService.cs  # S3 upload logic
└── S3Uploader.csproj
```
