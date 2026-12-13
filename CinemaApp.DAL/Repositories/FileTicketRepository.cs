using System.Globalization;
using System.Text;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileTicketRepository : ITicketRepository
{
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private readonly string _filePath;

    public FileTicketRepository()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "tickets.txt");
    }

    public List<Ticket> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<Ticket>();

        var result = new List<Ticket>();
        foreach (var line in File.ReadAllLines(_filePath, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split('|');
            if (parts.Length < 7) continue;

            result.Add(new Ticket
            {
                Id = int.Parse(parts[0], CultureInfo.InvariantCulture),
                SessionId = int.Parse(parts[1], CultureInfo.InvariantCulture),
                Row = int.Parse(parts[2], CultureInfo.InvariantCulture),
                Seat = int.Parse(parts[3], CultureInfo.InvariantCulture),
                CustomerName = parts[4],
                Price = decimal.Parse(parts[5], CultureInfo.InvariantCulture),
                SoldAt = DateTime.ParseExact(parts[6], DateFormat, CultureInfo.InvariantCulture)
            });
        }

        return result;
    }

    public Ticket? GetById(int id)
    {
        return GetAll().FirstOrDefault(t => t.Id == id);
    }

    public List<Ticket> GetBySessionId(int sessionId)
    {
        return GetAll().Where(t => t.SessionId == sessionId).ToList();
    }

    public void Add(Ticket ticket)
    {
        var tickets = GetAll();
        ticket.Id = tickets.Count == 0 ? 1 : tickets.Max(t => t.Id) + 1;
        tickets.Add(ticket);
        SaveAll(tickets);
    }

    public void Delete(int id)
    {
        var tickets = GetAll();
        tickets.RemoveAll(t => t.Id == id);
        SaveAll(tickets);
    }

    private void SaveAll(List<Ticket> tickets)
    {
        var lines = tickets.Select(t =>
            string.Format(
                CultureInfo.InvariantCulture,
                "{0}|{1}|{2}|{3}|{4}|{5:F2}|{6}",
                t.Id,
                t.SessionId,
                t.Row,
                t.Seat,
                t.CustomerName,
                t.Price,
                t.SoldAt.ToString(DateFormat, CultureInfo.InvariantCulture)));
        File.WriteAllLines(_filePath, lines, Encoding.UTF8);
    }
}