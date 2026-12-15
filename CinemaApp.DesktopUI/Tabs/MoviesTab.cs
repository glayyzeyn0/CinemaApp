using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.Services;

namespace CinemaApp.DesktopUI.Tabs;

public class MoviesTab : UserControl
{
    private readonly MovieService _movieService;
    private readonly DataGridView _grid = new();
    private readonly TextBox _txtSearch = new();
    private readonly TextBox _txtTitle = new();
    private readonly TextBox _txtGenre = new();
    private readonly TextBox _txtDuration = new();
    private readonly TextBox _txtAgeLimit = new();
    private int? _selectedId;

    public MoviesTab(MovieService movieService)
    {
        _movieService = movieService;
        Dock = DockStyle.Fill;
        Padding = new Padding(12);
        BuildUi();
        RefreshData();
    }

    private void BuildUi()
    {
        // Yuxarı axtarış paneli
        var topPanel = new Panel { Dock = DockStyle.Top, Height = 44 };
        var lblSearch = new Label { Text = "Axtar:", AutoSize = true, Left = 0, Top = 10 };
        _txtSearch.SetBounds(55, 7, 260, 28);
        _txtSearch.PlaceholderText = "Filmin adı...";
        _txtSearch.TextChanged += (_, _) => LoadGrid(_movieService.SearchByTitle(_txtSearch.Text));
        topPanel.Controls.AddRange([lblSearch, _txtSearch]);

        // Sağ tərəf: daxiletmə paneli
        var formPanel = new Panel { Dock = DockStyle.Right, Width = 270, Padding = new Padding(12, 0, 0, 0) };
        int y = 8;

        void AddField(string label, TextBox box, string placeholder = "")
        {
            formPanel.Controls.Add(new Label { Text = label, Left = 12, Top = y, AutoSize = true });
            y += 22;
            box.SetBounds(12, y, 240, 28);
            box.PlaceholderText = placeholder;
            formPanel.Controls.Add(box);
            y += 38;
        }

        AddField("Filmin adı:", _txtTitle, "məs: Son qatar");
        AddField("Janr:", _txtGenre, "məs: Triller");
        AddField("Müddət (30–300 dəq):", _txtDuration, "məs: 118");
        AddField("Yaş həddi (0, 6, 12, 16, 18):", _txtAgeLimit, "məs: 16");

        var btnAdd = CreateButton("Əlavə et", Color.FromArgb(46, 125, 50), 12, y);
        btnAdd.Click += (_, _) => RunSafe(AddMovie);

        var btnUpdate = CreateButton("Yenilə", Color.FromArgb(25, 118, 210), 136, y);
        btnUpdate.Click += (_, _) => RunSafe(UpdateMovie);
        y += 42;

        var btnDelete = CreateButton("Sil", Color.FromArgb(198, 40, 40), 12, y);
        btnDelete.Click += (_, _) => RunSafe(DeleteMovie);

        var btnClear = CreateButton("Təmizlə", Color.FromArgb(110, 110, 115), 136, y);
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
        LoadGrid(_movieService.SearchByTitle(_txtSearch.Text));
    }

    private void LoadGrid(List<MovieDto> movies)
    {
        _grid.DataSource = null;
        _grid.DataSource = movies.Select(m => new
        {
            m.Id,
            Ad = m.Title,
            Janr = m.Genre,
            Müddət = $"{m.DurationMinutes} dəq",
            Yaş = $"{m.AgeLimit}+"
        }).ToList();
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        int id = (int)_grid.Rows[e.RowIndex].Cells["Id"].Value;
        var movie = _movieService.GetById(id);
        if (movie is null) return;

        _selectedId = movie.Id;
        _txtTitle.Text = movie.Title;
        _txtGenre.Text = movie.Genre;
        _txtDuration.Text = movie.DurationMinutes.ToString();
        _txtAgeLimit.Text = movie.AgeLimit.ToString();
    }

    private void AddMovie()
    {
        var dto = ReadDto();
        _movieService.Add(dto);
        ClearForm();
        RefreshData();
        MessageBox.Show("Film əlavə olundu.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void UpdateMovie()
    {
        if (_selectedId is null)
            throw new BusinessException("Yeniləmək üçün cədvəldən film seçin");

        var dto = ReadDto();
        dto.Id = _selectedId.Value;
        _movieService.Update(dto);
        ClearForm();
        RefreshData();
        MessageBox.Show("Film yeniləndi.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void DeleteMovie()
    {
        if (_selectedId is null)
            throw new BusinessException("Silmək üçün cədvəldən film seçin");

        _movieService.Delete(_selectedId.Value);
        ClearForm();
        RefreshData();
        MessageBox.Show("Film silindi.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private MovieDto ReadDto()
    {
        if (!int.TryParse(_txtDuration.Text, out int duration))
            throw new BusinessException("Müddət tam rəqəm olmalıdır");
        if (!int.TryParse(_txtAgeLimit.Text, out int ageLimit))
            throw new BusinessException("Yaş həddi tam rəqəm olmalıdır");

        return new MovieDto
        {
            Title = _txtTitle.Text,
            Genre = _txtGenre.Text,
            DurationMinutes = duration,
            AgeLimit = ageLimit
        };
    }

    private void ClearForm()
    {
        _selectedId = null;
        _txtTitle.Clear();
        _txtGenre.Clear();
        _txtDuration.Clear();
        _txtAgeLimit.Clear();
    }

    private static Button CreateButton(string text, Color bg, int left, int top) => new()
    {
        Text = text,
        Left = left,
        Top = top,
        Width = 116,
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