using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class ReportService
{
    private readonly IMovieRepository _movieRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly ITicketRepository _ticketRepo;

    public ReportService(StorageType storageType)
    {
        _movieRepo = RepositoryFactory.CreateMovieRepository(storageType);
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storageType);
        _ticketRepo = RepositoryFactory.CreateTicketRepository(storageType);
    }

    // F11: Film üzrə gəlir (ən çox qazanan yuxarıda)
    public List<MovieRevenueDto> GetMovieRevenues()
    {
        var movies = _movieRepo.GetAll();
        var sessions = _sessionRepo.GetAll();
        var tickets = _ticketRepo.GetAll();

        var sessionToMovie = sessions.ToDictionary(s => s.Id, s => s.MovieId);

        var ticketsByMovie = tickets
            .Where(t => sessionToMovie.ContainsKey(t.SessionId))
            .GroupBy(t => sessionToMovie[t.SessionId])
            .ToDictionary(
                g => g.Key,
                g => (Count: g.Count(), Revenue: g.Sum(t => t.Price)));

        return movies
            .Select(m =>
            {
                ticketsByMovie.TryGetValue(m.Id, out var stats);
                return new MovieRevenueDto
                {
                    MovieId = m.Id,
                    MovieTitle = m.Title,
                    TicketCount = stats.Count,
                    TotalRevenue = stats.Revenue
                };
            })
            .OrderByDescending(r => r.TotalRevenue)
            .ThenByDescending(r => r.TicketCount)
            .ToList();
    }

    // F12: Seans doluluğu
    public List<SessionOccupancyDto> GetSessionOccupancies()
    {
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id, m => m.Title);
        var sessions = _sessionRepo.GetAll().OrderBy(s => s.StartTime).ToList();
        var ticketsBySession = _ticketRepo.GetAll()
            .GroupBy(t => t.SessionId)
            .ToDictionary(g => g.Key, g => g.Count());

        return sessions.Select(s => new SessionOccupancyDto
        {
            SessionId = s.Id,
            MovieTitle = movies.TryGetValue(s.MovieId, out var title) ? title : "Naməlum film",
            StartTime = s.StartTime,
            Hall = s.Hall,
            SoldCount = ticketsBySession.TryGetValue(s.Id, out var count) ? count : 0,
            Capacity = 40
        }).ToList();
    }
}