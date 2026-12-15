using CinemaApp.BLL;
using CinemaApp.BLL.Services;
using CinemaApp.DesktopUI.Tabs;

namespace CinemaApp.DesktopUI;

public class MainForm : Form
{
    private readonly Panel _contentPanel = new();
    private readonly Label _lblPageTitle = new();
    private readonly List<Button> _navButtons = new();

    private readonly TicketsTab _ticketsTab;
    private readonly MoviesTab _moviesTab;
    private readonly SessionsTab _sessionsTab;
    private readonly ReportsTab _reportsTab;

    public MainForm()
    {
        Text = "CinemaApp — Kinoteatr Bilet Kassası";
        Size = new Size(1220, 740);
        MinimumSize = new Size(1080, 660);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        Font = new Font("Segoe UI", 10f);
        BackColor = CinemaTheme.BgDark;
        ForeColor = CinemaTheme.TextMain;

        StorageType storageType = StorageType.File;

        var movieService = new MovieService(storageType);
        var sessionService = new SessionService(storageType);
        var ticketService = new TicketService(storageType);
        var reportService = new ReportService(storageType);

        _ticketsTab = new TicketsTab(ticketService, sessionService);
        _moviesTab = new MoviesTab(movieService);
        _sessionsTab = new SessionsTab(sessionService, movieService);
        _reportsTab = new ReportsTab(reportService);

        CinemaTheme.Apply(_ticketsTab);
        CinemaTheme.Apply(_moviesTab);
        CinemaTheme.Apply(_sessionsTab);
        CinemaTheme.Apply(_reportsTab);

        BuildLayout(storageType);
        ShowPage(_ticketsTab, "Bilet kassası", _navButtons[0], _ticketsTab.RefreshData);
    }

    private void BuildLayout(StorageType storageType)
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 240,
            BackColor = CinemaTheme.BgSidebar,
            Padding = new Padding(12)
        };

        var lblLogo = new Label
        {
            Text = "CINEMA APP",
            Dock = DockStyle.Top,
            Height = 46,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = CinemaTheme.Gold,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblSub = new Label
        {
            Text = "Bilet Kassası",
            Dock = DockStyle.Top,
            Height = 26,
            Font = new Font("Segoe UI", 9f),
            ForeColor = CinemaTheme.TextMuted,
            TextAlign = ContentAlignment.TopCenter
        };

        var navPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 20, 0, 0)
        };

        AddNavButton(navPanel, "Bilet kassası", () => ShowPage(_ticketsTab, "Bilet kassası", _navButtons[0], _ticketsTab.RefreshData));
        AddNavButton(navPanel, "Filmlər", () => ShowPage(_moviesTab, "Filmlər", _navButtons[1], _moviesTab.RefreshData));
        AddNavButton(navPanel, "Seanslar", () => ShowPage(_sessionsTab, "Seanslar", _navButtons[2], _sessionsTab.RefreshData));
        AddNavButton(navPanel, "Hesabatlar", () => ShowPage(_reportsTab, "Hesabatlar", _navButtons[3], _reportsTab.RefreshData));

        var lblFooter = new Label
        {
            Text = $"Rejim: {storageType}",
            Dock = DockStyle.Bottom,
            Height = 28,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = CinemaTheme.TextMuted,
            TextAlign = ContentAlignment.MiddleCenter
        };

        sidebar.Controls.Add(navPanel);
        sidebar.Controls.Add(lblSub);
        sidebar.Controls.Add(lblLogo);
        sidebar.Controls.Add(lblFooter);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = CinemaTheme.BgCard,
            Padding = new Padding(18, 0, 18, 0)
        };

        _lblPageTitle.Dock = DockStyle.Fill;
        _lblPageTitle.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
        _lblPageTitle.ForeColor = CinemaTheme.Gold;
        _lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
        header.Controls.Add(_lblPageTitle);

        _contentPanel.Dock = DockStyle.Fill;
        _contentPanel.BackColor = CinemaTheme.BgDark;

        Controls.Add(_contentPanel);
        Controls.Add(header);
        Controls.Add(sidebar);
    }

    private void AddNavButton(FlowLayoutPanel parent, string text, Action onClick)
    {
        var btn = new Button
        {
            Text = $"  {text}",
            Width = 214,
            Height = 44,
            Margin = new Padding(0, 0, 0, 8),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = CinemaTheme.TextMain,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 22, 34);
        btn.Click += (_, _) => onClick();

        _navButtons.Add(btn);
        parent.Controls.Add(btn);
    }

    private void ShowPage(UserControl page, string title, Button activeBtn, Action refresh)
    {
        foreach (var btn in _navButtons)
            btn.BackColor = Color.Transparent;

        activeBtn.BackColor = CinemaTheme.Crimson;
        _lblPageTitle.Text = title;

        _contentPanel.Controls.Clear();
        _contentPanel.Controls.Add(page);
        refresh();
    }
}