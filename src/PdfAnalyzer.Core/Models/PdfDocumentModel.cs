using UglyToad.PdfPig;

namespace PdfAnalyzer.Core.Models;

public class PdfDocumentModel : IDisposable
{
    public string FilePath { get; init; } = string.Empty;
    public string FileName => System.IO.Path.GetFileName(FilePath);
    public int PageCount { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Creator { get; init; } = string.Empty;
    public string Producer { get; init; } = string.Empty;
    public string PdfVersion { get; init; } = string.Empty;

    internal PdfDocument? PdfPigDocument { get; set; }

    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<T> AccessDocumentAsync<T>(Func<PdfDocument, T> action)
    {
        await _lock.WaitAsync();
        try
        {
            if (PdfPigDocument == null)
                throw new ObjectDisposedException(nameof(PdfDocumentModel));
            return action(PdfPigDocument);
        }
        finally
        {
            _lock.Release();
        }
    }

    public void Dispose()
    {
        _lock.Wait();
        try
        {
            PdfPigDocument?.Dispose();
            PdfPigDocument = null;
        }
        finally
        {
            _lock.Release();
        }
        _lock.Dispose();
        GC.SuppressFinalize(this);
    }
}
