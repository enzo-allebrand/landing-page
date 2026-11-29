using System.Text.Json;
using EnzoAllebrand.Models;

namespace EnzoAllebrand.Services;

public interface IContactMessageStore
{
    Task SaveAsync(ContactFormInput input, CancellationToken cancellationToken = default);
}

public sealed class FileContactMessageStore : IContactMessageStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false
    };

    private readonly string _storagePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public FileContactMessageStore(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDirectory);
        _storagePath = Path.Combine(dataDirectory, "contact-messages.jsonl");
    }

    public async Task SaveAsync(ContactFormInput input, CancellationToken cancellationToken = default)
    {
        var record = new StoredContactMessage(
            Id: Guid.NewGuid(),
            ReceivedAtUtc: DateTimeOffset.UtcNow,
            Name: input.Name.Trim(),
            Email: input.Email.Trim(),
            Message: input.Message.Trim()
        );

        var line = JsonSerializer.Serialize(record, JsonOptions) + Environment.NewLine;

        await _lock.WaitAsync(cancellationToken);
        try
        {
            await File.AppendAllTextAsync(_storagePath, line, cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }
}
