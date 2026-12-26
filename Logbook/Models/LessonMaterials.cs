namespace Logbook.Models;

/// <summary>Dərsə əlavə olunan faylların siyahısı.</summary>
public class LessonMaterials
{
    private readonly List<string> _files = new();

    public IReadOnlyList<string> Files => _files;
    public int Count => _files.Count;


    /// <summary>Yeni faylları əlavə edir. Artıq siyahıda olanlar təkrar düşmür.</summary>
    public int Add(IEnumerable<string> paths)
    {
        int added = 0;

        foreach (var path in paths)
        {
            var fullPath = Path.GetFullPath(path);

            if (_files.Contains(fullPath, StringComparer.OrdinalIgnoreCase))
                continue;

            _files.Add(fullPath);
            added++;
        }

        return added;
    }

    public void Remove(string path)
        => _files.RemoveAll(f => string.Equals(f, path, StringComparison.OrdinalIgnoreCase));
}
