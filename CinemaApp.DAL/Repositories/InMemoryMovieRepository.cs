using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemoryMovieRepository : IMovieRepository
{
    private static readonly List<Movie> _movies = new();

    public List<Movie> GetAll()
    {
        return _movies.ToList();
    }

    public Movie? GetById(int id)
    {
        return _movies.FirstOrDefault(m => m.Id == id);
    }

    public void Add(Movie movie)
    {
        movie.Id = _movies.Count == 0 ? 1 : _movies.Max(m => m.Id) + 1;
        _movies.Add(movie);
    }

    public void Update(Movie movie)
    {
        var existing = GetById(movie.Id);
        if (existing is null) return;

        existing.Title = movie.Title;
        existing.Genre = movie.Genre;
        existing.DurationMinutes = movie.DurationMinutes;
        existing.AgeLimit = movie.AgeLimit;
    }

    public void Delete(int id)
    {
        var existing = GetById(id);
        if (existing is not null)
        {
            _movies.Remove(existing);
        }
    }
}