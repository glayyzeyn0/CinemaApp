namespace CinemaApp.DesktopUI;

public static class CinemaTheme
{
    public static readonly Color BgDark = Color.FromArgb(20, 20, 26);
    public static readonly Color BgSidebar = Color.FromArgb(28, 14, 20);
    public static readonly Color BgCard = Color.FromArgb(30, 30, 40);
    public static readonly Color BgInput = Color.FromArgb(44, 44, 58);
    public static readonly Color Crimson = Color.FromArgb(179, 18, 43);
    public static readonly Color Gold = Color.FromArgb(255, 204, 51);
    public static readonly Color TextMain = Color.FromArgb(242, 240, 244);
    public static readonly Color TextMuted = Color.FromArgb(175, 170, 182);

    public static void Apply(Control root)
    {
        if (root is UserControl or SplitContainer or SplitterPanel)
        {
            root.BackColor = BgDark;
            root.ForeColor = TextMain;
        }
        else if (root is Panel panel)
        {
            if (panel.BackColor == SystemColors.Control || panel.BackColor == Color.Transparent)
                panel.BackColor = BgDark;
        }
        else if (root is Label lbl)
        {
            if (lbl.BackColor == SystemColors.Control || lbl.BackColor == Color.Transparent)
                lbl.ForeColor = TextMain;
        }
        else if (root is CheckBox chk)
        {
            chk.ForeColor = Gold;
        }
        else if (root is TextBox txt)
        {
            txt.BackColor = BgInput;
            txt.ForeColor = TextMain;
            txt.BorderStyle = BorderStyle.FixedSingle;
        }
        else if (root is ComboBox cmb)
        {
            cmb.BackColor = BgInput;
            cmb.ForeColor = TextMain;
            cmb.FlatStyle = FlatStyle.Flat;
        }
        else if (root is Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
        }
        else if (root is DataGridView grid)
        {
            StyleGrid(grid);
        }

        foreach (Control child in root.Controls)
        {
            Apply(child);
        }
    }

    private static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = BgCard;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Color.FromArgb(52, 52, 66);
        grid.EnableHeadersVisualStyles = false;
        grid.RowTemplate.Height = 32;
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

        grid.ColumnHeadersDefaultCellStyle.BackColor = BgSidebar;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Gold;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

        grid.DefaultCellStyle.BackColor = BgCard;
        grid.DefaultCellStyle.ForeColor = TextMain;
        grid.DefaultCellStyle.SelectionBackColor = Crimson;
        grid.DefaultCellStyle.SelectionForeColor = Color.White;

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(36, 36, 48);
    }
}