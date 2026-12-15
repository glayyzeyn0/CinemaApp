using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class MovieService
{
    private static readonly int[] AllowedAgeLimits = [0, 6, 12, 16, 18];
    private readonly IMovieRepository _movieRepo;
    private readonly ISessionRepository _sessionRepo;

    public MovieService(StorageType storageType)
    {
        _movieRepo = RepositoryFactory.CreateMovieRepository(storageType);
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storageType);
    }

    public List<MovieDto> GetAll()
    {
        return _movieRepo.GetAll().Select(ToDto).ToList();
    }

    public MovieDto? GetById(int id)
    {
        var movie = _movieRepo.GetById(id);
        return movie is null ? null : ToDto(movie);
    }

    public List<MovieDto> SearchByTitle(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GetAll();

        return _movieRepo.GetAll()
            .Where(m => m.Title.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(ToDto)
            .ToList();
    }

    public void Add(MovieDto dto)
    {
        ValidateMovie(dto, ignoreMovieId: null);

        var movie = new Movie
        {
            Title = dto.Title.Trim(),
            Genre = dto.Genre.Trim(),
            DurationMinutes = dto.DurationMinutes,
            AgeLimit = dto.AgeLimit
        };

        _movieRepo.Add(movie);
    }

    public void Update(MovieDto dto)
    {
        var existing = _movieRepo.GetById(dto.Id);
        if (existing is null)
            throw new BusinessException($"{dto.Id} nömrəli film tapılmadı");

        ValidateMovie(dto, ignoreMovieId: dto.Id);

        existing.Title = dto.Title.Trim();
        existing.Genre = dto.Genre.Trim();
        existing.DurationMinutes = dto.DurationMinutes;
        existing.AgeLimit = dto.AgeLimit;

        _movieRepo.Update(existing);
    }

    public void Delete(int id)
    {
        var existing = _movieRepo.GetById(id);
        if (existing is null)
            throw new BusinessException($"{id} nömrəli film tapılmadı");

        // Q4: Seansı olan film silinə bilməz
        int sessionCount = _sessionRepo.GetAll().Count(s => s.MovieId == id);
        if (sessionCount > 0)
            throw new BusinessException($"Bu filmin {sessionCount} seansı var, əvvəlcə onları silin");

        _movieRepo.Delete(id);
    }


    private void ValidateMovie(MovieDto dto, int? ignoreMovieId)
    {
        if (dto.Title.Contains('|') || dto.Genre.Contains('|'))
            throw new BusinessException("Film adı və janrda '|' simvolu ola bilməz");
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new BusinessException("Filmin adı boş ola bilməz");

        var title = dto.Title.Trim();
        bool duplicateExists = _movieRepo.GetAll().Any(m =>
            m.Id != ignoreMovieId &&
            m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

        if (duplicateExists)
            throw new BusinessException($"'{title}' adlı film artıq var");

        if (dto.DurationMinutes < 30 || dto.DurationMinutes > 300)
            throw new BusinessException("Müddət 30 ilə 300 dəqiqə arasında olmalıdır");

        if (!AllowedAgeLimits.Contains(dto.AgeLimit))
            throw new BusinessException("Yaş həddi 0, 6, 12, 16 və ya 18 olmalıdır");
    }

    private static MovieDto ToDto(Movie m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Genre = m.Genre,
        DurationMinutes = m.DurationMinutes,
        AgeLimit = m.AgeLimit
    };
}