using System.Text;

namespace CinemaApp.DAL.Repositories;

internal static class FileStorageHelper
{
    public const string DateFormat = "yyyy-MM-dd HH:mm";

    public static string GetFilePath(string fileName)
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, fileName);
    }

    public static IEnumerable<string[]> ReadRows(string filePath, int minColumns)
    {
        if (!File.Exists(filePath))
            yield break;

        foreach (var line in File.ReadAllLines(filePath, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split('|');
            if (parts.Length >= minColumns)
                yield return parts;
        }
    }

    public static void WriteLines(string filePath, IEnumerable<string> lines)
    {
        File.WriteAllLines(filePath, lines, Encoding.UTF8);
    }
}