using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.Services;

namespace CinemaApp.DesktopUI.Tabs;

public class TicketsTab : UserControl
{
    private record SessionOption(int Id, decimal Price, DateTime StartTime, string Display);

    private readonly TicketService _ticketService;
    private readonly SessionService _sessionService;
    private readonly ComboBox _cmbSession = new();
    private readonly Label _lblInfo = new();
    private readonly Button[,] _seatButtons = new Button[5, 8];
    private readonly Label _lblSelectedSeat = new();
    private readonly TextBox _txtCustomerName = new();
    private readonly TextBox _txtCustomerAge = new();
    private readonly CheckBox _chkStudent = new();
    private readonly DataGridView _gridTickets = new();

    private HashSet<(int Row, int Seat)> _soldSeats = new();
    private readonly HashSet<(int Row, int Seat)> _selectedSeats = new();

    public TicketsTab(TicketService ticketService, SessionService sessionService)
    {
        _ticketService = ticketService;
        _sessionService = sessionService;
        Dock = DockStyle.Fill;
        Padding = new Padding(12);
        BuildUi();
        RefreshData();
    }

    private void BuildUi()
    {
        var topPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 3,
            Padding = new Padding(0, 0, 0, 10)
        };
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var lblSeans = new Label
        {
            Text = "Seans:",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 8, 0)
        };

        _cmbSession.Dock = DockStyle.Fill;
        _cmbSession.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbSession.SelectedIndexChanged += (_, _) => LoadSelectedSession();

        _lblInfo.AutoSize = true;
        _lblInfo.Anchor = AnchorStyles.Right;
        _lblInfo.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _lblInfo.Margin = new Padding(14, 6, 0, 0);

        topPanel.Controls.Add(lblSeans, 0, 0);
        topPanel.Controls.Add(_cmbSession, 1, 0);
        topPanel.Controls.Add(_lblInfo, 2, 0);

        var rightPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 390,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(14, 0, 0, 0)
        };
        rightPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        _lblSelectedSeat.AutoSize = true;
        _lblSelectedSeat.MaximumSize = new Size(360, 0);
        _lblSelectedSeat.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _lblSelectedSeat.ForeColor = CinemaTheme.Gold;
        _lblSelectedSeat.Margin = new Padding(0, 0, 0, 10);
        _lblSelectedSeat.Text = "Seçilmiş yerlər: (xəritədən 1 və ya bir neçə yer seçin)";

        var inputGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 3,
            Margin = new Padding(0, 0, 0, 8)
        };
        inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        inputGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        inputGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        inputGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        inputGrid.Controls.Add(new Label { Text = "Müştərinin adı:", AutoSize = true, Margin = new Padding(0, 0, 8, 4) }, 0, 0);
        inputGrid.Controls.Add(new Label { Text = "Yaş:", AutoSize = true, Margin = new Padding(8, 0, 0, 4) }, 1, 0);

        _txtCustomerName.Dock = DockStyle.Fill;
        _txtCustomerName.PlaceholderText = "məs: Nərmin";
        _txtCustomerName.Margin = new Padding(0, 0, 8, 0);

        _txtCustomerAge.Dock = DockStyle.Fill;
        _txtCustomerAge.PlaceholderText = "məs: 19";
        _txtCustomerAge.Margin = new Padding(8, 0, 0, 0);

        _chkStudent.Text = "Tələbə (həftəiçi 17:00-dan əvvəl -20%)";
        _chkStudent.AutoSize = true;
        _chkStudent.Margin = new Padding(0, 8, 0, 0);
        _chkStudent.CheckedChanged += (_, _) => UpdateSelectedSeatsLabel();

        inputGrid.Controls.Add(_txtCustomerName, 0, 1);
        inputGrid.Controls.Add(_txtCustomerAge, 1, 1);
        inputGrid.Controls.Add(_chkStudent, 0, 2);
        inputGrid.SetColumnSpan(_chkStudent, 2);

        var btnSell = new Button
        {
            Text = "Bilet sat",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 8),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnSell.Click += (_, _) => RunSafe(SellSelectedTickets);

        var lblList = new Label
        {
            Text = "Seansın biletləri:",
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Margin = new Padding(0, 8, 0, 6)
        };

        _gridTickets.Dock = DockStyle.Fill;
        _gridTickets.ReadOnly = true;
        _gridTickets.AllowUserToAddRows = false;
        _gridTickets.AllowUserToDeleteRows = false;
        _gridTickets.RowHeadersVisible = false;
        _gridTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridTickets.MultiSelect = false;
        _gridTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        var btnRefund = new Button
        {
            Text = "Seçilmiş bileti qaytar",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 8, 0, 0),
            BackColor = Color.FromArgb(198, 40, 40),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnRefund.Click += (_, _) => RunSafe(RefundTicket);

        rightPanel.Controls.Add(_lblSelectedSeat, 0, 0);
        rightPanel.Controls.Add(inputGrid, 0, 1);
        rightPanel.Controls.Add(btnSell, 0, 2);
        rightPanel.Controls.Add(lblList, 0, 3);
        rightPanel.Controls.Add(_gridTickets, 0, 4);
        rightPanel.Controls.Add(btnRefund, 0, 5);

        var hallPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(34, 12, 18),
            Padding = new Padding(18),
            ColumnCount = 1,
            RowCount = 3
        };
        hallPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        hallPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        hallPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        hallPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        var lblScreen = new Label
        {
            Text = "E K R A N",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(255, 204, 51),
            ForeColor = Color.FromArgb(50, 10, 16),
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Margin = new Padding(36, 0, 6, 10)
        };

        var seatsGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(34, 12, 18),
            ColumnCount = 9,
            RowCount = 5
        };
        seatsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36));
        for (int c = 0; c < 8; c++)
            seatsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5f));
        for (int r = 0; r < 5; r++)
            seatsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));

        for (int row = 1; row <= 5; row++)
        {
            var lblRow = new Label
            {
                Text = $"S{row}",
                Dock = DockStyle.Fill,
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            seatsGrid.Controls.Add(lblRow, 0, row - 1);

            for (int seat = 1; seat <= 8; seat++)
            {
                int r = row;
                int s = seat;
                var btn = new Button
                {
                    Text = $"{r}-{s}",
                    Dock = DockStyle.Fill,
                    Margin = new Padding(4),
                    Padding = Padding.Empty,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (_, _) => ToggleSeat(r, s);

                _seatButtons[row - 1, seat - 1] = btn;
                seatsGrid.Controls.Add(btn, seat, row - 1);
            }
        }

        var lblLegend = new Label
        {
            Text = "Yaşıl: Boş   |   Qırmızı: Satılıb   |   Sarı: Seçilib (bir neçə yer seçmək olar)",
            Dock = DockStyle.Fill,
            ForeColor = Color.Gainsboro,
            Font = new Font("Segoe UI", 9f),
            TextAlign = ContentAlignment.MiddleCenter
        };

        hallPanel.Controls.Add(lblScreen, 0, 0);
        hallPanel.Controls.Add(seatsGrid, 0, 1);
        hallPanel.Controls.Add(lblLegend, 0, 2);

        Controls.Add(hallPanel);
        Controls.Add(rightPanel);
        Controls.Add(topPanel);
    }

    public void RefreshData()
    {
        int? previousId = (_cmbSession.SelectedItem as SessionOption)?.Id;
        var sessions = _sessionService.GetAll();
        var options = sessions.Select(s => new SessionOption(
            s.Id,
            s.Price,
            s.StartTime,
            $"#{s.Id} | {s.MovieTitle} | Zal {s.Hall} | {s.StartTime:dd.MM.yyyy HH:mm} | {s.Price:F2} AZN | {s.MovieAgeLimit}+"
        )).ToList();

        _cmbSession.DataSource = null;
        _cmbSession.DataSource = options;
        _cmbSession.DisplayMember = nameof(SessionOption.Display);
        _cmbSession.ValueMember = nameof(SessionOption.Id);

        if (previousId is not null)
        {
            var match = options.FirstOrDefault(o => o.Id == previousId);
            if (match is not null) _cmbSession.SelectedItem = match;
        }

        LoadSelectedSession();
    }

    private void LoadSelectedSession()
    {
        _selectedSeats.Clear();
        UpdateSelectedSeatsLabel();

        if (_cmbSession.SelectedItem is not SessionOption item)
        {
            _soldSeats.Clear();
            _lblInfo.Text = "Seans yoxdur";
            _gridTickets.DataSource = null;
            PaintSeats();
            return;
        }

        var tickets = _ticketService.GetBySessionId(item.Id);
        _soldSeats = tickets.Select(t => (t.Row, t.Seat)).ToHashSet();
        _lblInfo.Text = $"Boş yer: {40 - _soldSeats.Count} / 40";

        _gridTickets.DataSource = null;
        _gridTickets.DataSource = tickets.Select(t => new
        {
            t.Id,
            Yer = $"S{t.Row}-Y{t.Seat}",
            Müştəri = t.CustomerName,
            Qiymət = $"{t.Price:F2} AZN"
        }).ToList();

        PaintSeats();
    }

    private void ToggleSeat(int row, int seat)
    {
        var key = (row, seat);
        if (!_selectedSeats.Remove(key))
            _selectedSeats.Add(key);

        UpdateSelectedSeatsLabel();
        PaintSeats();
    }

    private void UpdateSelectedSeatsLabel()
    {
        if (_selectedSeats.Count == 0)
        {
            _lblSelectedSeat.Text = "Seçilmiş yerlər: (xəritədən 1 və ya bir neçə yer seçin)";
            return;
        }

        var ordered = _selectedSeats
            .OrderBy(s => s.Row)
            .ThenBy(s => s.Seat)
            .Select(s => $"S{s.Row}-Y{s.Seat}");

        decimal unitPrice = 0;
        bool discounted = false;
        if (_cmbSession.SelectedItem is SessionOption item)
        {
            unitPrice = item.Price;
            if (_chkStudent.Checked && TicketService.IsStudentDiscountEligible(item.StartTime))
            {
                unitPrice = Math.Round(item.Price * 0.80m, 2);
                discounted = true;
            }
        }

        decimal total = unitPrice * _selectedSeats.Count;
        string tag = discounted ? " (-20% tələbə)" : "";
        _lblSelectedSeat.Text = $"Seçilmiş ({_selectedSeats.Count} yer): {string.Join(", ", ordered)}  |  Cəmi: {total:F2} AZN{tag}";
    }

    private void PaintSeats()
    {
        for (int row = 1; row <= 5; row++)
        {
            for (int seat = 1; seat <= 8; seat++)
            {
                var btn = _seatButtons[row - 1, seat - 1];
                bool isSold = _soldSeats.Contains((row, seat));
                bool isSelected = _selectedSeats.Contains((row, seat));

                if (isSelected)
                {
                    btn.BackColor = Color.FromArgb(255, 204, 51);
                    btn.ForeColor = Color.FromArgb(40, 10, 16);
                }
                else if (isSold)
                {
                    btn.BackColor = Color.FromArgb(198, 40, 40);
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.BackColor = Color.FromArgb(46, 125, 50);
                    btn.ForeColor = Color.White;
                }
            }
        }
    }

    private void SellSelectedTickets()
    {
        if (_cmbSession.SelectedItem is not SessionOption item)
            throw new BusinessException("Əvvəlcə seans seçin");

        if (_selectedSeats.Count == 0)
            throw new BusinessException("Xəritədən ən azı 1 oturacaq seçin");

        if (!int.TryParse(_txtCustomerAge.Text, out int age))
            throw new BusinessException("Müştərinin yaşı tam rəqəm olmalıdır");

        var seatsToSell = _selectedSeats.OrderBy(s => s.Row).ThenBy(s => s.Seat).ToList();
        var soldList = new List<TicketDto>();

        foreach (var (row, seat) in seatsToSell)
        {
            var ticket = _ticketService.Sell(item.Id, row, seat, _txtCustomerName.Text, age, _chkStudent.Checked);
            soldList.Add(ticket);
        }

        _txtCustomerName.Clear();
        _txtCustomerAge.Clear();
        _chkStudent.Checked = false;
        LoadSelectedSession();

        string seatNames = string.Join(", ", soldList.Select(t => $"#{t.Id} (S{t.Row}-Y{t.Seat})"));
        decimal totalPrice = soldList.Sum(t => t.Price);

        MessageBox.Show(
            $"{soldList.Count} bilet satıldı!\nYerlər: {seatNames}\nCəmi: {totalPrice:F2} AZN",
            "Bilet satıldı",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void RefundTicket()
    {
        if (_gridTickets.CurrentRow is null)
            throw new BusinessException("Qaytarmaq üçün cədvəldən bilet seçin");

        int ticketId = (int)_gridTickets.CurrentRow.Cells["Id"].Value;
        var ticket = _ticketService.GetById(ticketId);
        if (ticket is null)
            throw new BusinessException($"{ticketId} nömrəli bilet tapılmadı");

        var confirm = MessageBox.Show(
            $"#{ticket.Id} | {ticket.MovieTitle} | Sıra {ticket.Row}, Yer {ticket.Seat}\nBu bilet qaytarılsın?",
            "Təsdiq",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        var refunded = _ticketService.Refund(ticketId);
        LoadSelectedSession();
        MessageBox.Show($"Bilet qaytarıldı. Sıra {refunded.Row}, yer {refunded.Seat} yenidən boşdur.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void RunSafe(Action action)
    {
        try
        {
            action();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}