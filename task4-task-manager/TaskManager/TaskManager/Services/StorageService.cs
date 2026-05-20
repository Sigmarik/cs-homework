using System.Text.Json;

namespace TaskManager.Services;

public static class StorageService
{
    public static async Task SaveToFileAsync<TData>(string filePath, IEnumerable<TData> data)
    {
        using FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096, useAsync: true);
        await JsonSerializer.SerializeAsync(fileStream, data);
    }

    public static async Task<List<TData>> LoadFromFileAsync<TData>(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new List<TData>();
        }

        using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true);
        var loadedData = await JsonSerializer.DeserializeAsync<List<TData>>(fileStream);
        return loadedData ?? new List<TData>();
    }
}

