namespace NotepadApp;

internal static class Gorunum
{
    public static readonly Color Yesil = Color.FromArgb(24, 77, 68);
    public static readonly Color Murekkep = Color.FromArgb(35, 52, 47);
    public static readonly Color Kagit = Color.FromArgb(255, 253, 247);
    public static readonly Color Kenar = Color.FromArgb(239, 237, 226);
    public static readonly Color Soluk = Color.FromArgb(77, 98, 89);
    public static readonly Color Kiremit = Color.FromArgb(148, 58, 36);

    public static Label Etiket(string text, float size, Color color, bool bold = false) => new()
    {
        Text = text, ForeColor = color, Dock = DockStyle.Fill, AutoEllipsis = true,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty
    };

    public static Button Dugme(string name, string text, bool primary = false) 
    {
        var button = new Button
        {
            Name = name, Text = text, AutoSize = true, Height = 36, FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Yesil : Kagit, ForeColor = primary ? Color.White : Murekkep,
            Padding = new Padding(8, 2, 8, 2), Margin = new Padding(0, 0, 8, 0),
            Cursor = Cursors.Hand, UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderColor = primary ? Yesil : Color.FromArgb(182, 187, 174);
        return button;
    }
}

internal sealed class NotListesi : ListBox
{
    public NotListesi()
    {
        Name = "NotListesi";
        AccessibleName = "Notlar";
        Dock = DockStyle.Fill;
        BorderStyle = BorderStyle.None;
        DrawMode = DrawMode.OwnerDrawFixed;
        IntegralHeight = false;
        ItemHeight = 65;
        BackColor = Gorunum.Kenar;
        DisplayMember = nameof(Not.Baslik);
        Margin = Padding.Empty;
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count) return;
        var note = (Not)Items[e.Index];
        bool selected = e.State.HasFlag(DrawItemState.Selected);
        var bg = selected ? Color.FromArgb(218, 231, 215) : BackColor;
        using var fill = new SolidBrush(bg);
        e.Graphics.FillRectangle(fill, e.Bounds);
        if (selected)
        {
            using var mark = new SolidBrush(Gorunum.Yesil);
            e.Graphics.FillRectangle(mark, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);
        }
        var flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        int left = e.Bounds.X + 12;
        int width = Math.Max(1, e.Bounds.Width - 24);
        TextRenderer.DrawText(e.Graphics, note.Baslik, Font, new Rectangle(left,e.Bounds.Y+8,width,26), Gorunum.Murekkep, flags);
        TextRenderer.DrawText(e.Graphics, note.Duzenlenme.ToLocalTime().ToString("dd.MM.yyyy  HH:mm"), Font,
            new Rectangle(left,e.Bounds.Y+34,width,24), Gorunum.Soluk, flags);
        if (Focused) e.DrawFocusRectangle();
    }
}