using System.Text.Json;
using OrderFlow.Console.Models;
using OrderFlow.Console.Persistence;
using OrderFlow.Console.Services;

namespace OrderFlow.Console.Watchers;

public class InboxWatcher : IDisposable
{
    private const int MaxReadAttempts = 5;

    private readonly string _inboxPath;
    private readonly string _processedPath;
    private readonly string _failedPath;
    private readonly OrderPipeline _pipeline;
    private readonly FileSystemWatcher _watcher;
    private readonly SemaphoreSlim _semaphore = new(2);
    private readonly HashSet<string> _processing = new();
    private readonly object _processingLock = new();

    public InboxWatcher(string inboxPath, OrderPipeline pipeline)
    {
        _inboxPath = inboxPath;
        _pipeline = pipeline;
        _processedPath = Path.Combine(_inboxPath, "processed");
        _failedPath = Path.Combine(_inboxPath, "failed");

        Directory.CreateDirectory(_inboxPath);
        Directory.CreateDirectory(_processedPath);
        Directory.CreateDirectory(_failedPath);

        _watcher = new FileSystemWatcher(_inboxPath, "*.json")
        {
            EnableRaisingEvents = false
        };
        _watcher.Created += OnFileCreated;
    }

    public void Start()
    {
        _watcher.EnableRaisingEvents = true;
        System.Console.WriteLine($"  [WATCHER] Obserwuje katalog: {_inboxPath}");
    }

    private void OnFileCreated(object sender, FileSystemEventArgs e)
    {
        // FileSystemWatcher moze odpalic Created kilka razy dla tego samego pliku -
        // HashSet pilnuje, zeby kazdy plik trafil do przetworzenia tylko raz.
        lock (_processingLock)
        {
            if (!_processing.Add(e.FullPath))
            {
                return;
            }
        }

        _ = ProcessFileAsync(e.FullPath);
    }

    private async Task ProcessFileAsync(string filePath)
    {
        await _semaphore.WaitAsync();
        try
        {
            System.Console.WriteLine($"  [WATCHER] Wykryto plik: {Path.GetFileName(filePath)}");

            var content = await ReadFileWithRetryAsync(filePath);
            var orders = JsonSerializer.Deserialize<List<Order>>(content, OrderRepository.JsonOptions)
                         ?? new List<Order>();

            System.Console.WriteLine($"  [WATCHER] Zaimportowano {orders.Count} zamowien z {Path.GetFileName(filePath)}");

            foreach (var order in orders)
            {
                await _pipeline.ProcessOrderAsync(order);
            }

            await MoveFileAsync(filePath, _processedPath);
            System.Console.WriteLine($"  [WATCHER] Przeniesiono {Path.GetFileName(filePath)} do processed/");
        }
        catch (Exception ex)
        {
            await HandleFailureAsync(filePath, ex);
        }
        finally
        {
            _semaphore.Release();
            lock (_processingLock)
            {
                _processing.Remove(filePath);
            }
        }
    }

    // Plik moze byc jeszcze zajety przez proces, ktory go zapisuje - retry na IOException.
    private static async Task<string> ReadFileWithRetryAsync(string filePath)
    {
        await Task.Delay(Random.Shared.Next(200, 501));

        for (var attempt = 1; attempt <= MaxReadAttempts; attempt++)
        {
            try
            {
                await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var reader = new StreamReader(stream);
                return await reader.ReadToEndAsync();
            }
            catch (IOException) when (attempt < MaxReadAttempts)
            {
                await Task.Delay(200);
            }
        }

        throw new IOException($"Nie udalo sie odczytac pliku {filePath} po {MaxReadAttempts} probach.");
    }

    private static Task MoveFileAsync(string filePath, string targetDirectory)
    {
        var targetPath = Path.Combine(targetDirectory, Path.GetFileName(filePath));
        return Task.Run(() => File.Move(filePath, targetPath, overwrite: true));
    }

    private async Task HandleFailureAsync(string filePath, Exception ex)
    {
        System.Console.WriteLine($"  [WATCHER] BLAD przy przetwarzaniu {Path.GetFileName(filePath)}: {ex.Message}");

        try
        {
            var fileName = Path.GetFileName(filePath);
            if (File.Exists(filePath))
            {
                await MoveFileAsync(filePath, _failedPath);
            }

            var errorPath = Path.Combine(_failedPath, fileName + ".error.txt");
            await File.WriteAllTextAsync(errorPath, $"{DateTime.Now:O}{Environment.NewLine}{ex}");
        }
        catch (Exception moveEx)
        {
            System.Console.WriteLine($"  [WATCHER] Nie udalo sie przeniesc pliku do failed/: {moveEx.Message}");
        }
    }

    public void Dispose()
    {
        _watcher.EnableRaisingEvents = false;
        _watcher.Created -= OnFileCreated;
        _watcher.Dispose();
        _semaphore.Dispose();
    }
}
