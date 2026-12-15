using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class SessionService
{
    private const int CleaningMinutes = 15;
    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;
    private readonly ITicketRepository _ticketRepo;

    public SessionService(StorageType storageType)
    {
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storageType);
        _movieRepo = RepositoryFactory.CreateMovieRepository(storageType);
        _ticketRepo = RepositoryFactory.CreateTicketRepository(storageType);
    }

    public List<SessionDto> GetAll() =>
        MapSessions(_sessionRepo.GetAll().OrderBy(s => s.StartTime));

    public List<SessionDto> GetToday()
    {
        var today = DateTime.Today;
        return MapSessions(_sessionRepo.GetAll()
            .Where(s => s.StartTime.Date == today)
            .OrderBy(s => s.StartTime));
    }

    public SessionDto? GetById(int id)
    {
        var session = _sessionRepo.GetById(id);
        if (session is null) return null;

        var movie = _movieRepo.GetById(session.MovieId);
        int soldCount = _ticketRepo.GetBySessionId(session.Id).Count;
        return ToDto(session, movie, soldCount);
    }

    public void Add(SessionDto dto)
    {
        ValidateSession(dto, ignoreSessionId: null);

        _sessionRepo.Add(new Session
        {
            MovieId = dto.MovieId,
            Hall = dto.Hall,
            StartTime = dto.StartTime,
            Price = dto.Price
        });
    }

    public void Update(SessionDto dto)
    {
        var existing = _sessionRepo.GetById(dto.Id);
        if (existing is null)
            throw new BusinessException($"{dto.Id} nömrəli seans tapılmadı");

        int soldCount = _ticketRepo.GetBySessionId(dto.Id).Count;
        if (soldCount > 0 && (dto.MovieId != existing.MovieId || dto.Hall != existing.Hall))
            throw new BusinessException($"Bu seansa {soldCount} bilet satılıb");

        ValidateSession(dto, ignoreSessionId: dto.Id);

        existing.MovieId = dto.MovieId;
        existing.Hall = dto.Hall;
        existing.StartTime = dto.StartTime;
        existing.Price = dto.Price;

        _sessionRepo.Update(existing);
    }

    public void Delete(int id)
    {
        var existing = _sessionRepo.GetById(id);
        if (existing is null)
            throw new BusinessException($"{id} nömrəli seans tapılmadı");

        int soldCount = _ticketRepo.GetBySessionId(id).Count;
        if (soldCount > 0)
            throw new BusinessException($"Bu seansa {soldCount} bilet satılıb");

        _sessionRepo.Delete(id);
    }

    private void ValidateSession(SessionDto dto, int? ignoreSessionId)
    {
        // Filmləri bir dəfə oxuyub Dictionary-də saxlayırıq (N+1 həlli)
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id);

        if (!movies.TryGetValue(dto.MovieId, out var movie))
            throw new BusinessException($"{dto.MovieId} nömrəli film tapılmadı");

        if (dto.Hall < 1 || dto.Hall > 3)
            throw new BusinessException("Belə zal yoxdur");

        if (dto.Price <= 0)
            throw new BusinessException("Qiymət 0-dan böyük olmalıdır");

        if (dto.StartTime < DateTime.Now)
            throw new BusinessException("Seans keçmiş vaxtda ola bilməz");

        DateTime newStart = dto.StartTime;
        DateTime newEnd = newStart.AddMinutes(movie.DurationMinutes + CleaningMinutes);

        foreach (var other in _sessionRepo.GetAll())
        {
            if (other.Id == ignoreSessionId || other.Hall != dto.Hall) continue;

            movies.TryGetValue(other.MovieId, out var otherMovie);
            int otherDuration = otherMovie?.DurationMinutes ?? 0;
            DateTime otherStart = other.StartTime;
            DateTime otherEnd = otherStart.AddMinutes(otherDuration + CleaningMinutes);

            if (newStart < otherEnd && otherStart < newEnd)
            {
                string title = otherMovie?.Title ?? "Naməlum film";
                throw new BusinessException(
                    $"Zal {dto.Hall} bu vaxtda məşğuldur: {otherStart:HH:mm}–{otherEnd:HH:mm} '{title}'");
            }
        }
    }

    private List<SessionDto> MapSessions(IEnumerable<Session> sessions)
    {
        var sessionList = sessions.ToList();
        if (sessionList.Count == 0) return new List<SessionDto>();

        // Bütün filmlər və bilet sayları diskdən yalnız 1 dəfə oxunur
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id);
        var ticketCounts = _ticketRepo.GetAll()
            .GroupBy(t => t.SessionId)
            .ToDictionary(g => g.Key, g => g.Count());

        return sessionList.Select(s =>
        {
            movies.TryGetValue(s.MovieId, out var movie);
            ticketCounts.TryGetValue(s.Id, out int soldCount);
            return ToDto(s, movie, soldCount);
        }).ToList();
    }

    private static SessionDto ToDto(Session s, Movie? movie, int soldCount) => new()
    {
        Id = s.Id,
        MovieId = s.MovieId,
        MovieTitle = movie?.Title ?? "Naməlum film",
        MovieAgeLimit = movie?.AgeLimit ?? 0,
        Hall = s.Hall,
        StartTime = s.StartTime,
        EndTime = s.StartTime.AddMinutes((movie?.DurationMinutes ?? 0) + CleaningMinutes),
        Price = s.Price,
        SoldCount = soldCount
    };
}