namespace CinemaApp.BLL.DTOs;

public class MovieRevenueDto
{
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public int TicketCount { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class SessionOccupancyDto
{
    public int SessionId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public int Hall { get; set; }
    public int SoldCount { get; set; }
    public int Capacity { get; set; } = 40;
    public double OccupancyPercent => Capacity == 0 ? 0 : (double)SoldCount / Capacity * 100;
}