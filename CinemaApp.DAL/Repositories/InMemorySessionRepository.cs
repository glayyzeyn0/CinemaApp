using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemorySessionRepository : ISessionRepository
{
    private static readonly List<Session> _sessions = new();

    public List<Session> GetAll()
    {
        return _sessions.ToList();
    }

    public Session? GetById(int id)
    {
        return _sessions.FirstOrDefault(s => s.Id == id);
    }

    public void Add(Session session)
    {
        session.Id = _sessions.Count == 0 ? 1 : _sessions.Max(s => s.Id) + 1;
        _sessions.Add(session);
    }

    public void Update(Session session)
    {
        var existing = GetById(session.Id);
        if (existing is null) return;

        existing.MovieId = session.MovieId;
        existing.Hall = session.Hall;
        existing.StartTime = session.StartTime;
        existing.Price = session.Price;
    }

    public void Delete(int id)
    {
        var existing = GetById(id);
        if (existing is not null)
        {
            _sessions.Remove(existing);
        }
    }
}