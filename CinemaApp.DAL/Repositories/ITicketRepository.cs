using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public interface ITicketRepository
{
    List<Ticket> GetAll();
    Ticket? GetById(int id);
    List<Ticket> GetBySessionId(int sessionId);
    void Add(Ticket ticket);
    void Delete(int id);
}