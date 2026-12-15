using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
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

    public static bool IsStudentDiscountEligible(DateTime sessionStartTime)
    {
        bool isWeekday = sessionStartTime.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
        return isWeekday && sessionStartTime.Hour < 17;
    }

    public TicketDto? GetById(int id)
    {
        var ticket = _ticketRepo.GetById(id);
        if (ticket is null) return null;

        var session = _sessionRepo.GetById(ticket.SessionId);
        var movie = session is null ? null : _movieRepo.GetById(session.MovieId);
        return ToDto(ticket, session, movie);
    }

    public List<TicketDto> GetBySessionId(int sessionId)
    {
        var session = _sessionRepo.GetById(sessionId);
        if (session is null)
            throw new BusinessException($"{sessionId} nömrəli seans tapılmadı");

        var movie = _movieRepo.GetById(session.MovieId);

        return _ticketRepo.GetBySessionId(sessionId)
            .OrderBy(t => t.Row)
            .ThenBy(t => t.Seat)
            .Select(t => ToDto(t, session, movie))
            .ToList();
    }

    public TicketDto Sell(int sessionId, int row, int seat, string customerName, int customerAge, bool isStudent = false)
    {
        var session = _sessionRepo.GetById(sessionId);
        if (session is null)
            throw new BusinessException($"{sessionId} nömrəli seans tapılmadı");

        var movie = _movieRepo.GetById(session.MovieId);
        if (movie is null)
            throw new BusinessException($"{session.MovieId} nömrəli film tapılmadı");

        if (session.StartTime <= DateTime.Now)
            throw new BusinessException("Seans artıq başlayıb");

        if (row < 1 || row > 5 || seat < 1 || seat > 8)
            throw new BusinessException("Sıra 1–5, yer 1–8 arasında olmalıdır");

        bool seatTaken = _ticketRepo.GetBySessionId(sessionId)
            .Any(t => t.Row == row && t.Seat == seat);
        if (seatTaken)
            throw new BusinessException($"Sıra {row}, yer {seat} artıq satılıb");

        if (customerAge < movie.AgeLimit)
            throw new BusinessException($"Bu film {movie.AgeLimit}+ yaş üçündür");

        if (string.IsNullOrWhiteSpace(customerName))
            throw new BusinessException("Müştərinin adı boş ola bilməz");

        if (customerName.Contains('|'))
            throw new BusinessException("Müştərinin adında '|' simvolu ola bilməz");

        // Bonus: Həftə içi saat 17:00-dan əvvəlki seanslara 20% tələbə endirimi
        decimal finalPrice = session.Price;
        if (isStudent && IsStudentDiscountEligible(session.StartTime))
            finalPrice = Math.Round(session.Price * 0.80m, 2);

        var ticket = new Ticket
        {
            SessionId = sessionId,
            Row = row,
            Seat = seat,
            CustomerName = customerName.Trim(),
            Price = finalPrice,
            SoldAt = DateTime.Now
        };

        _ticketRepo.Add(ticket);
        return ToDto(ticket, session, movie);
    }

    public TicketDto Refund(int ticketId)
    {
        var ticket = _ticketRepo.GetById(ticketId);
        if (ticket is null)
            throw new BusinessException($"{ticketId} nömrəli bilet tapılmadı");

        var session = _sessionRepo.GetById(ticket.SessionId);
        if (session is null)
            throw new BusinessException($"{ticket.SessionId} nömrəli seans tapılmadı");

        if ((session.StartTime - DateTime.Now).TotalMinutes < 60)
            throw new BusinessException("Seansa 60 dəqiqədən az qalıb, bilet qaytarıla bilməz");

        var movie = _movieRepo.GetById(session.MovieId);
        var dto = ToDto(ticket, session, movie);
        _ticketRepo.Delete(ticketId);
        return dto;
    }

    private static TicketDto ToDto(Ticket t, Session? session, Movie? movie) => new()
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