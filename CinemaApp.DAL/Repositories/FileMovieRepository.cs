using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileMovieRepository : IMovieRepository
{
    private readonly string _filePath = FileStorageHelper.GetFilePath("movies.txt");

    public List<Movie> GetAll() =>
        FileStorageHelper.ReadRows(_filePath, 5)
            .Select(p => new Movie
            {
                Id = int.Parse(p[0], CultureInfo.InvariantCulture),
                Title = p[1],
                Genre = p[2],
                DurationMinutes = int.Parse(p[3], CultureInfo.InvariantCulture),
                AgeLimit = int.Parse(p[4], CultureInfo.InvariantCulture)
            })
            .ToList();

    public Movie? GetById(int id) => GetAll().FirstOrDefault(m => m.Id == id);

    public void Add(Movie movie)
    {
        var movies = GetAll();
        movie.Id = movies.Count == 0 ? 1 : movies.Max(m => m.Id) + 1;
        movies.Add(movie);
        SaveAll(movies);
    }

    public void Update(Movie movie)
    {
        var movies = GetAll();
        var existing = movies.FirstOrDefault(m => m.Id == movie.Id);
        if (existing is null) return;

        existing.Title = movie.Title;
        existing.Genre = movie.Genre;
        existing.DurationMinutes = movie.DurationMinutes;
        existing.AgeLimit = movie.AgeLimit;
        SaveAll(movies);
    }

    public void Delete(int id)
    {
        var movies = GetAll();
        movies.RemoveAll(m => m.Id == id);
        SaveAll(movies);
    }

    private void SaveAll(List<Movie> movies) =>
        FileStorageHelper.WriteLines(_filePath,
            movies.Select(m => $"{m.Id}|{m.Title}|{m.Genre}|{m.DurationMinutes}|{m.AgeLimit}"));
}