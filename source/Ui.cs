// Оформление окна. Логика переключения и тексты — в AimSwitcher.cs.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AimSwitcher
{
    static class Theme
    {
        public static readonly Color Back = Color.FromArgb(15, 17, 21);
        public static readonly Color Card = Color.FromArgb(26, 29, 36);
        public static readonly Color CardHover = Color.FromArgb(37, 41, 51);
        public static readonly Color Accent = Color.FromArgb(240, 166, 58);
        public static readonly Color AccentHover = Color.FromArgb(255, 188, 92);
        public static readonly Color Text = Color.FromArgb(240, 242, 245);
        public static readonly Color Muted = Color.FromArgb(139, 148, 161);
        public static readonly Color Line = Color.FromArgb(44, 49, 60);
        public static readonly Color Danger = Color.FromArgb(255, 96, 96);

        // Значок и логотип вшиты в exe при сборке.
        public static Icon AppIcon
        {
            get { return Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
        }

        public static Image Logo(int size)
        {
            using (Stream s = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png"))
            using (Image full = Image.FromStream(s))
            {
                Bitmap small = new Bitmap(size, size);
                using (Graphics g = Graphics.FromImage(small))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(full, 0, 0, size, size);
                }
                return small;
            }
        }

        public static GraphicsPath Round(RectangleF r, float radius)
        {
            float d = radius * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Smooth(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static void RoundCorners(Control c, int radius)
        {
            using (GraphicsPath p = Round(new RectangleF(0, 0, c.Width, c.Height), radius))
                c.Region = new Region(p);
        }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        static extern int SetWindowTheme(IntPtr window, string app, string ids);

        // Тёмная строка заголовка (Windows 10 и новее; на старых системах просто ничего не произойдёт).
        public static void DarkTitle(Form form)
        {
            form.HandleCreated += delegate
            {
                int on = 1;
                if (DwmSetWindowAttribute(form.Handle, 20, ref on, 4) != 0)
                    DwmSetWindowAttribute(form.Handle, 19, ref on, 4);
            };
        }

        public static void DarkScrollbar(Control c)
        {
            c.HandleCreated += delegate { SetWindowTheme(c.Handle, "DarkMode_Explorer", null); };
        }
    }

    // Скруглённая кнопка. Primary — главная (оранжевая), Active — выбранная.
    class FlatCard : Button
    {
        public bool Active, Primary;
        bool hover;

        public FlatCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent == null ? Theme.Back : Parent.BackColor);
            Theme.Smooth(g);
            bool lit = hover || (Focused && ShowFocusCues);
            Color fill = Primary ? (lit ? Theme.AccentHover : Theme.Accent) : (lit ? Theme.CardHover : Theme.Card);
            using (GraphicsPath path = Theme.Round(new RectangleF(1, 1, Width - 3, Height - 3), 9))
            {
                using (Brush b = new SolidBrush(fill)) g.FillPath(b, path);
                if (!Primary)
                    using (Pen p = new Pen(Active ? Theme.Accent : Theme.Line, Active ? 1.6f : 1f)) g.DrawPath(p, path);
            }
            Color text = Primary ? Color.FromArgb(24, 18, 8) : Active ? Theme.Accent : Enabled ? Theme.Text : Theme.Muted;
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    // Переключатель «вкл/выкл»: подпись слева, ползунок справа.
    class Switch : CheckBox
    {
        public Switch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            AutoSize = false;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent == null ? Theme.Back : Parent.BackColor);
            Theme.Smooth(g);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width - 52, Height),
                Focused && ShowFocusCues ? Theme.Accent : Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            float x = Width - 42, y = Height / 2f - 10;
            using (GraphicsPath pill = Theme.Round(new RectangleF(x, y, 38, 20), 10))
            using (Brush b = new SolidBrush(Checked ? Theme.Accent : Theme.Line))
                g.FillPath(b, pill);
            using (Brush b = new SolidBrush(Checked ? Color.White : Theme.Muted))
                g.FillEllipse(b, Checked ? x + 21 : x + 3, y + 3, 14, 14);
        }
    }

    // Карточка в галерее: картинка прицела, название, значки «изменить» и «удалить».
    class AimCard : Button
    {
        public const int CardWidth = 218, CardHeight = 150;
        static readonly Rectangle Picture = new Rectangle(7, 7, 204, 104);
        static readonly Rectangle EditZone = new Rectangle(CardWidth - 41, 13, 28, 28);
        static readonly Rectangle DeleteZone = new Rectangle(CardWidth - 74, 13, 28, 28);

        public string Preset;
        public string Title = "", Badge = "";
        public bool Active, Create;
        public bool Editable, Deletable;
        public Bitmap Thumbnail;
        public event EventHandler EditClicked, DeleteClicked;
        bool hover;
        Point mouse = new Point(-1, -1);

        public AimCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Size = new Size(CardWidth, CardHeight);
            Font = new Font("Segoe UI", 9f);
            Margin = new Padding(6, 5, 6, 5);
        }

        // Рисует миниатюру прицела по настройкам, из картинки или значок «вернуть стандартный».
        public void MakeThumbnail(AimSettings settings, string pictureFile)
        {
            Thumbnail = new Bitmap(Picture.Width, Picture.Height);
            using (Graphics g = Graphics.FromImage(Thumbnail))
            {
                Rectangle all = new Rectangle(0, 0, Picture.Width, Picture.Height);
                if (settings != null) { Reticle.DrawScene(g, settings, all, 0.9f, 1f, false, 2f); return; }
                if (pictureFile != null && File.Exists(pictureFile))
                {
                    using (Image img = Image.FromFile(pictureFile)) g.DrawImage(img, all);
                    return;
                }
                g.Clear(Color.FromArgb(34, 38, 47));
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                using (Font f = new Font("Segoe UI Symbol", 34f))
                using (StringFormat center = new StringFormat())
                using (Brush b = new SolidBrush(Theme.Muted))
                {
                    center.Alignment = center.LineAlignment = StringAlignment.Center;
                    g.DrawString("↺", f, b, all, center);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && Thumbnail != null) Thumbnail.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; mouse = new Point(-1, -1); Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { mouse = e.Location; base.OnMouseDown(e); }
        protected override void OnKeyDown(KeyEventArgs e) { mouse = new Point(-1, -1); base.OnKeyDown(e); }
        protected override void OnMouseMove(MouseEventArgs e) { mouse = e.Location; Invalidate(); base.OnMouseMove(e); }

        protected override void OnClick(EventArgs e)
        {
            Point at = mouse;
            mouse = new Point(-1, -1);
            if (Editable && EditZone.Contains(at)) { if (EditClicked != null) EditClicked(this, e); }
            else if (Deletable && DeleteZone.Contains(at)) { if (DeleteClicked != null) DeleteClicked(this, e); }
            else base.OnClick(e);
        }

        void RoundButton(Graphics g, string icon, Rectangle zone, Color over)
        {
            bool on = zone.Contains(mouse);
            using (Brush b = new SolidBrush(on ? over : Color.FromArgb(170, 12, 14, 18))) g.FillEllipse(b, zone);
            using (Font f = new Font("Segoe UI Symbol", 10.5f))
            using (StringFormat center = new StringFormat())
            using (Brush b = new SolidBrush(on ? Color.FromArgb(20, 16, 10) : Color.White))
            {
                center.Alignment = center.LineAlignment = StringAlignment.Center;
                g.DrawString(icon, f, b, new RectangleF(zone.X, zone.Y + 1, zone.Width, zone.Height), center);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent == null ? Theme.Back : Parent.BackColor);
            Theme.Smooth(g);
            bool lit = hover || (Focused && ShowFocusCues);
            using (GraphicsPath card = Theme.Round(new RectangleF(1, 1, Width - 3, Height - 3), 13))
            {
                using (Brush b = new SolidBrush(lit ? Theme.CardHover : Create ? Theme.Back : Theme.Card)) g.FillPath(b, card);
                using (Pen p = new Pen(Active ? Theme.Accent : Create ? Theme.Accent : lit ? Theme.Muted : Theme.Line, Active ? 2.2f : 1.2f))
                {
                    if (Create) p.DashPattern = new[] { 4f, 3f };
                    g.DrawPath(p, card);
                }
            }

            if (Create)
            {
                float cx = Width / 2f, cy = 62;
                using (Brush b = new SolidBrush(Theme.Accent)) g.FillEllipse(b, cx - 23, cy - 23, 46, 46);
                using (Pen p = new Pen(Color.FromArgb(24, 18, 8), 4f))
                {
                    p.StartCap = p.EndCap = LineCap.Round;
                    g.DrawLine(p, cx - 10, cy, cx + 10, cy);
                    g.DrawLine(p, cx, cy - 10, cx, cy + 10);
                }
                using (Font f = new Font("Segoe UI Semibold", 10f))
                    TextRenderer.DrawText(g, Title, f, new Rectangle(8, 100, Width - 16, 40), Theme.Text,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }

            if (Thumbnail != null)
                using (GraphicsPath frame = Theme.Round(Picture, 8))
                using (TextureBrush b = new TextureBrush(Thumbnail))
                {
                    b.TranslateTransform(Picture.X, Picture.Y);
                    g.FillPath(b, frame);
                }

            TextRenderer.DrawText(g, Title, Font, new Rectangle(10, 115, Width - 20, 28), Active ? Theme.Accent : Enabled ? Theme.Text : Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            if (Active)
                using (Font f = new Font("Segoe UI Semibold", 8.5f))
                {
                    int w = TextRenderer.MeasureText(Badge, f).Width + 10;
                    Rectangle pill = new Rectangle(13, 13, w, 21);
                    using (GraphicsPath p = Theme.Round(pill, 10))
                    using (Brush b = new SolidBrush(Theme.Accent))
                        g.FillPath(b, p);
                    TextRenderer.DrawText(g, Badge, f, pill, Color.FromArgb(24, 18, 8),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            if (Editable) RoundButton(g, "✎", EditZone, Theme.Accent);
            if (Deletable) RoundButton(g, "✕", DeleteZone, Theme.Danger);
        }
    }

    class Gallery : FlowLayoutPanel
    {
        public Gallery()
        {
            DoubleBuffered = true;
            AutoScroll = true;
            Theme.DarkScrollbar(this);
        }
    }

    class MainForm : Form
    {
        readonly Core core;
        readonly Label heading, about, section, steps, status, folder;
        readonly Gallery gallery = new Gallery();
        readonly List<AimCard> cards = new List<AimCard>();
        readonly List<FlatCard> languages = new List<FlatCard>();
        readonly FlatCard change = new FlatCard();
        AimCard create;
        string installed;           // "" — стандартный, null — не распознан

        public MainForm(Core c)
        {
            core = c;
            ClientSize = new Size(980, 666);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Back;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 10f);
            Icon = Theme.AppIcon;
            Theme.DarkTitle(this);

            PictureBox logo = new PictureBox();
            logo.SetBounds(24, 18, 52, 52);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.Image = Theme.Logo(104);

            heading = MakeLabel(88, 13, 640, 32, Theme.Text, new Font("Segoe UI Semibold", 16f));
            about = MakeLabel(91, 46, 660, 34, Theme.Muted, new Font("Segoe UI", 8.5f));

            string[] shortNames = { "RU", "UA", "EN" };
            for (int i = 0; i < shortNames.Length; i++)
            {
                int index = i;
                FlatCard b = new FlatCard();
                b.Text = shortNames[i];
                b.Font = new Font("Segoe UI Semibold", 9f);
                b.SetBounds(818 + i * 48, 28, 44, 30);
                b.Click += delegate { ChangeLanguage(index); };
                languages.Add(b);
                Controls.Add(b);
            }

            Panel top = MakeLine(24, 86);
            section = MakeLabel(24, 96, 380, 22, Theme.Text, new Font("Segoe UI Semibold", 10.5f));
            steps = MakeLabel(404, 98, 552, 20, Theme.Muted, new Font("Segoe UI", 9f));
            steps.TextAlign = ContentAlignment.TopRight;

            gallery.SetBounds(18, 122, 946, 480);

            Panel bottom = MakeLine(24, 606);
            status = MakeLabel(24, 615, 760, 22, Theme.Accent, new Font("Segoe UI Semibold", 10f));
            folder = MakeLabel(24, 639, 760, 20, Theme.Muted, new Font("Segoe UI", 8.5f));
            folder.AutoEllipsis = true;
            change.SetBounds(808, 618, 148, 36);
            change.Click += delegate { ChooseFolder(); };

            Controls.AddRange(new Control[] { logo, heading, about, top, section, steps, gallery, bottom, status, folder, change });
            BuildList();
            Refresh_();
            Shown += delegate
            {
                PrepareFiles();
                ScrollToInstalled();
            };
        }

        static Panel MakeLine(int x, int y)
        {
            Panel p = new Panel();
            p.SetBounds(x, y, 932, 1);
            p.BackColor = Theme.Line;
            return p;
        }

        // Копия оригиналов при первом запуске и сборка готовых наборов. false — работать пока не с чем.
        bool PrepareFiles()
        {
            if (core.GameDir == null) return false;
            bool changed = false;
            try
            {
                if (core.NeedOriginals)
                {
                    if (MessageBox.Show(this, L.T("firstCopy"), Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
                        return false;
                    core.CopyOriginals();
                    changed = true;
                }
            }
            catch (UnauthorizedAccessException) { Say(L.T("admin")); return false; }
            catch (Exception e) { Say(L.T("failed") + e.Message); return false; }

            try { core.EnsurePresets(); }
            catch (Exception e) { Say(string.Format(L.T("buildFailed"), e.Message)); }
            if (changed) Refresh_();
            return true;
        }

        static Label MakeLabel(int x, int y, int w, int h, Color color, Font font)
        {
            Label l = new Label();
            l.SetBounds(x, y, w, h);
            l.ForeColor = color;
            l.Font = font;
            l.BackColor = Color.Transparent;
            return l;
        }

        // Первая карточка — «создать свой», затем прицелы, в конце — стандартный.
        void BuildList()
        {
            create = new AimCard();
            create.Create = true;
            create.Click += delegate { OpenEditor(null); };
            gallery.Controls.Add(create);

            List<string> names = core.Presets();
            names.Add(null);
            foreach (string name in names)
            {
                string preset = name;
                AimCard b = new AimCard();
                b.Preset = preset;
                AimSettings a = preset == null ? null : core.Settings(preset);
                b.Editable = a != null;
                b.Deletable = preset != null && core.IsOwn(preset);
                b.MakeThumbnail(a, preset == null ? null : Path.Combine(core.PresetsDir, preset, "preview.png"));
                b.EditClicked += delegate { OpenEditor(preset); };
                b.DeleteClicked += delegate { Delete(preset); };
                b.Click += delegate { Install(preset); };
                cards.Add(b);
                gallery.Controls.Add(b);
            }
        }

        void ScrollToInstalled()
        {
            foreach (AimCard b in cards)
                if (b.Active) gallery.ScrollControlIntoView(b);
        }

        // preset == null — новый прицел, иначе редактируем выбранный.
        void OpenEditor(string preset)
        {
            if (core.NeedOriginals && !PrepareFiles()) return;
            string saved;
            bool install;
            string before = installed;
            using (EditorForm editor = new EditorForm(core, preset))
            {
                editor.ShowDialog(this);
                saved = editor.SavedName;
                install = editor.InstallRequested;
            }
            if (saved == null) return;
            Rebuild();
            foreach (AimCard b in cards)
                if (b.Preset == saved) gallery.ScrollControlIntoView(b);
            if (install && core.GameDir != null) Install(saved);
            else if (saved == before) status.Text = E.T("changed");
        }

        void Rebuild()
        {
            while (gallery.Controls.Count > 0) gallery.Controls[0].Dispose();
            cards.Clear();
            BuildList();
            Refresh_();
        }

        // Удалять можно только прицелы, созданные в редакторе.
        void Delete(string preset)
        {
            if (!core.IsOwn(preset)) return;
            if (MessageBox.Show(this, string.Format(E.T("delete"), preset), Text, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try { Directory.Delete(Path.Combine(core.PresetsDir, preset), true); }
            catch (Exception e) { Say(L.T("failed") + e.Message); }
            Rebuild();
        }

        void ChangeLanguage(int index)
        {
            L.Lang = index;
            Refresh_();
            try { core.SaveLanguage(L.Codes[L.Lang]); } catch (Exception e) { Say(L.T("saveFail") + e.Message); }
        }

        void Refresh_()
        {
            bool ok = core.GameDir != null;
            Text = L.T("title");
            heading.Text = L.T("heading");
            about.Text = L.T("about");
            section.Text = L.T("choose");
            steps.Text = L.T("steps");
            change.Text = L.T("folderButton");
            create.Title = E.T("open");
            create.Invalidate();
            folder.Text = ok ? L.T("game") + core.GameDir : L.T("noGame");
            for (int i = 0; i < languages.Count; i++) { languages[i].Active = i == L.Lang; languages[i].Invalidate(); }

            installed = ok ? core.Current() : null;
            foreach (AimCard b in cards)
            {
                b.Active = installed != null && installed == (b.Preset ?? "");
                b.Badge = "✓ " + L.T("badge");
                b.Title = L.Preset(b.Preset);
                b.Enabled = ok;
                b.Invalidate();
            }
            ScrollToInstalled();

            if (!ok) status.Text = L.T("noGame");
            else if (installed == null) status.Text = L.T("unknownSet");
            else status.Text = L.T("current") + L.Preset(installed == "" ? null : installed);
        }

        void ChooseFolder()
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                d.Description = L.T("pick");
                if (core.GameDir != null) d.SelectedPath = core.GameDir;
                if (d.ShowDialog(this) != DialogResult.OK) return;
                string dir = Core.NormalizeGameDir(d.SelectedPath);
                if (dir == null) { Say(L.T("notGame")); return; }
                core.GameDir = dir;
                try { core.SaveGameDir(); } catch (Exception e) { Say(L.T("saveFail") + e.Message); }
                PrepareFiles();
                Refresh_();
            }
        }

        void Say(string text) { MessageBox.Show(this, text, Text); }

        void Install(string preset)
        {
            try
            {
                if (Process.GetProcessesByName("wotblitz").Length > 0)
                {
                    Say(L.T("running"));
                    return;
                }
                if (core.NeedOriginals && !PrepareFiles()) return;
                core.EnsurePresets();
                List<string> unknown = core.UnknownFiles();
                if (unknown.Count > 0)
                {
                    DialogResult r = MessageBox.Show(this,
                        string.Format(L.T("updated"), unknown.Count),
                        Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                    if (r != DialogResult.Yes) return;
                    core.AdoptAsOriginals(unknown);
                }
                core.Apply(preset);
                Refresh_();
                status.Text = string.Format(L.T("done"), L.Preset(preset));
            }
            catch (UnauthorizedAccessException)
            {
                Say(L.T("admin"));
            }
            catch (Exception e)
            {
                Say(L.T("failed") + e.Message);
                Refresh_();
            }
        }
    }
}
