using CinemaApp.BLL.Services;

namespace CinemaApp.DesktopUI.Tabs;

public class ReportsTab : UserControl
{
    private readonly ReportService _reportService;
    private readonly DataGridView _gridRevenue = new();
    private readonly DataGridView _gridOccupancy = new();
    private readonly Label _lblTotals = new();

    public ReportsTab(ReportService reportService)
    {
        _reportService = reportService;
        Dock = DockStyle.Fill;
        Padding = new Padding(12);
        BuildUi();
        RefreshData();
    }

    private void BuildUi()
    {
        var topPanel = new Panel { Dock = DockStyle.Top, Height = 44 };
        var btnRefresh = new Button
        {
            Text = "Hesabatları yenilə",
            Left = 0,
            Top = 4,
            Width = 170,
            Height = 32,
            BackColor = Color.FromArgb(25, 118, 210),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnRefresh.Click += (_, _) => RefreshData();
        topPanel.Controls.Add(btnRefresh);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 480
        };

        // Sol tərəf: Film üzrə gəlir (F11)
        var lblRev = new Label
        {
            Text = "Film üzrə gəlir",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        ConfigureGrid(_gridRevenue);

        _lblTotals.Dock = DockStyle.Bottom;
        _lblTotals.Height = 36;
        _lblTotals.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        _lblTotals.ForeColor = Color.FromArgb(46, 125, 50);
        _lblTotals.TextAlign = ContentAlignment.MiddleLeft;

        split.Panel1.Controls.Add(_gridRevenue);
        split.Panel1.Controls.Add(lblRev);
        split.Panel1.Controls.Add(_lblTotals);

        // Sağ tərəf: Seans doluluğu (F12)
        var lblOcc = new Label
        {
            Text = "Seans doluluğu",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        ConfigureGrid(_gridOccupancy);

        split.Panel2.Controls.Add(_gridOccupancy);
        split.Panel2.Controls.Add(lblOcc);

        Controls.Add(split);
        Controls.Add(topPanel);
    }

    public void RefreshData()
    {
        var revenues = _reportService.GetMovieRevenues();
        _gridRevenue.DataSource = null;
        _gridRevenue.DataSource = revenues.Select(r => new
        {
            Film = r.MovieTitle,
            Bilet = r.TicketCount,
            Gəlir = $"{r.TotalRevenue:F2} AZN"
        }).ToList();

        int totalTickets = revenues.Sum(r => r.TicketCount);
        decimal totalRevenue = revenues.Sum(r => r.TotalRevenue);
        _lblTotals.Text = $"CƏMİ: {totalTickets} bilet   |   {totalRevenue:F2} AZN";

        var occupancies = _reportService.GetSessionOccupancies();
        _gridOccupancy.DataSource = null;
        _gridOccupancy.DataSource = occupancies.Select(o => new
        {
            Film = o.MovieTitle,
            Vaxt = o.StartTime.ToString("dd.MM HH:mm"),
            Zal = o.Hall,
            Yer = $"{o.SoldCount}/{o.Capacity}",
            Doluluq = $"{o.OccupancyPercent:F0}%"
        }).ToList();
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
    }
}