using System.Text;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileMovieRepository : IMovieRepository
{
    private readonly string _filePath;

    public FileMovieRepository()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "movies.txt");
    }

    public List<Movie> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<Movie>();

        var result = new List<Movie>();
        foreach (var line in File.ReadAllLines(_filePath, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split('|');
            if (parts.Length < 5) continue;

            result.Add(new Movie
            {
                Id = int.Parse(parts[0]),
                Title = parts[1],
                Genre = parts[2],
                DurationMinutes = int.Parse(parts[3]),
                AgeLimit = int.Parse(parts[4])
            });
        }

        return result;
    }

    public Movie? GetById(int id)
    {
        return GetAll().FirstOrDefault(m => m.Id == id);
    }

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

    private void SaveAll(List<Movie> movies)
    {
        var lines = movies.Select(m =>
            $"{m.Id}|{m.Title}|{m.Genre}|{m.DurationMinutes}|{m.AgeLimit}");
        File.WriteAllLines(_filePath, lines, Encoding.UTF8);
    }
}