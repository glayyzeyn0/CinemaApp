using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class TicketService
{
    private readonly ITicketRepository _ticketRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;

    public TicketService(StorageType storageType)
    {
        _ticketRepo = RepositoryFactory.CreateTicketRepository(storageType);
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storageType);
        _movieRepo = RepositoryFactory.CreateMovieRepository(storageType);
    }

    public TicketDto? GetById(int id)
    {
        var ticket = _ticketRepo.GetById(id);
        return ticket is null ? null : ToDto(ticket);
    }

    public List<TicketDto> GetBySessionId(int sessionId)
    {
        var session = _sessionRepo.GetById(sessionId);
        if (session is null)
            throw new BusinessException($"{sessionId} nömrəli seans tapılmadı");

        return _ticketRepo.GetBySessionId(sessionId)
            .OrderBy(t => t.Row)
            .ThenBy(t => t.Seat)
            .Select(ToDto)
            .ToList();
    }

    public TicketDto Sell(int sessionId, int row, int seat, string customerName, int customerAge)
    {
        var session = _sessionRepo.GetById(sessionId);
        if (session is null)
            throw new BusinessException($"{sessionId} nömrəli seans tapılmadı");

        var movie = _movieRepo.GetById(session.MovieId);
        if (movie is null)
            throw new BusinessException($"{session.MovieId} nömrəli film tapılmadı");

        // Q11: Bilet yalnız başlamamış seansa satılır
        if (session.StartTime <= DateTime.Now)
            throw new BusinessException("Seans artıq başlayıb");

        // Q12: Sıra 1-5, yer 1-8
        if (row < 1 || row > 5 || seat < 1 || seat > 8)
            throw new BusinessException("Sıra 1–5, yer 1–8 arasında olmalıdır");

        // Q13: Satılmış yer ikinci dəfə satılmır
        bool seatTaken = _ticketRepo.GetBySessionId(sessionId)
            .Any(t => t.Row == row && t.Seat == seat);
        if (seatTaken)
            throw new BusinessException($"Sıra {row}, yer {seat} artıq satılıb");

        // Q14: Müştərinin yaşı filmin yaş həddindən az ola bilməz
        if (customerAge < movie.AgeLimit)
            throw new BusinessException($"Bu film {movie.AgeLimit}+ yaş üçündür");

        // Q15: Müştərinin adı boş olmamalıdır
        if (string.IsNullOrWhiteSpace(customerName))
            throw new BusinessException("Müştərinin adı boş ola bilməz");

        var ticket = new Ticket
        {
            SessionId = sessionId,
            Row = row,
            Seat = seat,
            CustomerName = customerName.Trim(),
            Price = session.Price,
            SoldAt = DateTime.Now
        };

        _ticketRepo.Add(ticket);
        return ToDto(ticket);
    }

    public TicketDto Refund(int ticketId)
    {
        var ticket = _ticketRepo.GetById(ticketId);
        if (ticket is null)
            throw new BusinessException($"{ticketId} nömrəli bilet tapılmadı");

        var session = _sessionRepo.GetById(ticket.SessionId);
        if (session is null)
            throw new BusinessException($"{ticket.SessionId} nömrəli seans tapılmadı");

        // Q16: Bilet yalnız seansa ən azı 60 dəqiqə qalanda qaytarıla bilər
        if ((session.StartTime - DateTime.Now).TotalMinutes < 60)
            throw new BusinessException("Seansa 60 dəqiqədən az qalıb, bilet qaytarıla bilməz");

        var dto = ToDto(ticket);
        _ticketRepo.Delete(ticketId);
        return dto;
    }

    private TicketDto ToDto(Ticket t)
    {
        var session = _sessionRepo.GetById(t.SessionId);
        var movie = session is null ? null : _movieRepo.GetById(session.MovieId);

        return new TicketDto
        {
            Id = t.Id,
            SessionId = t.SessionId,
            MovieTitle = movie?.Title ?? "Naməlum film",
            Hall = session?.Hall ?? 0,
            SessionStartTime = session?.StartTime ?? DateTime.MinValue,
            Row = t.Row,
            Seat = t.Seat,
            CustomerName = t.CustomerName,
            Price = t.Price,
            SoldAt = t.SoldAt
        };
    }
}