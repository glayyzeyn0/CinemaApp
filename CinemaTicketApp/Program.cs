using CinemaApp.BLL;
using CinemaApp.BLL.Services;
using CinemaApp.ConsoleUI.Menus;
using Spectre.Console;
using Color = Spectre.Console.Color;
using System.Drawing;
using System.Text;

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
    AnsiConsole.Write(new FigletText("CinemaApp").Color(Color.MediumPurple1));

    string choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[yellow]Nə etmək istəyirsiniz?[/] [grey](Oxlarla seç, Enter bas)[/]")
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