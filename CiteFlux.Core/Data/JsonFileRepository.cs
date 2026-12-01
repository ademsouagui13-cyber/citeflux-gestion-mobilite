using System.Text.Json;
using CiteFlux.Core.Models;

namespace CiteFlux.Core.Data;

/// <summary>
/// Référentiel générique assurant la persistance sur disque au format JSON.
/// Hérite de InMemoryRepository pour offrir à la fois la rapidité de la mémoire
/// et la durabilité du fichier sans rupture d'interface (LSP).
/// </summary>
public class JsonFileRepository<T> : InMemoryRepository<T> where T : class, IIdentifiable
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public string FilePath => _filePath;

    public JsonFileRepository(string filePath)
    {
        _filePath = filePath;
        // Créer le dossier parent si nécessaire
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    /// <summary>
    /// Sauvegarde l'ensemble des entités en mémoire dans le fichier JSON.
    /// </summary>
    public void Sauvegarder()
    {
        var entities = _storage.Values.ToList();
        string json = JsonSerializer.Serialize(entities, SerializerOptions);
        File.WriteAllText(_filePath, json);
    }

    /// <summary>
    /// Recharge les entités depuis le fichier JSON en écrasant la mémoire vive actuelle.
    /// </summary>
    public void Charger()
    {
        if (!File.Exists(_filePath)) return;

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json)) return;

        var entities = JsonSerializer.Deserialize<List<T>>(json, SerializerOptions);
        _storage.Clear();

        if (entities != null)
        {
            foreach (var entity in entities)
            {
                _storage[entity.Id] = entity;
            }
        }
    }
}
