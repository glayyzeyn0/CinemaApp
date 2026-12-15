using System.Globalization;
using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.Services;

namespace CinemaApp.DesktopUI.Tabs;

public class SessionsTab : UserControl
{
    private readonly SessionService _sessionService;
    private readonly MovieService _movieService;
    private readonly DataGridView _grid = new();
    private readonly CheckBox _chkToday = new();
    private readonly ComboBox _cmbMovie = new();
    private readonly ComboBox _cmbHall = new();
    private readonly DateTimePicker _dtpStart = new();
    private readonly TextBox _txtPrice = new();
    private int? _selectedId;

    public SessionsTab(SessionService sessionService, MovieService movieService)
    {
        _sessionService = sessionService;
        _movieService = movieService;
        Dock = DockStyle.Fill;
        Padding = new Padding(12);
        BuildUi();
        RefreshData();
    }

    private void BuildUi()
    {
        // Yuxarı filtr paneli (F6: Bugünkü seanslar)
        var topPanel = new Panel { Dock = DockStyle.Top, Height = 40 };
        _chkToday.Text = "Yalnız bugünkü seanslar";
        _chkToday.AutoSize = true;
        _chkToday.Left = 0;
        _chkToday.Top = 8;
        _chkToday.CheckedChanged += (_, _) => LoadSessions();
        topPanel.Controls.Add(_chkToday);

        // Sağ tərəf: daxiletmə paneli
        var formPanel = new Panel { Dock = DockStyle.Right, Width = 280, Padding = new Padding(12, 0, 0, 0) };
        int y = 8;

        formPanel.Controls.Add(new Label { Text = "Film:", Left = 12, Top = y, AutoSize = true });
        y += 22;
        _cmbMovie.SetBounds(12, y, 250, 28);
        _cmbMovie.DropDownStyle = ComboBoxStyle.DropDownList;
        formPanel.Controls.Add(_cmbMovie);
        y += 38;

        formPanel.Controls.Add(new Label { Text = "Zal (1–3):", Left = 12, Top = y, AutoSize = true });
        y += 22;
        _cmbHall.SetBounds(12, y, 250, 28);
        _cmbHall.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbHall.Items.AddRange([1, 2, 3]);
        _cmbHall.SelectedIndex = 0;
        formPanel.Controls.Add(_cmbHall);
        y += 38;

        formPanel.Controls.Add(new Label { Text = "Başlama vaxtı:", Left = 12, Top = y, AutoSize = true });
        y += 22;
        _dtpStart.SetBounds(12, y, 250, 28);
        _dtpStart.Format = DateTimePickerFormat.Custom;
        _dtpStart.CustomFormat = "dd.MM.yyyy HH:mm";
        _dtpStart.Value = DateTime.Now.AddHours(2);
        formPanel.Controls.Add(_dtpStart);
        y += 38;

        formPanel.Controls.Add(new Label { Text = "Qiymət (AZN):", Left = 12, Top = y, AutoSize = true });
        y += 22;
        _txtPrice.SetBounds(12, y, 250, 28);
        _txtPrice.PlaceholderText = "məs: 9.00";
        formPanel.Controls.Add(_txtPrice);
        y += 42;

        var btnAdd = CreateButton("Əlavə et", Color.FromArgb(46, 125, 50), 12, y);
        btnAdd.Click += (_, _) => RunSafe(AddSession);

        var btnUpdate = CreateButton("Yenilə", Color.FromArgb(25, 118, 210), 142, y);
        btnUpdate.Click += (_, _) => RunSafe(UpdateSession);
        y += 42;

        var btnDelete = CreateButton("Sil", Color.FromArgb(198, 40, 40), 12, y);
        btnDelete.Click += (_, _) => RunSafe(DeleteSession);

        var btnClear = CreateButton("Təmizlə", Color.FromArgb(110, 110, 115), 142, y);
        btnClear.Click += (_, _) => ClearForm();

        formPanel.Controls.AddRange([btnAdd, btnUpdate, btnDelete, btnClear]);

        // Mərkəz: cədvəl
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.CellClick += Grid_CellClick;

        Controls.Add(_grid);
        Controls.Add(formPanel);
        Controls.Add(topPanel);
    }

    public void RefreshData()
    {
        var movies = _movieService.GetAll();
        _cmbMovie.DataSource = null;
        _cmbMovie.DataSource = movies;
        _cmbMovie.DisplayMember = "Title";
        _cmbMovie.ValueMember = "Id";

        LoadSessions();
    }

    private void LoadSessions()
    {
        var sessions = _chkToday.Checked ? _sessionService.GetToday() : _sessionService.GetAll();
        _grid.DataSource = null;
        _grid.DataSource = sessions.Select(s => new
        {
            s.Id,
            Film = s.MovieTitle,
            Zal = s.Hall,
            Vaxt = $"{s.StartTime:dd.MM.yyyy HH:mm}–{s.EndTime:HH:mm}",
            Qiymət = $"{s.Price:F2} AZN",
            Yer = $"{s.SoldCount}/40"
        }).ToList();
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        int id = (int)_grid.Rows[e.RowIndex].Cells["Id"].Value;
        var session = _sessionService.GetById(id);
        if (session is null) return;

        _selectedId = session.Id;
        _cmbMovie.SelectedValue = session.MovieId;
        _cmbHall.SelectedItem = session.Hall;
        _dtpStart.Value = session.StartTime;
        _txtPrice.Text = session.Price.ToString("F2", CultureInfo.InvariantCulture);
    }

    private void AddSession()
    {
        var dto = ReadDto();
        _sessionService.Add(dto);
        ClearForm();
        LoadSessions();
        MessageBox.Show("Seans əlavə olundu.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void UpdateSession()
    {
        if (_selectedId is null)
            throw new BusinessException("Yeniləmək üçün cədvəldən seans seçin");

        var dto = ReadDto();
        dto.Id = _selectedId.Value;
        _sessionService.Update(dto);
        ClearForm();
        LoadSessions();
        MessageBox.Show("Seans yeniləndi.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void DeleteSession()
    {
        if (_selectedId is null)
            throw new BusinessException("Silmək üçün cədvəldən seans seçin");

        _sessionService.Delete(_selectedId.Value);
        ClearForm();
        LoadSessions();
        MessageBox.Show("Seans silindi.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private SessionDto ReadDto()
    {
        if (_cmbMovie.SelectedValue is not int movieId)
            throw new BusinessException("Əvvəlcə film seçin");

        string priceText = _txtPrice.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
            throw new BusinessException("Düzgün qiymət daxil edin (məs: 9.00)");

        return new SessionDto
        {
            MovieId = movieId,
            Hall = (int)_cmbHall.SelectedItem!,
            StartTime = _dtpStart.Value,
            Price = price
        };
    }

    private void ClearForm()
    {
        _selectedId = null;
        _txtPrice.Clear();
        _dtpStart.Value = DateTime.Now.AddHours(2);
    }

    private static Button CreateButton(string text, Color bg, int left, int top) => new()
    {
        Text = text,
        Left = left,
        Top = top,
        Width = 120,
        Height = 34,
        BackColor = bg,
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand
    };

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
