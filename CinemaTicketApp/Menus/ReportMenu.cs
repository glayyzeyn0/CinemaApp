using CinemaApp.BLL.Services;
using Spectre.Console;
using Color = Spectre.Console.Color;
using System.Drawing;

namespace CinemaApp.ConsoleUI.Menus;

public class ReportMenu
{
    private readonly ReportService _reportService;

    public ReportMenu(ReportService reportService)
    {
        _reportService = reportService;
    }

    public void Show()
    {
        while (true)
        {
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\n[yellow]----- HESABATLAR -----[/]")
                    .AddChoices("Film üzrə gəlir", "Seans doluluğu", "Geri"));

            switch (choice)
            {
                case "Film üzrə gəlir":
                    ShowMovieRevenue();
                    break;
                case "Seans doluluğu":
                    ShowSessionOccupancy();
                    break;
                case "Geri":
                    return;
            }
        }
    }

    private void ShowMovieRevenue()
    {
        var rows = _reportService.GetMovieRevenues();
        if (rows.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]Məlumat yoxdur.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("[bold]Film[/]");
        table.AddColumn(new TableColumn("[bold]Bilet[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]Gəlir[/]").RightAligned());

        foreach (var r in rows)
        {
            table.AddRow(
                Markup.Escape(r.MovieTitle),
                r.TicketCount.ToString(),
                $"{r.TotalRevenue:F2} AZN");
        }

        table.AddEmptyRow();
        table.AddRow(
            "[bold yellow]CƏMİ[/]",
            $"[bold yellow]{rows.Sum(r => r.TicketCount)}[/]",
            $"[bold yellow]{rows.Sum(r => r.TotalRevenue):F2} AZN[/]");

        AnsiConsole.Write(table);

        // Qrafik (BarChart)
        Color[] colors = [Color.Red, Color.Yellow, Color.Aqua, Color.Green, Color.MediumPurple1];
        var chart = new BarChart()
            .Width(55)
            .Label("[bold yellow]Film üzrə gəlir (AZN)[/]");

        int i = 0;
        foreach (var r in rows.Where(r => r.TotalRevenue > 0))
        {
            chart.AddItem(Markup.Escape(r.MovieTitle), (double)r.TotalRevenue, colors[i % colors.Length]);
            i++;
        }

        if (i > 0)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Write(chart);
        }
    }

    private void ShowSessionOccupancy()
    {
        var rows = _reportService.GetSessionOccupancies();
        if (rows.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]Seans yoxdur.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("[bold]Film[/]");
        table.AddColumn("[bold]Vaxt[/]");
        table.AddColumn(new TableColumn("[bold]Zal[/]").Centered());
        table.AddColumn(new TableColumn("[bold]Yer[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]Doluluq[/]").RightAligned());

        foreach (var r in rows)
        {
            string color = r.OccupancyPercent >= 50 ? "green" : r.OccupancyPercent > 0 ? "yellow" : "red";
            table.AddRow(
                Markup.Escape(r.MovieTitle),
                r.StartTime.ToString("dd.MM HH:mm"),
                r.Hall.ToString(),
                $"{r.SoldCount}/{r.Capacity}",
                $"[{color}]{r.OccupancyPercent:F0}%[/]");
        }

        AnsiConsole.Write(table);
    }
}