using ElectronicsStore.Models;
using System.Text.Json;

namespace ElectronicsStore.Services;

public static class JsonStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static List<Product> Load(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<Product>>(json, Options) ?? new List<Product>();
    }

    public static void Save(string path, IEnumerable<Product> products)
    {
        string json = JsonSerializer.Serialize(products, Options);
        File.WriteAllText(path, json);
    }
}
