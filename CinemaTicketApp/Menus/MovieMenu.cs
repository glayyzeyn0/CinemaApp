using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.Services;
using CinemaApp.ConsoleUI.Helpers;
using Spectre.Console;

namespace CinemaApp.ConsoleUI.Menus;

public class MovieMenu
{
    private readonly MovieService _movieService;

    public MovieMenu(MovieService movieService)
    {
        _movieService = movieService;
    }

    public void Show()
    {
        while (true)
        {
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\n[yellow]----- FİLMLƏR -----[/]")
                    .AddChoices("Siyahı", "Əlavə et", "Yenilə", "Sil", "Axtar", "Geri"));

            try
            {
                switch (choice)
                {
                    case "Siyahı":
                        PrintList(_movieService.GetAll());
                        break;
                    case "Əlavə et":
                        AddMovie();
                        break;
                    case "Yenilə":
                        UpdateMovie();
                        break;
                    case "Sil":
                        DeleteMovie();
                        break;
                    case "Axtar":
                        SearchMovie();
                        break;
                    case "Geri":
                        return;
                }
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.WriteError(ex.Message);
            }
        }
    }

    public static void PrintList(List<MovieDto> movies)
    {
        if (movies.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]Film tapılmadı.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("[bold]Id[/]");
        table.AddColumn("[bold]Ad[/]");
        table.AddColumn("[bold]Janr[/]");
        table.AddColumn(new TableColumn("[bold]Müddət[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]Yaş[/]").Centered());

        foreach (var m in movies)
        {
            table.AddRow(
                m.Id.ToString(),
                Markup.Escape(m.Title),
                Markup.Escape(m.Genre),
                $"{m.DurationMinutes} dəq",
                $"[yellow]{m.AgeLimit}+[/]");
        }

        AnsiConsole.Write(table);
    }

    private void AddMovie()
    {
        ConsoleHelper.WriteHeader("YENİ FİLM");
        var dto = new MovieDto
        {
            Title = ConsoleHelper.ReadText("Ad: "),
            Genre = ConsoleHelper.ReadText("Janr: "),
            DurationMinutes = ConsoleHelper.ReadInt("Müddət (dəqiqə): "),
            AgeLimit = ConsoleHelper.ReadInt("Yaş həddi (0, 6, 12, 16, 18): ")
        };

        _movieService.Add(dto);
        ConsoleHelper.WriteSuccess("Film əlavə olundu.");
    }

    private void UpdateMovie()
    {
        PrintList(_movieService.GetAll());
        int id = ConsoleHelper.ReadInt("\nYenilənəcək film Id: ");
        var existing = _movieService.GetById(id);
        if (existing is null)
        {
            ConsoleHelper.WriteError($"{id} nömrəli film tapılmadı");
            return;
        }

        var dto = new MovieDto
        {
            Id = id,
            Title = ConsoleHelper.ReadText($"Yeni ad ({existing.Title}): "),
            Genre = ConsoleHelper.ReadText($"Yeni janr ({existing.Genre}): "),
            DurationMinutes = ConsoleHelper.ReadInt($"Yeni müddət ({existing.DurationMinutes}): "),
            AgeLimit = ConsoleHelper.ReadInt($"Yeni yaş həddi ({existing.AgeLimit}): ")
        };

        _movieService.Update(dto);
        ConsoleHelper.WriteSuccess("Film yeniləndi.");
    }

    private void DeleteMovie()
    {
        PrintList(_movieService.GetAll());
        int id = ConsoleHelper.ReadInt("\nSilinəcək film Id: ");
        _movieService.Delete(id);
        ConsoleHelper.WriteSuccess("Film silindi.");
    }

    private void SearchMovie()
    {
        string query = ConsoleHelper.ReadText("Axtarış sözü: ");
        PrintList(_movieService.SearchByTitle(query));
    }
}