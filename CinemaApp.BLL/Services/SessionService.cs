using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.DTOs;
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

    public List<SessionDto> GetAll()
    {
        return _sessionRepo.GetAll()
            .OrderBy(s => s.StartTime)
            .Select(ToDto)
            .ToList();
    }

    public List<SessionDto> GetToday()
    {
        var today = DateTime.Today;
        return _sessionRepo.GetAll()
            .Where(s => s.StartTime.Date == today)
            .OrderBy(s => s.StartTime)
            .Select(ToDto)
            .ToList();
    }

    public SessionDto? GetById(int id)
    {
        var session = _sessionRepo.GetById(id);
        return session is null ? null : ToDto(session);
    }

    public void Add(SessionDto dto)
    {
        ValidateSession(dto, ignoreSessionId: null);

        var session = new Session
        {
            MovieId = dto.MovieId,
            Hall = dto.Hall,
            StartTime = dto.StartTime,
            Price = dto.Price
        };

        _sessionRepo.Add(session);
    }

    public void Update(SessionDto dto)
    {
        var existing = _sessionRepo.GetById(dto.Id);
        if (existing is null)
            throw new BusinessException($"{dto.Id} nömrəli seans tapılmadı");

        // Q10: Bileti satılmış seansın filmi və ya zalı dəyişdirilə bilməz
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

        // Q10: Bileti satılmış seans silinə bilməz
        int soldCount = _ticketRepo.GetBySessionId(id).Count;
        if (soldCount > 0)
            throw new BusinessException($"Bu seansa {soldCount} bilet satılıb");

        _sessionRepo.Delete(id);
    }

    private void ValidateSession(SessionDto dto, int? ignoreSessionId)
    {
        var movie = _movieRepo.GetById(dto.MovieId);
        if (movie is null)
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
            if (other.Id == ignoreSessionId) continue;
            if (other.Hall != dto.Hall) continue;

            var otherMovie = _movieRepo.GetById(other.MovieId);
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

    private SessionDto ToDto(Session s)
    {
        var movie = _movieRepo.GetById(s.MovieId);
        int duration = movie?.DurationMinutes ?? 0;

        return new SessionDto
        {
            Id = s.Id,
            MovieId = s.MovieId,
            MovieTitle = movie?.Title ?? "Naməlum film",
            MovieAgeLimit = movie?.AgeLimit ?? 0,
            Hall = s.Hall,
            StartTime = s.StartTime,
            EndTime = s.StartTime.AddMinutes(duration + CleaningMinutes),
            Price = s.Price,
            SoldCount = _ticketRepo.GetBySessionId(s.Id).Count
        };
    }
}