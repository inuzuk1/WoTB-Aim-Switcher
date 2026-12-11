// Рисование прицела по настройкам и сборка файлов игры (WebP + DVPL + YAML).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace AimSwitcher
{
    // Все размеры — в «точках» интерфейса игры.
    class AimSettings
    {
        public const int Solid = 0, Dashes = 1, Dots = 2;

        readonly Dictionary<string, string> v = new Dictionary<string, string>
        {
            { "dot", "1" }, { "dotSize", "4" }, { "dotColor", "#3CFF3C" },
            { "cross", "0" }, { "crossLength", "7" }, { "crossGap", "4" }, { "crossThick", "2" }, { "crossColor", "#3CFF3C" },
            { "a", "0" }, { "aHeight", "13" }, { "aWidth", "20" }, { "aThick", "2" }, { "aBar", "0" }, { "aColor", "#FF1E1E" },
            { "outline", "1" },
            { "gun", "1" }, { "gunSize", "4" }, { "gunColor", "#3CFF3C" },
            { "circleStyle", "0" }, { "circleThick", "2" }, { "circleColor", "#28FF28" }, { "reloadColor", "#FF2323" },
            { "textColor", "#FFFFFF" },
            { "shellColor", "" },   // цвет снарядов в барабане; пусто — как в игре
        };

        public bool Has(string key) { return v[key].Length > 0; }

        public int Num(string key)
        {
            int n;
            return int.TryParse(v[key], out n) ? n : 0;
        }
        public void Set(string key, int value) { v[key] = value.ToString(CultureInfo.InvariantCulture); }
        public bool On(string key) { return Num(key) != 0; }

        public Color Col(string key)
        {
            try { return ColorTranslator.FromHtml(v[key]); }
            catch (Exception) { return Color.White; }
        }
        public void Set(string key, Color c) { v[key] = string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B); }

        public AimSettings With(string pairs)
        {
            foreach (string pair in pairs.Split(';'))
            {
                string[] p = pair.Split('=');
                if (p.Length == 2 && v.ContainsKey(p[0].Trim())) v[p[0].Trim()] = p[1].Trim();
            }
            return this;
        }

        public void Save(string file)
        {
            StringBuilder b = new StringBuilder();
            foreach (KeyValuePair<string, string> kv in v) b.Append(kv.Key + "=" + kv.Value + "\r\n");
            File.WriteAllText(file, b.ToString(), Encoding.UTF8);
        }

        public static AimSettings Load(string file)
        {
            AimSettings s = new AimSettings();
            foreach (string line in File.ReadAllLines(file, Encoding.UTF8)) s.With(line);
            return s;
        }
    }

    static class Reticle
    {
        const float OutlineWidth = 0.8f;
        static readonly Color OutlineColor = Color.FromArgb(185, 0, 0, 0);

        // ---------- рисование (центр прицела в точке 0,0) ----------

        static GraphicsPath Circle(float diameter)
        {
            GraphicsPath p = new GraphicsPath();
            p.AddEllipse(-diameter / 2, -diameter / 2, diameter, diameter);
            return p;
        }

        // Каждая фигура сначала получает обводку, потом заливку.
        static void Paint(Graphics g, List<GraphicsPath> shapes, List<Color> colors, bool outline)
        {
            if (outline)
                using (Pen pen = new Pen(OutlineColor, OutlineWidth * 2))
                {
                    pen.LineJoin = LineJoin.Round;
                    foreach (GraphicsPath p in shapes) g.DrawPath(pen, p);
                }
            for (int i = 0; i < shapes.Count; i++)
            {
                using (Brush b = new SolidBrush(colors[i])) g.FillPath(b, shapes[i]);
                shapes[i].Dispose();
            }
        }

        // Крестик, А-образный прицел и центральная точка.
        public static void DrawSight(Graphics g, AimSettings s)
        {
            List<GraphicsPath> shapes = new List<GraphicsPath>();
            List<Color> colors = new List<Color>();
            if (s.On("cross"))
            {
                float len = s.Num("crossLength"), gap = s.Num("crossGap"), t = s.Num("crossThick");
                RectangleF[] arms = {
                    new RectangleF(-t / 2, -gap - len, t, len), new RectangleF(-t / 2, gap, t, len),
                    new RectangleF(-gap - len, -t / 2, len, t), new RectangleF(gap, -t / 2, len, t) };
                foreach (RectangleF r in arms)
                {
                    GraphicsPath p = new GraphicsPath();
                    p.AddRectangle(r);
                    shapes.Add(p);
                    colors.Add(s.Col("crossColor"));
                }
            }
            if (s.On("a"))
            {
                float h = s.Num("aHeight"), half = s.Num("aWidth") / 2f, t = s.Num("aThick");
                using (Pen pen = new Pen(Color.Black, t))
                {
                    pen.LineJoin = LineJoin.Miter;
                    GraphicsPath legs = new GraphicsPath(FillMode.Winding);
                    legs.AddLines(new[] { new PointF(-half, h), new PointF(0, 0), new PointF(half, h) });
                    legs.Widen(pen);
                    legs.FillMode = FillMode.Winding;
                    shapes.Add(legs);
                    colors.Add(s.Col("aColor"));
                    if (s.On("aBar"))
                    {
                        float y = h * 0.65f, x = half * 0.65f;
                        GraphicsPath bar = new GraphicsPath();
                        bar.AddRectangle(new RectangleF(-x, y - t / 2, x * 2, t));
                        shapes.Add(bar);
                        colors.Add(s.Col("aColor"));
                    }
                }
            }
            Paint(g, shapes, colors, s.On("outline"));
            if (s.On("dot"))
                Paint(g, new List<GraphicsPath> { Circle(s.Num("dotSize")) }, new List<Color> { s.Col("dotColor") }, s.On("outline"));
        }

        // Маркер орудия: точка там, куда сейчас смотрит ствол.
        public static void DrawGun(Graphics g, AimSettings s)
        {
            if (!s.On("gun")) return;
            Paint(g, new List<GraphicsPath> { Circle(s.Num("gunSize")) }, new List<Color> { s.Col("gunColor") }, s.On("outline"));
        }

        // Размер одной «ячейки» круга сведения: игра расставляет их по кругу.
        public static Size SpreadCell(AimSettings s)
        {
            int t = s.Num("circleThick");
            switch (s.Num("circleStyle"))
            {
                case AimSettings.Dots: return new Size(t + 3, t + 3);
                case AimSettings.Dashes: return new Size(7, t + 1);
                default: return new Size(12, t + 1);
            }
        }

        public static void DrawSpreadElement(Graphics g, AimSettings s, Color color)
        {
            Size cell = SpreadCell(s);
            int t = s.Num("circleThick");
            using (Brush b = new SolidBrush(color))
            {
                if (s.Num("circleStyle") == AimSettings.Dots)
                {
                    float d = t + 2;
                    g.FillEllipse(b, -d / 2, -d / 2, d, d);
                    return;
                }
                float thick = Math.Max(1f, t * 0.8f), w = cell.Width - 0.6f;
                using (GraphicsPath p = Theme.Round(new RectangleF(-w / 2, -thick / 2, w, thick), thick / 2 - 0.01f))
                    g.FillPath(b, p);
            }
        }

        // Картинка для окна программы. reload — доля перезарядки 0..1.
        public static void DrawScene(Graphics g, AimSettings s, Rectangle area, float scale, float reload, bool numbers = true, float zoom = 1f)
        {
            GraphicsState state = g.Save();
            g.SetClip(area);
            using (LinearGradientBrush sky = new LinearGradientBrush(area, Color.FromArgb(120, 140, 160), Color.FromArgb(62, 74, 48), LinearGradientMode.Vertical))
                g.FillRectangle(sky, area);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TranslateTransform(area.X + area.Width / 2f, area.Y + area.Height / 2f);
            g.ScaleTransform(scale, scale);

            const float radius = 52;
            int count = s.Num("circleStyle") == AimSettings.Solid ? 36 : s.Num("circleStyle") == AimSettings.Dashes ? 36 : 40;
            for (int i = 0; i < count; i++)
            {
                GraphicsState one = g.Save();
                float angle = 360f * i / count;
                g.RotateTransform(angle);
                g.TranslateTransform(0, -radius);
                DrawSpreadElement(g, s, s.Col((float)i / count < reload ? "circleColor" : "reloadColor"));
                g.Restore(one);
            }
            // zoom увеличивает центр прицела, чтобы он читался на маленькой картинке.
            GraphicsState middle = g.Save();
            g.ScaleTransform(zoom, zoom);
            DrawSight(g, s);
            DrawGun(g, s);
            g.Restore(middle);

            if (!numbers) { g.Restore(state); return; }
            using (Font f = new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point))
            using (StringFormat center = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                using (Brush shadow = new SolidBrush(Color.Black))
                using (Brush time = new SolidBrush(s.Col(reload < 1 ? "reloadColor" : "textColor")))
                using (Brush distance = new SolidBrush(s.Col("textColor")))
                {
                    DrawNumber(g, "4.2", f, time, shadow, -30, 26, center);
                    DrawNumber(g, "215 m", f, distance, shadow, 30, 26, center);
                }
            }
            g.Restore(state);
        }

        static void DrawNumber(Graphics g, string text, Font f, Brush color, Brush shadow, float x, float y, StringFormat sf)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(x, y);
            g.ScaleTransform(0.55f, 0.55f);
            g.DrawString(text, f, shadow, 0.7f, 0.7f, sf);
            g.DrawString(text, f, color, 0, 0, sf);
            g.Restore(state);
        }

        // ---------- растр с чёткими краями: рисуем в 8 раз крупнее и усредняем ----------

        delegate void Painter(Graphics g);

        static Bitmap Rasterize(int width, int height, int scale, float centerX, float centerY, Painter paint)
        {
            const int ss = 8;
            int w = width * scale, h = height * scale;
            using (Bitmap big = new Bitmap(w * ss, h * ss, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(big))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.ScaleTransform(scale * ss, scale * ss);
                    g.TranslateTransform(centerX, centerY);
                    paint(g);
                }
                int[] src = new int[big.Width * big.Height];
                BitmapData d = big.LockBits(new Rectangle(0, 0, big.Width, big.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
                Marshal.Copy(d.Scan0, src, 0, src.Length);
                big.UnlockBits(d);

                int[] dst = new int[w * h];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        int a = 0, r = 0, gr = 0, b = 0;
                        for (int j = 0; j < ss; j++)
                            for (int i = 0; i < ss; i++)
                            {
                                int p = src[(y * ss + j) * big.Width + x * ss + i];
                                a += (p >> 24) & 255; r += (p >> 16) & 255; gr += (p >> 8) & 255; b += p & 255;
                            }
                        if (a == 0) continue;
                        // цвета умножены на прозрачность — возвращаем обычные
                        r = Math.Min(255, (r * 255 + a / 2) / a);
                        gr = Math.Min(255, (gr * 255 + a / 2) / a);
                        b = Math.Min(255, (b * 255 + a / 2) / a);
                        a = (a + ss * ss / 2) / (ss * ss);
                        dst[y * w + x] = (a << 24) | (r << 16) | (gr << 8) | b;
                    }
                Bitmap result = new Bitmap(w, h, PixelFormat.Format32bppArgb);
                BitmapData o = result.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                Marshal.Copy(dst, 0, o.Scan0, dst.Length);
                result.UnlockBits(o);
                return result;
            }
        }

        // Сторона квадрата вокруг прицела. Не больше 60: такова высота прицела в снайперском режиме.
        static int SightBox(AimSettings s)
        {
            float e = 5;
            if (s.On("dot")) e = Math.Max(e, s.Num("dotSize") / 2f);
            if (s.On("cross")) e = Math.Max(e, s.Num("crossGap") + s.Num("crossLength"));
            if (s.On("a")) e = Math.Max(e, Math.Max(s.Num("aHeight"), s.Num("aWidth") / 2f) + s.Num("aThick"));
            return Math.Min(60, 2 * (int)Math.Ceiling(e + 2));
        }

        // ---------- сборка набора файлов ----------

        // Берёт оригинальный файл игры, меняет в нём один фрагмент и сохраняет в набор.
        static void Patch(string rootDir, string data, string rel, string old, string replacement)
        {
            string text = Encoding.UTF8.GetString(Dvpl.Read(Path.Combine(rootDir, "Originals", "Data", rel)));
            string nl = text.Contains("\r\n") ? "\r\n" : "\n";
            text = text.Replace("\r\n", "\n");
            if (!text.Contains(old)) throw new Exception(Path.GetFileName(rel) + ": " + L.T("unknownLayout"));
            string target = Path.Combine(data, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            Dvpl.Write(target, Encoding.UTF8.GetBytes(text.Replace(old, replacement).Replace("\n", nl)));
        }

        // own = true — прицел пользователя (настройки в aim.txt), false — готовый набор из base.txt.
        public static void Build(AimSettings s, string presetDir, string rootDir, bool own = true)
        {
            string data = Path.Combine(presetDir, "Data");
            string aim = Path.Combine(data, "Gfx", "Battle", "HUD", "aim");
            string ui = Path.Combine("UI", "Screens", "Battle", "Aims");
            Directory.CreateDirectory(aim);
            Directory.CreateDirectory(Path.Combine(data, ui));

            // Маркер орудия центрируется по своей середине.
            const string pivot = "        size: [23.000000, 19.000000]\n        pivot: [0.500000, {0}]";
            Patch(rootDir, data, Path.Combine(ui, "AimDefault.yaml.dvpl"),
                string.Format(pivot, "0.000000"), string.Format(pivot, "0.500000"));
            // Снайперский прицел — без полупрозрачности.
            const string alpha = "aim_camera-marker_snipe.psd\"\n        atlasImage-color: [1.000000, 1.000000, 1.000000, {0}]";
            Patch(rootDir, data, Path.Combine(ui, "AimDefault.style.yaml.dvpl"),
                string.Format(alpha, "0.588235"), string.Format(alpha, "1.000000"));

            Size cell = SpreadCell(s);
            const string size = "            horizontalValue: {0}.000000\n            verticalPolicy: \"FixedSize\"\n            verticalValue: {1}.000000";
            Patch(rootDir, data, Path.Combine(ui, "AimSpread.yaml.dvpl"),
                string.Format(size, 6, 6), string.Format(size, cell.Width, cell.Height));

            if (s.Has("shellColor"))
            {
                Color c = s.Col("shellColor");
                Patch(rootDir, data, Path.Combine("UI", "Screens", "Battle", "Styles", "ShellStyles.yaml.dvpl"),
                    "atlasImage-color: [0.513726, 0.733333, 0.223529, 1.000000]",
                    string.Format(CultureInfo.InvariantCulture, "atlasImage-color: [{0:F6}, {1:F6}, {2:F6}, 1.000000]", c.R / 255.0, c.G / 255.0, c.B / 255.0));
            }

            StringBuilder style = new StringBuilder("Header:\n    version: 159\nStyleSheets:\n");
            Rule(style, ".cont.loaded ?", s.Col("textColor"));
            Rule(style, ".cont.rangefinder ?", s.Col("textColor"));
            Rule(style, ".cont.loading ?", s.Col("reloadColor"));
            Rule(style, ".cont.over ?", Color.FromArgb(153, 153, 153));
            Dvpl.Write(Path.Combine(data, ui, "AimCont.style.yaml.dvpl"), Encoding.UTF8.GetBytes(style.ToString().Replace("\n", "\r\n")));

            for (int scale = 1; scale <= 2; scale++)
            {
                string suffix = scale == 2 ? "@2x" : "";
                int box = SightBox(s);

                // Прицел в центре экрана: обычный (220x220) и снайперский (220x60). Два кадра: свободно / на враге.
                using (Bitmap sight = Rasterize(box, box, scale, box / 2f, box / 2f, delegate(Graphics g) { DrawSight(g, s); }))
                using (Bitmap tex = new Bitmap(128 * scale, 64 * scale, PixelFormat.Format32bppArgb))
                {
                    Place(tex, sight, 0, 0);
                    Place(tex, sight, (box + 1) * scale, 0);
                    foreach (string[] kind in new[] { new[] { "aim_camera-marker", "220" }, new[] { "aim_camera-marker_snipe", "60" } })
                    {
                        int height = int.Parse(kind[1]);
                        int ox = (220 - box) / 2 * scale, oy = (height - box) / 2 * scale, b = box * scale;
                        string frames = string.Format("1\n\n{0} {1}\n2\n0 0 {2} {2} {3} {4} 0 frame0\n{5} 0 {2} {2} {3} {4} 0 frame1\n",
                            220 * scale, height * scale, b, ox, oy, (box + 1) * scale);
                        WebP.Write(Path.Combine(aim, kind[0] + suffix + ".packed.webp.dvpl"), tex, frames);
                    }
                }

                // Маркер орудия 23x19.
                using (Bitmap gun = Rasterize(23, 19, scale, 11.5f, 9.5f, delegate(Graphics g) { DrawGun(g, s); }))
                using (Bitmap tex = new Bitmap(64 * scale, 32 * scale, PixelFormat.Format32bppArgb))
                {
                    int w = 23 * scale, h = 19 * scale;
                    Place(tex, gun, 0, 0);
                    Place(tex, gun, w + scale, 0);
                    string frames = string.Format("1\n\n{0} {1}\n2\n0 0 {0} {1} 0 0 0 frame0\n{2} 0 {0} {1} 0 0 0 frame1\n", w, h, w + scale);
                    WebP.Write(Path.Combine(aim, "aim_gun-marker" + suffix + ".packed.webp.dvpl"), tex, frames);
                }

                // Круг сведения: кадр 0 — обычный, 1 — ещё перезаряжается, 2 — уже заряжено, 3 — заряжено полностью.
                int texH = 16;
                while (texH < 4 * (cell.Height + 1)) texH *= 2;
                using (Bitmap tex = new Bitmap(16 * scale, texH * scale, PixelFormat.Format32bppArgb))
                {
                    StringBuilder frames = new StringBuilder(string.Format("1\n\n{0} {1}\n4\n", cell.Width * scale, cell.Height * scale));
                    for (int i = 0; i < 4; i++)
                    {
                        Color color = s.Col(i == 1 ? "reloadColor" : "circleColor");
                        int y = i * (cell.Height + 1) * scale;
                        using (Bitmap part = Rasterize(cell.Width, cell.Height, scale, cell.Width / 2f, cell.Height / 2f,
                            delegate(Graphics g) { DrawSpreadElement(g, s, color); }))
                            Place(tex, part, 0, y);
                        frames.Append(string.Format("0 {0} {1} {2} 0 0 0 frame{3}\n", y, cell.Width * scale, cell.Height * scale, i));
                    }
                    WebP.Write(Path.Combine(aim, "GunSpread" + suffix + ".packed.webp.dvpl"), tex, frames.ToString());
                }
            }

            string picture = Path.Combine(presetDir, "preview.png");
            if (own || !File.Exists(picture))
                using (Bitmap preview = new Bitmap(520, 340))
                {
                    using (Graphics g = Graphics.FromImage(preview)) DrawScene(g, s, new Rectangle(0, 0, 520, 340), 2.8f, 0.7f);
                    preview.Save(picture, ImageFormat.Png);
                }
            if (own) s.Save(Path.Combine(presetDir, "aim.txt"));
        }

        static void Rule(StringBuilder b, string selector, Color c)
        {
            b.Append("-   selectors:\n    - \"" + selector + "\"\n    properties:\n");
            b.Append(string.Format(CultureInfo.InvariantCulture, "        atlasText-color: [{0:F6}, {1:F6}, {2:F6}, 1.000000]\n", c.R / 255.0, c.G / 255.0, c.B / 255.0));
            b.Append("        atlasText-shadowOffset: [1.000000, 1.000000]\n        atlasText-shadowColor: [0.000000, 0.000000, 0.000000, 1.000000]\n");
        }

        // Копирует пиксели без смешивания.
        static void Place(Bitmap target, Bitmap part, int left, int top)
        {
            for (int y = 0; y < part.Height && top + y < target.Height; y++)
                for (int x = 0; x < part.Width && left + x < target.Width; x++)
                    target.SetPixel(left + x, top + y, part.GetPixel(x, y));
        }
    }

    // Контейнер .dvpl: данные + 20 байт хвоста (размер, сжатый размер, CRC32, тип сжатия, "DVPL").
    static class Dvpl
    {
        public static void Write(string file, byte[] data)
        {
            using (BinaryWriter w = new BinaryWriter(File.Create(file)))
            {
                w.Write(data);
                w.Write((uint)data.Length);
                w.Write((uint)data.Length);
                w.Write(Crc32(data));
                w.Write(0u); // без сжатия
                w.Write(Encoding.ASCII.GetBytes("DVPL"));
            }
        }

        public static byte[] Read(string file)
        {
            byte[] all = File.ReadAllBytes(file);
            int tail = all.Length - 20;
            if (tail < 0 || Encoding.ASCII.GetString(all, all.Length - 4, 4) != "DVPL") throw new Exception("Not a DVPL file: " + file);
            int size = BitConverter.ToInt32(all, tail);
            int packed = BitConverter.ToInt32(all, tail + 4);
            int type = BitConverter.ToInt32(all, tail + 12);
            byte[] result = new byte[size];
            if (type == 0) { Array.Copy(all, result, size); return result; }
            // LZ4
            int i = 0, o = 0;
            while (i < packed)
            {
                int token = all[i++];
                int literals = token >> 4;
                if (literals == 15) { int n; do { n = all[i++]; literals += n; } while (n == 255); }
                Array.Copy(all, i, result, o, literals);
                i += literals; o += literals;
                if (i >= packed) break;
                int offset = all[i] | (all[i + 1] << 8);
                i += 2;
                int match = token & 15;
                if (match == 15) { int n; do { n = all[i++]; match += n; } while (n == 255); }
                match += 4;
                for (int k = 0; k < match; k++, o++) result[o] = result[o - offset];
            }
            if (o != size) throw new Exception("Damaged DVPL file: " + file);
            return result;
        }

        static uint Crc32(byte[] data)
        {
            uint crc = 0xFFFFFFFF;
            foreach (byte b in data)
            {
                crc ^= b;
                for (int i = 0; i < 8; i++) crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320 : crc >> 1;
            }
            return ~crc;
        }
    }

    // WebP без потерь (VP8L) в самом простом виде: каждый канал пикселя — ровно 8 бит.
    // Плюс блок "extr" с координатами кадров, который читает движок игры.
    static class WebP
    {
        class Bits
        {
            public readonly MemoryStream Out = new MemoryStream();
            uint buffer;
            int count;
            public void Put(uint value, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    buffer |= ((value >> i) & 1) << count;
                    if (++count == 8) { Out.WriteByte((byte)buffer); buffer = 0; count = 0; }
                }
            }
            public void Flush() { if (count > 0) Out.WriteByte((byte)buffer); buffer = 0; count = 0; }
        }

        // Таблица кодов, где у символов 0..255 длина 8, у остальных 0.
        static void FlatCode(Bits b, int alphabet)
        {
            int[] order = { 17, 18, 0, 1, 2, 3, 4, 5, 16, 6, 7, 8 };
            b.Put(0, 1);                    // обычная таблица
            b.Put((uint)(order.Length - 4), 4);
            foreach (int symbol in order) b.Put(symbol == 0 || symbol == 8 ? 1u : 0u, 3);
            b.Put(0, 1);                    // длины заданы для всего алфавита
            for (int i = 0; i < alphabet; i++) b.Put(i < 256 ? 1u : 0u, 1);
        }

        static uint Reverse(int value)
        {
            uint r = 0;
            for (int i = 0; i < 8; i++) r |= (uint)((value >> i) & 1) << (7 - i);
            return r;
        }

        static byte[] Encode(Bitmap img)
        {
            Bits b = new Bits();
            b.Put(0x2F, 8);
            b.Put((uint)(img.Width - 1), 14);
            b.Put((uint)(img.Height - 1), 14);
            b.Put(1, 1);                    // есть прозрачность
            b.Put(0, 3);                    // версия
            b.Put(0, 1);                    // без преобразований
            b.Put(0, 1);                    // без кэша цветов
            b.Put(0, 1);                    // одна группа таблиц
            FlatCode(b, 280);               // зелёный
            FlatCode(b, 256);               // красный
            FlatCode(b, 256);               // синий
            FlatCode(b, 256);               // прозрачность
            b.Put(1, 1); b.Put(0, 1); b.Put(0, 1); b.Put(0, 1); // расстояния не используются
            for (int y = 0; y < img.Height; y++)
                for (int x = 0; x < img.Width; x++)
                {
                    Color c = img.GetPixel(x, y);
                    b.Put(Reverse(c.G), 8);
                    b.Put(Reverse(c.R), 8);
                    b.Put(Reverse(c.B), 8);
                    b.Put(Reverse(c.A), 8);
                }
            b.Flush();
            return b.Out.ToArray();
        }

        static void Chunk(BinaryWriter w, string id, byte[] data)
        {
            w.Write(Encoding.ASCII.GetBytes(id));
            w.Write((uint)data.Length);
            w.Write(data);
            if ((data.Length & 1) == 1) w.Write((byte)0);
        }

        public static void Write(string file, Bitmap img, string frames)
        {
            MemoryStream body = new MemoryStream();
            BinaryWriter w = new BinaryWriter(body);
            w.Write(Encoding.ASCII.GetBytes("WEBP"));
            int wm = img.Width - 1, hm = img.Height - 1;
            Chunk(w, "VP8X", new byte[] { 0x10, 0, 0, 0, (byte)wm, (byte)(wm >> 8), (byte)(wm >> 16), (byte)hm, (byte)(hm >> 8), (byte)(hm >> 16) });
            Chunk(w, "VP8L", Encode(img));
            Chunk(w, "extr", Encoding.ASCII.GetBytes(frames));
            w.Flush();

            MemoryStream riff = new MemoryStream();
            BinaryWriter r = new BinaryWriter(riff);
            r.Write(Encoding.ASCII.GetBytes("RIFF"));
            r.Write((uint)body.Length);
            r.Write(body.ToArray());
            r.Flush();
            Dvpl.Write(file, riff.ToArray());
        }
    }
}
