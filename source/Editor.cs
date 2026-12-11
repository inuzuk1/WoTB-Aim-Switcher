// Окно редактора: пользователь сам собирает прицел.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AimSwitcher
{
    // Тексты редактора: русский, украинский, английский.
    static class E
    {
        static readonly Dictionary<string, string[]> texts = new Dictionary<string, string[]>
        {
            { "open", new[] { "Создать свой прицел", "Створити свій приціл", "Create your own" } },
            { "title", new[] { "Редактор прицела", "Редактор прицілу", "Crosshair editor" } },
            { "template", new[] { "Начать с шаблона", "Почати з шаблону", "Start from a template" } },
            { "t_dot", new[] { "Зелёная точка", "Зелена крапка", "Green dot" } },
            { "t_a", new[] { "А-образный красный", "А-подібний червоний", "Red A-shaped" } },
            { "t_cross", new[] { "Крестик с точкой", "Хрестик із крапкою", "Cross with a dot" } },
            { "t_dots", new[] { "Белый крестик, круг точками", "Білий хрестик, коло крапками", "White cross, dotted circle" } },
            { "dot", new[] { "Точка в центре", "Крапка в центрі", "Center dot" } },
            { "cross", new[] { "Крестик", "Хрестик", "Cross" } },
            { "a", new[] { "А-образное перекрестие", "А-подібне перехрестя", "A-shaped reticle" } },
            { "aBar", new[] { "Перекладина, как у буквы А", "Перекладина, як у літери А", "Crossbar, like the letter A" } },
            { "gun", new[] { "Маркер орудия (куда смотрит ствол)", "Маркер гармати (куди дивиться ствол)", "Gun marker (where the barrel points)" } },
            { "circle", new[] { "Круг сведения", "Коло зведення", "Aiming circle" } },
            { "solid", new[] { "Сплошной", "Суцільне", "Solid" } },
            { "dashes", new[] { "Штрихами", "Штрихами", "Dashed" } },
            { "dots", new[] { "Точками", "Крапками", "Dotted" } },
            { "other", new[] { "Общее", "Загальне", "General" } },
            { "outline", new[] { "Чёрная обводка (чётче видно)", "Чорна обводка (краще видно)", "Black outline (easier to see)" } },
            { "size", new[] { "Размер", "Розмір", "Size" } },
            { "length", new[] { "Длина", "Довжина", "Length" } },
            { "gap", new[] { "Зазор", "Проміжок", "Gap" } },
            { "thick", new[] { "Толщина", "Товщина", "Thickness" } },
            { "height", new[] { "Высота", "Висота", "Height" } },
            { "width", new[] { "Ширина", "Ширина", "Width" } },
            { "color", new[] { "Цвет", "Колір", "Color" } },
            { "reloadColor", new[] { "Перезарядка", "Заряджання", "Reload" } },
            { "textColor", new[] { "Цифры", "Цифри", "Numbers" } },
            { "reloadPreview", new[] { "Показать перезарядку", "Показати перезаряджання", "Show reloading" } },
            { "note", new[] { "Примерный вид. В игре круг меняет размер при сведении.", "Приблизний вигляд. У грі коло змінює розмір під час зведення.", "Approximate look. In game the circle changes size while aiming." } },
            { "name", new[] { "Название:", "Назва:", "Name:" } },
            { "myAim", new[] { "Мой прицел", "Мій приціл", "My crosshair" } },
            { "save", new[] { "Сохранить", "Зберегти", "Save" } },
            { "install", new[] { "Сохранить и установить", "Зберегти та встановити", "Save and install" } },
            { "back", new[] { "← Назад", "← Назад", "← Back" } },
            { "delete", new[] { "Удалить прицел «{0}»?", "Видалити приціл «{0}»?", "Delete the crosshair \"{0}\"?" } },
            { "changed", new[] { "Прицел изменён. Нажми на него, чтобы обновить в игре.", "Приціл змінено. Натисни на нього, щоб оновити в грі.", "Crosshair changed. Click it to update the game." } },
            { "saved", new[] { "Сохранено в список прицелов.", "Збережено до списку прицілів.", "Saved to the crosshair list." } },
            { "badName", new[] { "Напиши название без символов \\ / : * ? \" < > |", "Напиши назву без символів \\ / : * ? \" < > |", "Enter a name without \\ / : * ? \" < > |" } },
            { "builtIn", new[] { "Это название занято готовым прицелом. Придумай другое.", "Ця назва зайнята готовим прицілом. Придумай іншу.", "A built-in crosshair already has this name. Pick another one." } },
            { "overwrite", new[] { "Прицел «{0}» уже есть. Заменить его?", "Приціл «{0}» вже є. Замінити його?", "\"{0}\" already exists. Replace it?" } },
        };

        public static string T(string key) { return texts[key][L.Lang]; }
    }

    class Slider : Control
    {
        public int Min, Max;
        int value;
        public string Title = "";
        public event EventHandler Changed;

        public Slider()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable, true);
            Size = new Size(368, 28);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        public int Value
        {
            get { return value; }
            set
            {
                int v = Math.Max(Min, Math.Min(Max, value));
                if (v == this.value) return;
                this.value = v;
                Invalidate();
                if (Changed != null) Changed(this, EventArgs.Empty);
            }
        }

        const int Left_ = 90, Right_ = 40;

        void FromMouse(int x) { Value = Min + (int)Math.Round((double)(x - Left_) / (Width - Left_ - Right_) * (Max - Min)); }
        protected override void OnMouseDown(MouseEventArgs e) { Focus(); FromMouse(e.X); base.OnMouseDown(e); }
        protected override void OnMouseMove(MouseEventArgs e) { if (e.Button == MouseButtons.Left) FromMouse(e.X); base.OnMouseMove(e); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Left || k == Keys.Right || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) Value = value - 1;
            if (e.KeyCode == Keys.Right) Value = value + 1;
            base.OnKeyDown(e);
        }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent == null ? Theme.Back : Parent.BackColor);
            Theme.Smooth(g);
            TextRenderer.DrawText(g, Title, Font, new Rectangle(0, 0, Left_ - 6, Height), Theme.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            int track = Width - Left_ - Right_;
            float x = Left_ + (float)(value - Min) / Math.Max(1, Max - Min) * track, y = Height / 2f;
            using (Pen p = new Pen(Theme.Line, 4)) g.DrawLine(p, Left_, y, Left_ + track, y);
            using (Pen p = new Pen(Theme.Accent, 4)) g.DrawLine(p, Left_, y, x, y);
            using (Brush b = new SolidBrush(Focused ? Theme.Accent : Theme.Text)) g.FillEllipse(b, x - 7, y - 7, 14, 14);
            TextRenderer.DrawText(g, value.ToString(), Font, new Rectangle(Width - Right_ + 8, 0, Right_ - 8, Height), Theme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }
    }

    // Готовые цвета в один щелчок + кнопка «любой цвет».
    class ColorRow : Control
    {
        static readonly string[] Swatches = { "#FF1E1E", "#FF8C1A", "#FFE62E", "#3CFF3C", "#2EE6FF", "#3C78FF", "#D65CFF", "#FFFFFF", "#000000" };
        static readonly int[] custom = new int[16];
        const int Left_ = 90, Cell = 25;
        public string Title = "";
        Color value = Color.White;
        public event EventHandler Changed;

        public ColorRow()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Size = new Size(368, 30);
            Cursor = Cursors.Hand;
        }

        public Color Value
        {
            get { return value; }
            set { this.value = value; Invalidate(); }
        }

        void Pick(Color c)
        {
            Value = c;
            if (Changed != null) Changed(this, EventArgs.Empty);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            int i = (e.X - Left_) / Cell;
            if (e.X >= Left_ && i < Swatches.Length) Pick(ColorTranslator.FromHtml(Swatches[i]));
            else if (e.X >= Left_ + Swatches.Length * Cell)
                using (ColorDialog d = new ColorDialog())
                {
                    d.FullOpen = true;
                    d.Color = value;
                    d.CustomColors = custom;
                    if (d.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        Array.Copy(d.CustomColors, custom, custom.Length);
                        Pick(d.Color);
                    }
                }
            base.OnMouseClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent == null ? Theme.Back : Parent.BackColor);
            Theme.Smooth(g);
            TextRenderer.DrawText(g, Title, Font, new Rectangle(0, 0, Left_ - 4, Height), Theme.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.WordBreak);
            for (int i = 0; i < Swatches.Length; i++)
            {
                Color c = ColorTranslator.FromHtml(Swatches[i]);
                Rectangle r = new Rectangle(Left_ + i * Cell + 2, 5, 19, 19);
                using (Brush b = new SolidBrush(c)) g.FillEllipse(b, r);
                using (Pen p = new Pen(Theme.Line)) g.DrawEllipse(p, r);
                if (c.ToArgb() == value.ToArgb())
                    using (Pen p = new Pen(Theme.Accent, 2)) g.DrawEllipse(p, Rectangle.Inflate(r, 2, 2));
            }
            // выбранный цвет + «…»
            Rectangle more = new Rectangle(Left_ + Swatches.Length * Cell + 4, 4, 38, 21);
            using (Brush b = new SolidBrush(value)) g.FillRectangle(b, more);
            using (Pen p = new Pen(Theme.Accent)) g.DrawRectangle(p, more);
            TextRenderer.DrawText(g, "…", Font, more, value.GetBrightness() > 0.5f ? Color.Black : Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    // Цвета выпадающего меню шаблонов.
    class DarkMenu : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground { get { return Theme.Card; } }
        public override Color MenuBorder { get { return Theme.Line; } }
        public override Color MenuItemBorder { get { return Theme.Accent; } }
        public override Color MenuItemSelected { get { return Theme.CardHover; } }
    }

    class ScenePanel : Control
    {
        public AimSettings Settings;
        public float Reload = 1f;

        public ScenePanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Reticle.DrawScene(e.Graphics, Settings, ClientRectangle, 3.4f, Reload);
        }
    }

    class EditorForm : Form
    {
        readonly Core core;
        AimSettings s;
        readonly FlowLayoutPanel options = new FlowLayoutPanel();
        readonly ScenePanel scene = new ScenePanel();
        readonly TextBox name = new TextBox();
        readonly Timer timer = new Timer();
        FlowLayoutPanel section;          // блок настроек, в который сейчас добавляются элементы
        bool filling;

        public string SavedName;          // имя сохранённого набора
        readonly string source;           // какой прицел редактируем (null — новый)
        readonly string editing;          // свой прицел, который можно перезаписать без вопроса
        public bool InstallRequested;

        static readonly string[,] templates = {
            { "t_dot", "" },
            { "t_a", "dot=0;a=1;aColor=#FF1E1E;aHeight=13;aWidth=20;aThick=2;gunColor=#FF1E1E;gunSize=3;circleColor=#FFFFFF" },
            { "t_cross", "cross=1;dotSize=3;crossLength=7;crossGap=5;crossThick=2" },
            { "t_dots", "dot=0;cross=1;crossColor=#FFFFFF;gunColor=#FFFFFF;circleStyle=2;circleThick=2;circleColor=#FFFFFF" },
        };

        public EditorForm(Core c, string startFrom)
        {
            core = c;
            source = startFrom;
            AimSettings loaded = startFrom == null ? null : core.Settings(startFrom);
            editing = startFrom != null && core.IsOwn(startFrom) ? startFrom : null;
            s = loaded ?? new AimSettings();

            Text = startFrom == null ? E.T("title") : E.T("title") + " — " + L.Preset(startFrom);
            Icon = Theme.AppIcon;
            ClientSize = new Size(980, 666);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Back;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 10f);
            Theme.DarkTitle(this);

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.ShowImageMargin = false;
            menu.BackColor = Theme.Card;
            menu.ForeColor = Theme.Text;
            menu.Renderer = new ToolStripProfessionalRenderer(new DarkMenu());
            for (int i = 0; i < templates.GetLength(0); i++)
            {
                int index = i;
                ToolStripItem item = menu.Items.Add(E.T(templates[i, 0]));
                item.Padding = new Padding(0, 4, 0, 4);
                item.Click += delegate
                {
                    s = new AimSettings().With(templates[index, 1]);
                    scene.Settings = s;
                    BuildOptions();
                    scene.Invalidate();
                };
            }
            FlatCard template = Button(E.T("template") + "  ▾", 20, 13, 392);
            template.Height = 34;
            template.Click += delegate { menu.Show(template, 0, template.Height + 2); };

            options.SetBounds(20, 56, 416, 544);
            options.FlowDirection = FlowDirection.TopDown;
            options.WrapContents = false;
            options.AutoScroll = true;
            Theme.DarkScrollbar(options);

            scene.SetBounds(452, 13, 508, 508);
            scene.Settings = s;
            Theme.RoundCorners(scene, 14);

            Switch reload = MakeSwitch(E.T("reloadPreview"), false);
            reload.SetBounds(452, 529, 250, 24);
            reload.CheckedChanged += delegate
            {
                scene.Reload = reload.Checked ? 0f : 1f;
                if (reload.Checked) timer.Start(); else timer.Stop();
                scene.Invalidate();
            };
            timer.Interval = 40;
            timer.Tick += delegate
            {
                scene.Reload += 0.012f;
                if (scene.Reload > 1.25f) scene.Reload = 0f;
                scene.Invalidate();
            };

            Label note = new Label();
            note.Text = E.T("note");
            note.SetBounds(452, 556, 508, 40);
            note.ForeColor = Theme.Muted;
            note.Font = new Font("Segoe UI", 8.5f);

            FlatCard back = Button(E.T("back"), 20, 614, 120);
            back.Click += delegate { Close(); };
            Label nameLabel = new Label();
            nameLabel.Text = E.T("name");
            nameLabel.SetBounds(160, 624, 90, 22);
            nameLabel.ForeColor = Theme.Muted;
            name.SetBounds(252, 620, 270, 28);
            name.BackColor = Theme.Card;
            name.ForeColor = Theme.Text;
            name.BorderStyle = BorderStyle.FixedSingle;
            name.MaxLength = 40;
            // Свой прицел сохраняется под тем же именем; готовый — копией, чтобы оригинал остался.
            if (editing != null) name.Text = editing;
            else if (startFrom != null) name.Text = FreeName(Regex.Replace(L.Preset(startFrom), @"^\d+\.\s*", ""), 2);
            else name.Text = FreeName(E.T("myAim"), 1);
            FlatCard save = Button(E.T("save"), 540, 614, 160);
            save.Click += delegate { if (Save()) MessageBox.Show(this, E.T("saved"), Text); };
            FlatCard install = Button(E.T("install"), 712, 614, 248);
            install.Primary = true;
            install.Font = new Font("Segoe UI Semibold", 10.5f);
            install.Click += delegate { if (Save()) { InstallRequested = true; Close(); } };

            Controls.AddRange(new Control[] { template, options, scene, reload, note, back, nameLabel, name, save, install });
            BuildOptions();
            FormClosed += delegate { timer.Dispose(); menu.Dispose(); };
        }

        string FreeName(string stem, int number)
        {
            if (stem.Length > 36) stem = stem.Substring(0, 36);
            while (Directory.Exists(Path.Combine(core.PresetsDir, stem + " " + number))) number++;
            return stem + " " + number;
        }

        static FlatCard Button(string text, int x, int y, int w)
        {
            FlatCard b = new FlatCard();
            b.Text = text;
            b.SetBounds(x, y, w, 40);
            return b;
        }

        static Switch MakeSwitch(string text, bool value)
        {
            Switch c = new Switch();
            c.Text = text;
            c.Checked = value;
            c.Size = new Size(368, 28);
            c.Margin = new Padding(0, 2, 0, 2);
            return c;
        }

        void Changed()
        {
            if (!filling) scene.Invalidate();
        }

        // Начинает новый блок настроек. Блок с выключателем сворачивается, когда выключен.
        void Header(string text, string toggle)
        {
            FlowLayoutPanel box = new FlowLayoutPanel();
            box.FlowDirection = FlowDirection.TopDown;
            box.WrapContents = false;
            box.AutoSize = true;
            box.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            box.MinimumSize = new Size(392, 0);
            box.MaximumSize = new Size(392, 0);
            box.Padding = new Padding(12, 8, 12, 8);
            box.Margin = new Padding(0, 0, 0, 8);
            box.BackColor = Theme.Card;
            box.SizeChanged += delegate { Theme.RoundCorners(box, 12); };
            options.Controls.Add(box);
            section = box;

            Font bold = new Font("Segoe UI Semibold", 10.5f);
            if (toggle == null)
            {
                Label l = new Label();
                l.Text = text;
                l.Font = bold;
                l.Size = new Size(368, 26);
                l.TextAlign = ContentAlignment.MiddleLeft;
                l.Margin = new Padding(0, 2, 0, 2);
                box.Controls.Add(l);
                return;
            }
            Switch c = MakeSwitch(text, s.On(toggle));
            c.Font = bold;
            c.CheckedChanged += delegate
            {
                s.Set(toggle, c.Checked ? 1 : 0);
                ShowSection(box, c.Checked);
                Changed();
            };
            box.Controls.Add(c);
        }

        static void ShowSection(Control box, bool open)
        {
            for (int i = 1; i < box.Controls.Count; i++) box.Controls[i].Visible = open;
        }

        void AddSlider(string title, string key, int min, int max)
        {
            Slider t = new Slider();
            t.Title = E.T(title);
            t.Min = min;
            t.Max = max;
            t.Value = s.Num(key);
            t.Margin = new Padding(0);
            t.Changed += delegate { s.Set(key, t.Value); Changed(); };
            section.Controls.Add(t);
        }

        void AddColor(string title, string key)
        {
            ColorRow r = new ColorRow();
            r.Title = E.T(title);
            r.Value = s.Col(key);
            r.Margin = new Padding(0, 2, 0, 0);
            r.Changed += delegate { s.Set(key, r.Value); Changed(); };
            section.Controls.Add(r);
        }

        void BuildOptions()
        {
            filling = true;
            options.SuspendLayout();
            while (options.Controls.Count > 0) options.Controls[0].Dispose();

            Header(E.T("dot"), "dot");
            AddSlider("size", "dotSize", 1, 12);
            AddColor("color", "dotColor");

            Header(E.T("cross"), "cross");
            AddSlider("length", "crossLength", 2, 20);
            AddSlider("gap", "crossGap", 0, 8);
            AddSlider("thick", "crossThick", 1, 5);
            AddColor("color", "crossColor");

            Header(E.T("a"), "a");
            AddSlider("height", "aHeight", 6, 22);
            AddSlider("width", "aWidth", 8, 44);
            AddSlider("thick", "aThick", 1, 5);
            Switch bar = MakeSwitch(E.T("aBar"), s.On("aBar"));
            bar.CheckedChanged += delegate { s.Set("aBar", bar.Checked ? 1 : 0); Changed(); };
            section.Controls.Add(bar);
            AddColor("color", "aColor");

            Header(E.T("circle"), null);
            FlowLayoutPanel styles = new FlowLayoutPanel();
            styles.Size = new Size(368, 40);
            styles.Margin = new Padding(0, 2, 0, 0);
            string[] keys = { "solid", "dashes", "dots" };
            List<FlatCard> buttons = new List<FlatCard>();
            for (int i = 0; i < keys.Length; i++)
            {
                int index = i;
                FlatCard b = new FlatCard();
                b.Text = E.T(keys[i]);
                b.Size = new Size(116, 34);
                b.Margin = new Padding(0, 0, 6, 0);
                b.Active = s.Num("circleStyle") == i;
                b.Click += delegate
                {
                    s.Set("circleStyle", index);
                    for (int k = 0; k < buttons.Count; k++) { buttons[k].Active = k == index; buttons[k].Invalidate(); }
                    Changed();
                };
                buttons.Add(b);
                styles.Controls.Add(b);
            }
            section.Controls.Add(styles);
            AddSlider("thick", "circleThick", 1, 5);
            AddColor("color", "circleColor");
            AddColor("reloadColor", "reloadColor");

            Header(E.T("gun"), "gun");
            AddSlider("size", "gunSize", 2, 10);
            AddColor("color", "gunColor");

            Header(E.T("other"), null);
            Switch outline = MakeSwitch(E.T("outline"), s.On("outline"));
            outline.CheckedChanged += delegate { s.Set("outline", outline.Checked ? 1 : 0); Changed(); };
            section.Controls.Add(outline);
            AddColor("textColor", "textColor");

            // Сворачиваем выключенные блоки.
            foreach (Control box in options.Controls)
            {
                Switch head = box.Controls[0] as Switch;
                if (head != null) ShowSection(box, head.Checked);
            }
            options.ResumeLayout();
            filling = false;
        }

        bool Save()
        {
            string n = name.Text.Trim().TrimEnd('.');
            if (n.Length == 0 || n.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show(this, E.T("badName"), Text);
                return false;
            }
            string dir = Path.Combine(core.PresetsDir, n);
            if (Directory.Exists(dir))
            {
                // Готовые наборы (без aim.txt) не перезаписываем.
                if (!File.Exists(Path.Combine(dir, "aim.txt")))
                {
                    MessageBox.Show(this, E.T("builtIn"), Text);
                    return false;
                }
                if (n != SavedName && n != editing && MessageBox.Show(this, string.Format(E.T("overwrite"), n), Text, MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return false;
            }
            try
            {
                Reticle.Build(s, dir, core.Root);
                // У некоторых готовых наборов есть свой цвет снарядов в барабане — переносим его в копию.
                if (source != null && source != n)
                {
                    string shells = Path.Combine("Data", "UI", "Screens", "Battle", "Styles", "ShellStyles.yaml.dvpl");
                    string from = Path.Combine(core.PresetsDir, source, shells);
                    if (File.Exists(from))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(dir, shells)));
                        File.Copy(from, Path.Combine(dir, shells), true);
                    }
                }
                SavedName = n;
                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show(this, L.T("failed") + e.Message, Text);
                return false;
            }
        }
    }
}
