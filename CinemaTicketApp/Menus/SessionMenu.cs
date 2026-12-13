using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.Services;
using CinemaApp.ConsoleUI.Helpers;
using Spectre.Console;

namespace CinemaApp.ConsoleUI.Menus;

public class SessionMenu
{
    private readonly SessionService _sessionService;
    private readonly MovieService _movieService;

    public SessionMenu(SessionService sessionService, MovieService movieService)
    {
        _sessionService = sessionService;
        _movieService = movieService;
    }

    public void Show()
    {
        while (true)
        {
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\n[yellow]----- SEANSLAR -----[/]")
                    .AddChoices("Siyahı", "Əlavə et", "Yenilə", "Sil", "Bugünkü seanslar", "Geri"));

            try
            {
                switch (choice)
                {
                    case "Siyahı":
                        PrintList(_sessionService.GetAll(), "SEANSLAR (vaxta görə)");
                        break;
                    case "Əlavə et":
                        AddSession();
                        break;
                    case "Yenilə":
                        UpdateSession();
                        break;
                    case "Sil":
                        DeleteSession();
                        break;
                    case "Bugünkü seanslar":
                        PrintList(_sessionService.GetToday(), "BUGÜNKÜ SEANSLAR");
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

    public static void PrintList(List<SessionDto> sessions, string title = "SEANSLAR")
    {
        if (sessions.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]Seans tapılmadı.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded).Title($"[bold yellow]{title}[/]");
        table.AddColumn("[bold]Id[/]");
        table.AddColumn("[bold]Film[/]");
        table.AddColumn(new TableColumn("[bold]Zal[/]").Centered());
        table.AddColumn("[bold]Vaxt[/]");
        table.AddColumn(new TableColumn("[bold]Qiymət[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]Yer[/]").RightAligned());

        foreach (var s in sessions)
        {
            string seatColor = s.SoldCount >= 20 ? "green" : s.SoldCount > 0 ? "yellow" : "red";
            table.AddRow(
                s.Id.ToString(),
                Markup.Escape(s.MovieTitle),
                s.Hall.ToString(),
                $"{s.StartTime:dd.MM HH:mm}–{s.EndTime:HH:mm}",
                $"{s.Price:F2} AZN",
                $"[{seatColor}]{s.SoldCount}/40[/]");
        }

        AnsiConsole.Write(table);
    }

    private void AddSession()
    {
        ConsoleHelper.WriteHeader("YENİ SEANS");
        MovieMenu.PrintList(_movieService.GetAll());

        var dto = new SessionDto
        {
            MovieId = ConsoleHelper.ReadInt("\nFilm Id: "),
            Hall = ConsoleHelper.ReadInt("Zal (1-3): "),
            StartTime = ConsoleHelper.ReadDateTime("Başlama (gg.aa.iiii ss:dd): "),
            Price = ConsoleHelper.ReadDecimal("Qiymət: ")
        };

        _sessionService.Add(dto);
        ConsoleHelper.WriteSuccess("Seans əlavə olundu.");
    }

    private void UpdateSession()
    {
        PrintList(_sessionService.GetAll());
        int id = ConsoleHelper.ReadInt("\nYenilənəcək seans Id: ");
        var existing = _sessionService.GetById(id);
        if (existing is null)
        {
            ConsoleHelper.WriteError($"{id} nömrəli seans tapılmadı");
            return;
        }

        MovieMenu.PrintList(_movieService.GetAll());

        var dto = new SessionDto
        {
            Id = id,
            MovieId = ConsoleHelper.ReadInt($"\nYeni film Id ({existing.MovieId}): "),
            Hall = ConsoleHelper.ReadInt($"Yeni zal 1-3 ({existing.Hall}): "),
            StartTime = ConsoleHelper.ReadDateTime($"Yeni başlama ({existing.StartTime:dd.MM.yyyy HH:mm}): "),
            Price = ConsoleHelper.ReadDecimal($"Yeni qiymət ({existing.Price:F2}): ")
        };

        _sessionService.Update(dto);
        ConsoleHelper.WriteSuccess("Seans yeniləndi.");
    }

    private void DeleteSession()
    {
        PrintList(_sessionService.GetAll());
        int id = ConsoleHelper.ReadInt("\nSilinəcək seans Id: ");
        _sessionService.Delete(id);
        ConsoleHelper.WriteSuccess("Seans silindi.");
    }
}