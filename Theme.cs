using System;
using System.Drawing;
using System.Windows.Forms;

namespace LMS
{
    static class Theme
    {
        static Color C(string h) { return ColorTranslator.FromHtml(h); }
        static readonly Color Primary = C("#15803D"), Dark = C("#14532D"), Light = C("#DCFCE7"),
            Back = C("#F8FAFC"), Ink = C("#17211B"), Muted = C("#64748B"), Danger = C("#DC2626");

        static Label Text(string s, float size, Color fore, int x, int y, int w, int h)
        {
            return new Label { Text = s, Font = new Font("Segoe UI", size, FontStyle.Bold), ForeColor = fore,
                BackColor = Color.Transparent, Bounds = new Rectangle(x, y, w, h) };
        }

        static void Style(Control root)
        {
            foreach (Control c in root.Controls)
            {
                string n = c.Name.ToLower();
                if (c is Button)
                {
                    var b = (Button)c;
                    bool danger = n.Contains("delete");
                    bool second = n.Contains("edit") || n.Contains("search") || n.Contains("all") || n.Contains("reg") || n.Contains("receipt");
                    b.FlatStyle = FlatStyle.Flat; b.Cursor = Cursors.Hand;
                    b.BackColor = danger ? Danger : second ? Color.White : Primary;
                    b.ForeColor = second ? Primary : Color.White;
                    b.FlatAppearance.BorderColor = danger ? Danger : Primary;
                }
                else if (c is TextBox) ((TextBox)c).BorderStyle = BorderStyle.FixedSingle;
                else if (c is DataGridView) Grid((DataGridView)c);
                else if (c is Label && n.StartsWith("err")) c.ForeColor = Danger;
                Style(c);
            }
        }

        static void Grid(DataGridView g)
        {
            g.BackgroundColor = Color.White; g.BorderStyle = BorderStyle.None; g.RowHeadersVisible = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; g.GridColor = C("#E2E8F0");
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 34; g.RowTemplate.Height = 30;
            g.ColumnHeadersDefaultCellStyle.BackColor = g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Dark;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.DefaultCellStyle.SelectionBackColor = Light; g.DefaultCellStyle.SelectionForeColor = Ink;
            g.AlternatingRowsDefaultCellStyle.BackColor = C("#F0FDF4");
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || !g.Columns.Contains("DueDate") || !g.Columns.Contains("ReturnDate")) return;
                var r = g.Rows[e.RowIndex];
                var due = r.Cells["DueDate"].Value;
                var ret = r.Cells["ReturnDate"].Value;
                if (due is DateTime && (ret == null || ret == DBNull.Value) && (DateTime)due < DateTime.Today)
                    e.CellStyle.ForeColor = Danger;
            };
        }

        static void Base(Form f)
        {
            f.Font = new Font("Segoe UI", 9f);
            f.BackColor = Back; f.ForeColor = Ink;
            f.FormBorderStyle = FormBorderStyle.FixedSingle; f.MaximizeBox = false;
            f.StartPosition = FormStartPosition.CenterScreen;
            Style(f);
        }

        // Inner pages: green header on top, existing controls move down
        public static void Page(Form f)
        {
            Base(f);
            foreach (Control c in f.Controls) c.Top += 56;
            f.ClientSize = new Size(f.ClientSize.Width, f.ClientSize.Height + 56);
            var head = new Panel { BackColor = Dark, Bounds = new Rectangle(0, 0, f.ClientSize.Width, 46) };
            head.Controls.Add(Text(f.Text, 13f, Color.White, 16, 10, f.ClientSize.Width - 20, 28));
            f.Controls.Add(head);
        }

        // Login: split screen with password toggle
        public static void Login(Form f)
        {
            Base(f);
            int h = Math.Max(f.ClientSize.Height + 40, 320);
            foreach (Control c in f.Controls) { c.Left += 280; c.Top += 70; }
            f.ClientSize = new Size(f.ClientSize.Width + 280, h + 40);
            var side = new Panel { BackColor = Dark, Bounds = new Rectangle(0, 0, 260, f.ClientSize.Height) };
            side.Controls.Add(Text("LIBRARY\nMANAGEMENT\nSYSTEM", 18f, Color.White, 24, 80, 230, 120));
            side.Controls.Add(Text("Books, members and accounts", 9f, Light, 26, 215, 220, 22));
            f.Controls.Add(side);
            f.Controls.Add(Text("Welcome back", 16f, Primary, 300, 24, 260, 34));
            var pass = f.Controls["txtPass"] as TextBox;
            if (pass == null) return;
            var show = new CheckBox { Text = "Show password", AutoSize = true, Location = new Point(300, f.ClientSize.Height - 34) };
            bool system = pass.UseSystemPasswordChar;
            char mask = pass.PasswordChar;
            show.CheckedChanged += (s, e) =>
            {
                pass.UseSystemPasswordChar = !show.Checked && system;
                pass.PasswordChar = show.Checked ? '\0' : mask;
            };
            f.Controls.Add(show);
        }

        // Dashboard: existing buttons become the sidebar (their Click events stay)
        public static void Dashboard(Form f, Label welcome, Label old, params string[] menu)
        {
            Base(f);
            f.ClientSize = new Size(900, 520);
            var side = new Panel { BackColor = Dark, Bounds = new Rectangle(0, 0, 220, 520) };
            side.Controls.Add(Text("LIBRARY\nMANAGEMENT SYSTEM", 11f, Color.White, 18, 20, 200, 48));
            int y = 90;
            foreach (string name in menu)
            {
                var b = (Button)f.Controls[name];
                b.Bounds = new Rectangle(10, name == "btnlogout" ? 462 : y, 200, 40);
                b.BackColor = Dark; b.ForeColor = Light; b.TextAlign = ContentAlignment.MiddleLeft;
                b.FlatAppearance.BorderSize = 0; b.FlatAppearance.MouseOverBackColor = Primary;
                side.Controls.Add(b);
                y += 46;
            }
            f.Controls.Add(side);
            old.Visible = false;
            welcome.Bounds = new Rectangle(244, 24, 620, 34);
            welcome.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            f.Controls.Add(Text(DateTime.Today.ToString("dddd, dd MMMM yyyy"), 9f, Muted, 246, 62, 400, 20));
        }

        public static void Card(Form f, int i, string title, object value)
        {
            var v = f.Controls["card" + i] as Label;
            if (v == null)
            {
                var p = new Panel { BackColor = Color.White, Bounds = new Rectangle(244 + i % 3 * 214, 100 + i / 3 * 124, 200, 110) };
                p.Controls.Add(new Panel { BackColor = Primary, Bounds = new Rectangle(0, 0, 5, 110) });
                p.Controls.Add(Text(title, 9.5f, Muted, 18, 16, 175, 22));
                f.Controls.Add(p);
                v = Text("", 20f, Dark, 244 + i % 3 * 214 + 16, 150 + i / 3 * 124, 180, 44);
                v.Name = "card" + i; v.BackColor = Color.White;
                f.Controls.Add(v); v.BringToFront();
            }
            v.Text = value.ToString();
        }
    }
}
