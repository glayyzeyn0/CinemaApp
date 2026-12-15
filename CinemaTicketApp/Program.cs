using System.Text;
using CinemaApp.BLL;
using CinemaApp.BLL.Services;
using CinemaApp.ConsoleUI.Menus;
using Spectre.Console;
using Color = Spectre.Console.Color;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

StorageType storageType = StorageType.File;

var movieService = new MovieService(storageType);
var sessionService = new SessionService(storageType);
var ticketService = new TicketService(storageType);
var reportService = new ReportService(storageType);

var movieMenu = new MovieMenu(movieService);
var sessionMenu = new SessionMenu(sessionService, movieService);
var ticketMenu = new TicketMenu(ticketService, sessionService);
var reportMenu = new ReportMenu(reportService);

while (true)
{
    AnsiConsole.Clear();
    AnsiConsole.Write(new FigletText("CinemaApp").Centered().Color(Color.Red));

    // Canlı statistika paneli
    var moviesCount = movieService.GetAll().Count;
    var sessionsCount = sessionService.GetAll().Count;
    var revenues = reportService.GetMovieRevenues();
    var totalTickets = revenues.Sum(r => r.TicketCount);
    var totalRevenue = revenues.Sum(r => r.TotalRevenue);

    var stats = new Table()
        .Border(TableBorder.Rounded)
        .BorderColor(Color.Grey);

    stats.AddColumn(new TableColumn("[grey]Filmlər[/]").Centered());
    stats.AddColumn(new TableColumn("[grey]Seanslar[/]").Centered());
    stats.AddColumn(new TableColumn("[grey]Satılmış bilet[/]").Centered());
    stats.AddColumn(new TableColumn("[grey]Ümumi gəlir[/]").Centered());
    stats.AddRow(
        $"[bold cyan]{moviesCount}[/]",
        $"[bold yellow]{sessionsCount}[/]",
        $"[bold green]{totalTickets}[/]",
        $"[bold gold1]{totalRevenue:F2} AZN[/]");

    AnsiConsole.Write(Align.Center(stats));
    AnsiConsole.WriteLine();

    string choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[bold yellow]Əsas Menyu[/] [grey](Oxlarla seç, Enter bas)[/]")
            .HighlightStyle(new Style(Color.Black, Color.Gold1, Decoration.Bold))
            .AddChoices("Bilet kassası", "Filmlər", "Seanslar", "Hesabatlar", "Çıxış"));

    switch (choice)
    {
        case "Bilet kassası":
            ticketMenu.Show();
            break;
        case "Filmlər":
            movieMenu.Show();
            break;
        case "Seanslar":
            sessionMenu.Show();
            break;
        case "Hesabatlar":
            reportMenu.Show();
            break;
        case "Çıxış":
            return;
    }
}