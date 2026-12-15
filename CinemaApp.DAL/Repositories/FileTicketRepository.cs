using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileTicketRepository : ITicketRepository
{
    private readonly string _filePath = FileStorageHelper.GetFilePath("tickets.txt");

    public List<Ticket> GetAll() =>
        FileStorageHelper.ReadRows(_filePath, 7)
            .Select(p => new Ticket
            {
                Id = int.Parse(p[0], CultureInfo.InvariantCulture),
                SessionId = int.Parse(p[1], CultureInfo.InvariantCulture),
                Row = int.Parse(p[2], CultureInfo.InvariantCulture),
                Seat = int.Parse(p[3], CultureInfo.InvariantCulture),
                CustomerName = p[4],
                Price = decimal.Parse(p[5], CultureInfo.InvariantCulture),
                SoldAt = DateTime.ParseExact(p[6], FileStorageHelper.DateFormat, CultureInfo.InvariantCulture)
            })
            .ToList();

    public Ticket? GetById(int id) => GetAll().FirstOrDefault(t => t.Id == id);

    public List<Ticket> GetBySessionId(int sessionId) =>
        GetAll().Where(t => t.SessionId == sessionId).ToList();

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

    private void SaveAll(List<Ticket> tickets) =>
        FileStorageHelper.WriteLines(_filePath, tickets.Select(t =>
            string.Format(
                CultureInfo.InvariantCulture,
                "{0}|{1}|{2}|{3}|{4}|{5:F2}|{6}",
                t.Id,
                t.SessionId,
                t.Row,
                t.Seat,
                t.CustomerName,
                t.Price,
                t.SoldAt.ToString(FileStorageHelper.DateFormat, CultureInfo.InvariantCulture))));
}