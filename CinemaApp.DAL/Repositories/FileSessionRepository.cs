using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileSessionRepository : ISessionRepository
{
    private readonly string _filePath = FileStorageHelper.GetFilePath("sessions.txt");

    public List<Session> GetAll() =>
        FileStorageHelper.ReadRows(_filePath, 5)
            .Select(p => new Session
            {
                Id = int.Parse(p[0], CultureInfo.InvariantCulture),
                MovieId = int.Parse(p[1], CultureInfo.InvariantCulture),
                Hall = int.Parse(p[2], CultureInfo.InvariantCulture),
                StartTime = DateTime.ParseExact(p[3], FileStorageHelper.DateFormat, CultureInfo.InvariantCulture),
                Price = decimal.Parse(p[4], CultureInfo.InvariantCulture)
            })
            .ToList();

    public Session? GetById(int id) => GetAll().FirstOrDefault(s => s.Id == id);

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

    private void SaveAll(List<Session> sessions) =>
        FileStorageHelper.WriteLines(_filePath, sessions.Select(s =>
            string.Format(
                CultureInfo.InvariantCulture,
                "{0}|{1}|{2}|{3}|{4:F2}",
                s.Id,
                s.MovieId,
                s.Hall,
                s.StartTime.ToString(FileStorageHelper.DateFormat, CultureInfo.InvariantCulture),
                s.Price)));
}