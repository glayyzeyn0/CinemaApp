using System.Globalization;
using Spectre.Console;
using Color = Spectre.Console.Color;

namespace CinemaApp.ConsoleUI.Helpers;

public static class ConsoleHelper
{
    public static string ReadText(string prompt)
    {
        AnsiConsole.Markup($"[cyan]{Markup.Escape(prompt)}[/]");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            AnsiConsole.Markup($"[cyan]{Markup.Escape(prompt)}[/]");
            if (int.TryParse(Console.ReadLine(), out int value))
                return value;

            WriteError("Tam rəqəm daxil edin");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            AnsiConsole.Markup($"[cyan]{Markup.Escape(prompt)}[/]");
            string input = (Console.ReadLine() ?? string.Empty).Replace(',', '.');
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
                return value;

            WriteError("Düzgün qiymət daxil edin (məs: 9.50)");
        }
    }

    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            AnsiConsole.Markup($"[cyan]{Markup.Escape(prompt)}[/]");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                return dt;

            WriteError("Tarixi gg.aa.iiii ss:dd formatında daxil edin (məs: 20.12.2026 18:30)");
        }
    }

    public static void WriteError(string message)
    {
        var panel = new Panel($"[bold red]✗ {Markup.Escape(message)}[/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Red);
        AnsiConsole.Write(panel);
    }

    public static void WriteSuccess(string message)
    {
        var panel = new Panel($"[bold green]✓ {Markup.Escape(message)}[/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Green);
        AnsiConsole.Write(panel);
    }

    public static void WriteHeader(string title)
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule($"[bold yellow]{Markup.Escape(title)}[/]").RuleStyle("yellow dim"));
    }
}