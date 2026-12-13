using System.Globalization;
using System.Text;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileSessionRepository : ISessionRepository
{
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private readonly string _filePath;

    public FileSessionRepository()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "sessions.txt");
    }

    public List<Session> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<Session>();

        var result = new List<Session>();
        foreach (var line in File.ReadAllLines(_filePath, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split('|');
            if (parts.Length < 5) continue;

            result.Add(new Session
            {
                Id = int.Parse(parts[0], CultureInfo.InvariantCulture),
                MovieId = int.Parse(parts[1], CultureInfo.InvariantCulture),
                Hall = int.Parse(parts[2], CultureInfo.InvariantCulture),
                StartTime = DateTime.ParseExact(parts[3], DateFormat, CultureInfo.InvariantCulture),
                Price = decimal.Parse(parts[4], CultureInfo.InvariantCulture)
            });
        }

        return result;
    }

    public Session? GetById(int id)
    {
        return GetAll().FirstOrDefault(s => s.Id == id);
    }

    public void Add(Session session)
    {
        var sessions = GetAll();
        session.Id = sessions.Count == 0 ? 1 : sessions.Max(s => s.Id) + 1;
        sessions.Add(session);
        SaveAll(sessions);
    }

    public void Update(Session session)
    {
        var sessions = GetAll();
        var existing = sessions.FirstOrDefault(s => s.Id == session.Id);
        if (existing is null) return;

        existing.MovieId = session.MovieId;
        existing.Hall = session.Hall;
        existing.StartTime = session.StartTime;
        existing.Price = session.Price;
        SaveAll(sessions);
    }

    public void Delete(int id)
    {
        var sessions = GetAll();
        sessions.RemoveAll(s => s.Id == id);
        SaveAll(sessions);
    }

    private void SaveAll(List<Session> sessions)
    {
        var lines = sessions.Select(s =>
            string.Format(
                CultureInfo.InvariantCulture,
                "{0}|{1}|{2}|{3}|{4:F2}",
                s.Id,
                s.MovieId,
                s.Hall,
                s.StartTime.ToString(DateFormat, CultureInfo.InvariantCulture),
                s.Price));
        File.WriteAllLines(_filePath, lines, Encoding.UTF8);
    }
}