using System.Text;
using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.Services;
using CinemaApp.ConsoleUI.Helpers;
using Spectre.Console;
using Color = Spectre.Console.Color;

namespace CinemaApp.ConsoleUI.Menus;

public class TicketMenu
{
    private readonly TicketService _ticketService;
    private readonly SessionService _sessionService;

    public TicketMenu(TicketService ticketService, SessionService sessionService)
    {
        _ticketService = ticketService;
        _sessionService = sessionService;
    }

    public void Show()
    {
        while (true)
        {
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\n[yellow]----- BİLET KASSASI -----[/]")
                    .AddChoices("Oturacaq xəritəsi", "Bilet sat", "Bileti qaytar", "Seansın biletləri", "Geri"));

            try
            {
                switch (choice)
                {
                    case "Oturacaq xəritəsi":
                        ShowSeatMapFlow();
                        break;
                    case "Bilet sat":
                        SellTicketFlow();
                        break;
                    case "Bileti qaytar":
                        RefundTicketFlow();
                        break;
                    case "Seansın biletləri":
                        ShowSessionTicketsFlow();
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

    private void ShowSeatMapFlow()
    {
        SessionMenu.PrintList(_sessionService.GetAll());
        int sessionId = ConsoleHelper.ReadInt("\nSeans Id: ");
        DrawSeatMap(sessionId);
    }

    private void SellTicketFlow()
    {
        ConsoleHelper.WriteHeader("BİLET SAT");
        SessionMenu.PrintList(_sessionService.GetAll());
        int sessionId = ConsoleHelper.ReadInt("\nSeans Id: ");

        if (!DrawSeatMap(sessionId))
            return;

        int row = ConsoleHelper.ReadInt("\nSıra (1-5): ");
        int seat = ConsoleHelper.ReadInt("Yer (1-8): ");
        string customerName = ConsoleHelper.ReadText("Müştərinin adı: ");
        int customerAge = ConsoleHelper.ReadInt("Müştərinin yaşı: ");
        bool isStudent = ConsoleHelper.ReadText("Tələbədir? (b/x): ")
            .Equals("b", StringComparison.OrdinalIgnoreCase);

        var ticket = _ticketService.Sell(sessionId, row, seat, customerName, customerAge, isStudent);

        var ticket = _ticketService.Sell(sessionId, row, seat, customerName, customerAge);

        ConsoleHelper.WriteSuccess(
            $"Bilet satıldı: #{ticket.Id} | {ticket.MovieTitle} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm}\n" +
            $"Zal {ticket.Hall} | Sıra {ticket.Row}, Yer {ticket.Seat} | {ticket.Price:F2} AZN");
    }

    private void RefundTicketFlow()
    {
        ConsoleHelper.WriteHeader("BİLETİ QAYTAR");
        int ticketId = ConsoleHelper.ReadInt("Bilet Id: ");

        var ticket = _ticketService.GetById(ticketId);
        if (ticket is null)
        {
            ConsoleHelper.WriteError($"{ticketId} nömrəli bilet tapılmadı");
            return;
        }

        Console.WriteLine(
            $"#{ticket.Id} | {ticket.MovieTitle} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm} | Sıra {ticket.Row}, Yer {ticket.Seat}");

        string confirm = ConsoleHelper.ReadText("Qaytarılsın? (b/x): ");
        if (!confirm.Equals("b", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Əməliyyat ləğv olundu.");
            return;
        }

        var refunded = _ticketService.Refund(ticketId);
        ConsoleHelper.WriteSuccess($"Bilet qaytarıldı. Sıra {refunded.Row}, yer {refunded.Seat} yenidən boşdur.");
    }

    private void ShowSessionTicketsFlow()
    {
        SessionMenu.PrintList(_sessionService.GetAll());
        int sessionId = ConsoleHelper.ReadInt("\nSeans Id: ");
        var tickets = _ticketService.GetBySessionId(sessionId);

        if (tickets.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]Bu seansa hələ bilet satılmayıb.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded).Title("[bold yellow]SEANSIN BİLETLƏRİ[/]");
        table.AddColumn("[bold]Id[/]");
        table.AddColumn(new TableColumn("[bold]Sıra[/]").Centered());
        table.AddColumn(new TableColumn("[bold]Yer[/]").Centered());
        table.AddColumn("[bold]Müştəri[/]");
        table.AddColumn(new TableColumn("[bold]Qiymət[/]").RightAligned());

        foreach (var t in tickets)
        {
            table.AddRow(
                t.Id.ToString(),
                t.Row.ToString(),
                t.Seat.ToString(),
                Markup.Escape(t.CustomerName),
                $"{t.Price:F2} AZN");
        }

        AnsiConsole.Write(table);
    }

    private bool DrawSeatMap(int sessionId)
    {
        var session = _sessionService.GetById(sessionId);
        if (session is null)
        {
            ConsoleHelper.WriteError($"{sessionId} nömrəli seans tapılmadı");
            return false;
        }

        var soldTickets = _ticketService.GetBySessionId(sessionId);
        var soldSet = soldTickets.Select(t => (t.Row, t.Seat)).ToHashSet();

        var sb = new StringBuilder();
        sb.AppendLine("[bold yellow]           ════════ EKRAN ════════[/]");
        sb.AppendLine("[grey]        1  2  3  4  5  6  7  8[/]");

        for (int row = 1; row <= 5; row++)
        {
            sb.Append($"  [bold cyan]S{row}[/]   ");
            for (int seat = 1; seat <= 8; seat++)
            {
                sb.Append(soldSet.Contains((row, seat))
                    ? "[bold red][[X]][/]"
                    : "[green][[ ]][/]");
            }
            sb.AppendLine();
        }

        int freeSeats = 40 - soldSet.Count;
        sb.Append($"\n  [green][[ ]][/] boş   [red][[X]][/] satılıb   [bold yellow]Boş yer: {freeSeats}/40[/]");

        var panel = new Panel(sb.ToString())
            .Header($"[bold white] {Markup.Escape(session.MovieTitle)} | Zal {session.Hall} | {session.StartTime:dd.MM.yyyy HH:mm} | {session.Price:F2} AZN | {session.MovieAgeLimit}+ [/]")
            .Border(BoxBorder.Double)
            .BorderColor(Color.Gold1)
            .Padding(1, 1);

        AnsiConsole.Write(panel);
        return true;
    }
}