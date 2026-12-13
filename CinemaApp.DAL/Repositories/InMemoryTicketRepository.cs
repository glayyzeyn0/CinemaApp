using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemoryTicketRepository : ITicketRepository
{
    private static readonly List<Ticket> _tickets = new();

    public List<Ticket> GetAll()
    {
        return _tickets.ToList();
    }

    public Ticket? GetById(int id)
    {
        return _tickets.FirstOrDefault(t => t.Id == id);
    }

    public List<Ticket> GetBySessionId(int sessionId)
    {
        return _tickets.Where(t => t.SessionId == sessionId).ToList();
    }

    public void Add(Ticket ticket)
    {
        ticket.Id = _tickets.Count == 0 ? 1 : _tickets.Max(t => t.Id) + 1;
        _tickets.Add(ticket);
    }

    public void Delete(int id)
    {
        var existing = GetById(id);
        if (existing is not null)
        {
            _tickets.Remove(existing);
        }
    }
}