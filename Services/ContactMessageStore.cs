using System.Text.Json;
using PortfolioWebApp.Models;

namespace PortfolioWebApp.Services;

public interface IContactMessageStore
{
    Task SaveAsync(ContactFormModel form, CancellationToken cancellationToken = default);
}

public sealed class ContactMessageStore : IContactMessageStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _messagesFilePath;
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    public ContactMessageStore(IWebHostEnvironment env)
    {
        _messagesFilePath = Path.Combine(env.ContentRootPath, "Data", "messages.json");
    }

    public async Task SaveAsync(ContactFormModel form, CancellationToken cancellationToken = default)
    {
        var submission = new ContactSubmission
        {
            Name = form.Name.Trim(),
            Email = form.Email.Trim(),
            Subject = form.Subject.Trim(),
            Message = form.Message.Trim(),
            SubmittedAtUtc = DateTimeOffset.UtcNow
        };

        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            var directory = Path.GetDirectoryName(_messagesFilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            List<ContactSubmission> messages = [];
            if (File.Exists(_messagesFilePath))
            {
                var existingJson = await File.ReadAllTextAsync(_messagesFilePath, cancellationToken);
                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    messages = JsonSerializer.Deserialize<List<ContactSubmission>>(existingJson) ?? [];
                }
            }

            messages.Insert(0, submission);
            var updatedJson = JsonSerializer.Serialize(messages, JsonOptions);
            await File.WriteAllTextAsync(_messagesFilePath, updatedJson, cancellationToken);
        }
        finally
        {
            _writeLock.Release();
        }
    }
}
