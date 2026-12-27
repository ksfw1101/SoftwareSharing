using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace PathJump
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main()
        {
            try { SetProcessDPIAware(); }
            catch { }
            AppSettings.Load();
            L.En = AppSettings.English;
            Ui.Dark = AppSettings.Dark;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Anim.Start();
            Application.Run(new LauncherForm());
        }
    }

    internal class Entry
    {
        public string Name;
        public string Path;
        public bool IsFolder;

        public bool Exists
        {
            get
            {
                try { return IsFolder ? Directory.Exists(Path) : File.Exists(Path); }
                catch { return false; }
            }
        }
    }

    internal static class L
    {
        public static bool En;

        public static string T(string zh, string en)
        {
            return En ? en : zh;
        }
    }

    internal static class AppSettings
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
        public static bool English;
        public static bool Dark;

        private static string SettingsPath()
        {
            string dir = System.IO.Path.GetDirectoryName(Store.ResolveDataFile());
            return System.IO.Path.Combine(dir, "settings.dat");
        }

        public static void Load()
        {
            English = false;
            Dark = false;
            try
            {
                string f = SettingsPath();
                if (!File.Exists(f)) return;
                foreach (string raw in File.ReadAllLines(f, Utf8))
                {
                    string line = raw.Trim();
                    int i = line.IndexOf('=');
                    if (i <= 0) continue;
                    string key = line.Substring(0, i).Trim().ToLowerInvariant();
                    string val = line.Substring(i + 1).Trim().ToLowerInvariant();
                    if (key == "lang") English = (val == "en");
                    else if (key == "theme") Dark = (val == "dark");
                }
            }
            catch { }
        }

        public static void Save()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("lang=").Append(English ? "en" : "zh").Append("\r\n");
                sb.Append("theme=").Append(Dark ? "dark" : "light").Append("\r\n");
                File.WriteAllText(SettingsPath(), sb.ToString(), Utf8);
            }
            catch { }
        }
    }

    internal static class Store
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        public static string ResolveDataFile()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string local = System.IO.Path.Combine(exeDir, "buttons.dat");
            try
            {
                using (FileStream fs = File.Open(local, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite)) { }
                return local;
            }
            catch { }

            string dir = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PathJump");
            try { Directory.CreateDirectory(dir); }
            catch { }
            return System.IO.Path.Combine(dir, "buttons.dat");
        }

        private static string Enc(string s)
        {
            return Convert.ToBase64String(Utf8.GetBytes(s == null ? "" : s));
        }

        private static string Dec(string s)
        {
            return Utf8.GetString(Convert.FromBase64String(s));
        }

        public static List<Entry> Load(string file)
        {
            List<Entry> result = new List<Entry>();
            try
            {
                if (!File.Exists(file)) return result;
                string[] lines = File.ReadAllLines(file, Utf8);
                foreach (string raw in lines)
                {
                    string line = raw.Trim();
                    if (line.Length == 0) continue;
                    string[] parts = line.Split('|');
                    if (parts.Length < 3) continue;
                    try
                    {
                        Entry e = new Entry();
                        e.Name = Dec(parts[0]);
                        e.Path = Dec(parts[1]);
                        e.IsFolder = parts[2] == "1";
                        if (e.Path.Length == 0) continue;
                        result.Add(e);
                    }
                    catch { }
                }
            }
            catch { }
            return result;
        }

        public static void Save(string file, List<Entry> list)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                foreach (Entry e in list)
                {
                    sb.Append(Enc(e.Name)).Append('|')
                      .Append(Enc(e.Path)).Append('|')
                      .Append(e.IsFolder ? "1" : "0").Append("\r\n");
                }
                File.WriteAllText(file, sb.ToString(), Utf8);
            }
            catch { }
        }
    }

    internal static class Ui
    {
        public static bool Dark;

        private static Color C(int r, int g, int b) { return Color.FromArgb(r, g, b); }
        private static Color A(int a, int r, int g, int b) { return Color.FromArgb(a, r, g, b); }

        public static Color Bg { get { return Dark ? C(0x0A, 0x0C, 0x12) : C(0xEC, 0xF1, 0xFB); } }
        public static Color BaseTop { get { return Dark ? C(0x0B, 0x0D, 0x15) : C(0xD8, 0xE5, 0xFF); } }
        public static Color BaseBottom { get { return Dark ? C(0x16, 0x13, 0x24) : C(0xF7, 0xE3, 0xF0); } }

        public static Color TextMain { get { return Dark ? C(0xF3, 0xF6, 0xFB) : C(0x0D, 0x15, 0x28); } }
        public static Color TextSub { get { return Dark ? C(0xAA, 0xB4, 0xC4) : C(0x4C, 0x57, 0x6B); } }
        public static Color Danger { get { return Dark ? C(0xFF, 0x92, 0x92) : C(0xC4, 0x1F, 0x1F); } }

        public static Color Accent { get { return Dark ? C(0x5C, 0x9C, 0xFF) : C(0x2B, 0x6B, 0xF2); } }
        public static Color Accent2 { get { return Dark ? C(0x8A, 0x74, 0xFF) : C(0x6B, 0x4D, 0xF7); } }
        public static Color AccentSoft { get { return Dark ? A(56, 0x6E, 0xA8, 0xFF) : A(44, 0x2B, 0x6B, 0xF2); } }
        public static Color AccentInk { get { return Dark ? C(0xF4, 0xF0, 0xFF) : C(0x2A, 0x31, 0xAE); } }

        public static Color PanelTint { get { return Dark ? A(30, 255, 255, 255) : A(44, 255, 255, 255); } }
        public static Color CardTint { get { return Dark ? A(70, 255, 255, 255) : A(112, 255, 255, 255); } }
        public static Color CardHoverTint { get { return Dark ? A(100, 255, 255, 255) : A(146, 255, 255, 255); } }
        public static Color EdgeTop { get { return Dark ? A(150, 255, 255, 255) : A(235, 255, 255, 255); } }
        public static Color EdgeBottom { get { return Dark ? A(14, 255, 255, 255) : A(60, 255, 255, 255); } }
        public static Color Hairline { get { return Dark ? A(26, 255, 255, 255) : A(70, 255, 255, 255); } }
        public static Color ShadowCol { get { return Dark ? C(0, 0, 0) : C(0x1B, 0x22, 0x3C); } }
        public static Color Track { get { return Dark ? A(26, 255, 255, 255) : A(52, 0x33, 0x4B, 0x6E); } }
        public static Color Thumb { get { return Dark ? A(96, 255, 255, 255) : A(130, 255, 255, 255); } }
        public static Color ThumbStrong { get { return Dark ? A(150, 255, 255, 255) : A(110, 0x2A, 0x3F, 0x63); } }
        public static Color Glyph { get { return Dark ? C(0x9D, 0xC2, 0xFF) : C(0x2B, 0x5F, 0xDC); } }

        public static readonly Font TitleFont = new Font("Microsoft YaHei UI", 15f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font HeadFont = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font NameFont = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font SubFont = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font BodyFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font BtnFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font BtnFontPlain = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font MenuFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font GlyphFont = new Font("Segoe MDL2 Assets", 11f, FontStyle.Regular, GraphicsUnit.Point);

        public static GraphicsPath Round(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            if (radius <= 0.1f)
            {
                p.AddRectangle(r);
                return p;
            }
            float d = radius * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    internal static class Ease
    {
        public static double OutCubic(double t)
        {
            if (t < 0) t = 0;
            if (t > 1) t = 1;
            double u = 1 - t;
            return 1 - u * u * u;
        }

        public static double Lerp(double a, double b, double t)
        {
            return a + (b - a) * t;
        }
    }

    internal static class Anim
    {
        public static double T;
        public static event EventHandler Tick;
        private static Timer timer;

        public static void Start()
        {
            if (timer != null) return;
            timer = new Timer();
            timer.Interval = 16;
            timer.Tick += delegate
            {
                T += timer.Interval / 1000.0;
                if (Tick != null) Tick(null, EventArgs.Empty);
            };
            timer.Start();
        }
    }

    internal interface IGlassHost
    {
        GlassSurface Surface { get; }
    }

    // 流动渐变背景 + 玻璃材质
    internal class GlassSurface
    {
        public bool Dark;
        public int W, H;
        private Bitmap bg;
        private Bitmap bgFull;
        private double frameT = -99;
        public int Veil;

        public void Render(int w, int h)
        {
            if (w < 8 || h < 8) return;
            // 背景漂移很慢，没必要每帧重算：约每 4 帧刷一次，肉眼看不出来，省一大截 CPU
            bool same = bg != null && W == w && H == h && (Anim.T - frameT) < 0.05;
            if (same) return;
            W = w;
            H = h;
            frameT = Anim.T;
            int lw = Math.Max(10, w / 3);
            int lh = Math.Max(10, h / 3);
            if (bg == null || bg.Width != lw || bg.Height != lh)
            {
                if (bg != null) bg.Dispose();
                bg = new Bitmap(lw, lh);
            }

            using (Graphics g = Graphics.FromImage(bg))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.CompositingQuality = CompositingQuality.HighSpeed;
                g.PixelOffsetMode = PixelOffsetMode.HighSpeed;
                using (LinearGradientBrush b = new LinearGradientBrush(
                    new Rectangle(0, 0, lw, lh), Ui.BaseTop, Ui.BaseBottom, 62f))
                {
                    g.FillRectangle(b, 0, 0, lw, lh);
                }

                double t = Anim.T;
                Blob(g, lw, lh, t, 0.0, 0.26, 0.28, 0.62, BlobColor(0));
                Blob(g, lw, lh, t, 2.1, 0.76, 0.24, 0.66, BlobColor(1));
                Blob(g, lw, lh, t, 4.2, 0.40, 0.82, 0.58, BlobColor(2));
                Blob(g, lw, lh, t, 5.6, 0.90, 0.76, 0.50, BlobColor(3));

                if (Veil > 0)
                {
                    Color vc = Dark ? Color.FromArgb(Veil, 8, 10, 18) : Color.FromArgb(Veil, 255, 255, 255);
                    using (SolidBrush vb = new SolidBrush(vc)) g.FillRectangle(vb, 0, 0, lw, lh);
                }
            }

            // 再把小图放大成整窗一份存起来：控件取样时就能 1:1 拷贝，不用每次现放大
            if (bgFull == null || bgFull.Width != w || bgFull.Height != h)
            {
                if (bgFull != null) bgFull.Dispose();
                bgFull = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            }
            using (Graphics gf = Graphics.FromImage(bgFull))
            {
                gf.InterpolationMode = InterpolationMode.Bilinear;
                gf.PixelOffsetMode = PixelOffsetMode.HighSpeed;
                gf.CompositingQuality = CompositingQuality.HighSpeed;
                gf.DrawImage(bg, new Rectangle(0, 0, w, h));
            }
        }

        private Color BlobColor(int i)
        {
            if (Dark)
            {
                switch (i)
                {
                    case 0: return Color.FromArgb(104, 0x33, 0x4C, 0xFF);
                    case 1: return Color.FromArgb(94, 0x8B, 0x3D, 0xF5);
                    case 2: return Color.FromArgb(78, 0x0E, 0x8C, 0xA8);
                    default: return Color.FromArgb(60, 0xFF, 0x6B, 0x93);
                }
            }
            switch (i)
            {
                case 0: return Color.FromArgb(168, 0x3F, 0x63, 0xF0);
                case 1: return Color.FromArgb(156, 0x88, 0x58, 0xF6);
                case 2: return Color.FromArgb(136, 0x22, 0xB8, 0xE6);
                default: return Color.FromArgb(110, 0xFF, 0x8A, 0x6B);
            }
        }

        private static void Blob(Graphics g, int w, int h, double t, double ph, double cxr, double cyr, double rr, Color col)
        {
            double cx = w * (cxr + 0.10 * Math.Sin(t * 0.16 + ph));
            double cy = h * (cyr + 0.10 * Math.Cos(t * 0.13 + ph * 1.7));
            float r = (float)(Math.Max(w, h) * rr * (1.0 + 0.05 * Math.Sin(t * 0.21 + ph)));
            if (r < 1f) return;
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse((float)cx - r, (float)cy - r, r * 2, r * 2);
                using (PathGradientBrush b = new PathGradientBrush(p))
                {
                    b.CenterPoint = new PointF((float)cx, (float)cy);
                    b.CenterColor = col;
                    b.SurroundColors = new Color[] { Color.FromArgb(0, col) };
                    b.FocusScales = new PointF(0.15f, 0.15f);
                    g.FillPath(b, p);
                }
            }
        }

        public void DrawBackground(Graphics g)
        {
            if (bgFull == null) return;
            InterpolationMode old = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.Bilinear;
            g.DrawImage(bgFull, new Rectangle(0, 0, W, H));
            g.InterpolationMode = old;
        }

        // dest：在当前画布上的目标矩形；formRect：该区域在窗体坐标系里的位置
        // 子控件画布的坐标原点是控件自己，所以要靠 formRect 去背景图上取正确的一块
        public void DrawPortal(Graphics g, Rectangle dest, Rectangle formRect)
        {
            if (bgFull == null || W <= 0 || H <= 0) return;
            if (dest.Width <= 0 || dest.Height <= 0) return;
            if (formRect.Width <= 0 || formRect.Height <= 0) return;
            InterpolationMode old = g.InterpolationMode;
            PixelOffsetMode oldPix = g.PixelOffsetMode;
            bool same = dest.Width == formRect.Width && dest.Height == formRect.Height;
            if (same)
            {
                // 尺寸一致就纯搬运，最省
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(bgFull, dest, formRect, GraphicsUnit.Pixel);
            }
            else
            {
                g.InterpolationMode = InterpolationMode.Bilinear;
                g.PixelOffsetMode = PixelOffsetMode.HighSpeed;
                g.DrawImage(bgFull, dest, formRect, GraphicsUnit.Pixel);
            }
            g.InterpolationMode = old;
            g.PixelOffsetMode = oldPix;
        }

        // 面板/控件的底：取背景 + 一层磨砂
        public void Backdrop(Graphics g, Rectangle dest, Rectangle formRect, Color tint)
        {
            DrawPortal(g, dest, formRect);
            if (tint.A > 0)
            {
                using (SolidBrush b = new SolidBrush(tint)) g.FillRectangle(b, dest);
            }
        }

        public static void Shadow(Graphics g, RectangleF r, float radius, float strength)
        {
            Color c = Ui.ShadowCol;
            for (int i = 2; i >= 1; i--)
            {
                float d = i * 2.1f;
                RectangleF rr = new RectangleF(r.X - d, r.Y - d + 2.4f, r.Width + d * 2, r.Height + d * 2);
                int a = (int)(strength / (i * 2.2f));
                if (a <= 0) continue;
                using (GraphicsPath p = Ui.Round(rr, radius + d))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(a, c)))
                {
                    g.FillPath(b, p);
                }
            }
        }

        // 玻璃主画法
        public void DrawGlass(Graphics g, RectangleF r, float radius, Rectangle dest, Rectangle formRect, Color tint, bool sheen)
        {
            DrawGlass(g, r, radius, dest, formRect, tint, sheen, true);
        }

        // sample=false：调用方已经自己取过背景（省一次整块 DrawImage）
        public void DrawGlass(Graphics g, RectangleF r, float radius, Rectangle dest, Rectangle formRect, Color tint, bool sheen, bool sample)
        {
            using (GraphicsPath path = Ui.Round(r, radius))
            {
                GraphicsState st = g.Save();
                g.SetClip(path, CombineMode.Intersect);
                if (sample) DrawPortal(g, dest, formRect);
                using (SolidBrush b = new SolidBrush(tint)) g.FillPath(b, path);
                if (sheen)
                {
                    using (LinearGradientBrush lg = new LinearGradientBrush(
                        new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height * 0.85f),
                        Ui.Dark ? Color.FromArgb(26, 255, 255, 255) : Color.FromArgb(34, 255, 255, 255),
                        Color.FromArgb(0, 255, 255, 255), 90f))
                    {
                        g.FillPath(lg, path);
                    }
                }
                g.Restore(st);

                using (LinearGradientBrush eb = new LinearGradientBrush(
                    new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2),
                    Ui.EdgeTop, Ui.EdgeBottom, 55f))
                using (Pen pen = new Pen(eb, 1.1f))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        public static void Sweep(Graphics g, GraphicsPath path, RectangleF rect, float t, int alpha)
        {
            if (t <= 0 || t >= 1) return;
            float p = -0.15f + 1.3f * t;
            float a = p - 0.14f;
            float c = p + 0.14f;
            if (a < 0f) a = 0f;
            if (c > 1f) c = 1f;
            if (a > 0.98f) a = 0.98f;
            if (c < 0.02f) c = 0.02f;
            float b = p;
            if (b < a) b = a;
            if (b > c) b = c;
            using (LinearGradientBrush lg = new LinearGradientBrush(rect, Color.Transparent, Color.Transparent, 60f))
            {
                ColorBlend cb = new ColorBlend();
                cb.Colors = new Color[]
                {
                    Color.FromArgb(0, 255, 255, 255),
                    Color.FromArgb(0, 255, 255, 255),
                    Color.FromArgb(alpha, 255, 255, 255),
                    Color.FromArgb(0, 255, 255, 255),
                    Color.FromArgb(0, 255, 255, 255)
                };
                cb.Positions = new float[] { 0f, a, b, c, 1f };
                lg.InterpolationColors = cb;
                GraphicsState st = g.Save();
                g.SetClip(path, CombineMode.Intersect);
                g.FillRectangle(lg, rect);
                g.Restore(st);
            }
        }
    }

    internal class GlassForm : Form, IGlassHost
    {
        protected GlassSurface surface = new GlassSurface();
        private double fadeT;
        private bool ticking;
        protected bool Paused;

        public GlassSurface Surface { get { return surface; } }

        public GlassForm()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            BackColor = Ui.Bg;
            Font = Ui.NameFont;
        }

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        public static void SetDarkTitle(Form f, bool dark)
        {
            try
            {
                int v = dark ? 1 : 0;
                DwmSetWindowAttribute(f.Handle, 20, ref v, 4);
            }
            catch { }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetDarkTitle(this, Ui.Dark);
            if (!ticking)
            {
                Anim.Tick += OnAnimTick;
                ticking = true;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (ticking)
            {
                Anim.Tick -= OnAnimTick;
                ticking = false;
            }
            base.OnFormClosed(e);
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            if (Paused) return;
            if (!Visible) return;
            if (WindowState == FormWindowState.Minimized) return;
            Form act = Form.ActiveForm;
            if (act != null && act != this) return;
            if (act == null && !ContainsFocus && !IsMouseOver())
            {
                if (fadeT >= 1) return;
            }
            surface.Dark = Ui.Dark;
            surface.Render(ClientSize.Width, ClientSize.Height);
            TickContent();
            Invalidate(true);
            if (fadeT < 1)
            {
                fadeT = Math.Min(1, fadeT + 0.13);
                try { Opacity = 0.25 + 0.75 * Ease.OutCubic(fadeT); }
                catch { }
            }
        }


        private bool IsMouseOver()
        {
            try
            {
                return ClientRectangle.Contains(PointToClient(Cursor.Position));
            }
            catch { return true; }
        }

        protected virtual void TickContent()
        {
        }

        // 整窗额外雾化层：小窗（设置、输入框）叠厚一点，衬托控件
        protected virtual int Veil { get { return 0; } }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Rectangle client = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
            surface.Veil = Veil;
            surface.Dark = Ui.Dark;
            surface.Render(ClientSize.Width, ClientSize.Height);
            surface.Backdrop(e.Graphics, client, client, Ui.PanelTint);
        }
    }

    internal class GlassPanel : Panel
    {
        public bool DrawBottomLine = true;
        public bool DrawTopLine = false;

        public GlassPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Ui.Bg;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Ui.Bg);
            IGlassHost host = FindForm() as IGlassHost;
            if (host != null && host.Surface != null)
            {
                Point p = ((Form)host).PointToClient(PointToScreen(Point.Empty));
                Rectangle r = new Rectangle(p.X, p.Y, Width, Height);
                host.Surface.Backdrop(g, new Rectangle(0, 0, Width, Height), r, Ui.PanelTint);
                using (Pen pen = new Pen(Ui.Hairline, 1f))
                {
                    if (DrawTopLine) g.DrawLine(pen, 0, 0, Width, 0);
                    if (DrawBottomLine) g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
                }
            }
            base.OnPaint(e);
        }
    }

    internal enum BtnStyle
    {
        Primary,
        Secondary,
        Ghost
    }

    internal class FlatButton : Button
    {
        private bool hover;
        private bool down;
        private double hovT;
        private double pressT;
        private double lastT = -1;
        private float mx = -9999, my = -9999;

        public BtnStyle Style = BtnStyle.Primary;
        public int Radius = 12;

        public FlatButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            BackColor = Ui.Bg;
            Cursor = Cursors.Hand;
            Font = Ui.BtnFont;
            Height = 38;
            Width = 88;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; mx = my = -9999; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseMove(MouseEventArgs e) { mx = e.X; my = e.Y; base.OnMouseMove(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        private void Step()
        {
            double now = Anim.T;
            double dt = lastT < 0 ? 0.016 : Math.Min(0.08, now - lastT);
            lastT = now;
            hovT += ((hover ? 1 : 0) - hovT) * Math.Min(1, dt * 14);
            pressT += ((down ? 1 : 0) - pressT) * Math.Min(1, dt * 22);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Step();
            Graphics g = pe.Graphics;
            g.Clear(Ui.Bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            IGlassHost host = FindForm() as IGlassHost;
            Rectangle portal = new Rectangle(0, 0, Width, Height);
            if (host != null)
            {
                Point p = ((Form)host).PointToClient(PointToScreen(Point.Empty));
                portal = new Rectangle(p.X, p.Y, Width, Height);
                host.Surface.Backdrop(g, new Rectangle(0, 0, Width, Height), portal, Ui.PanelTint);
            }

            float in1 = (float)(pressT * 1.6);
            RectangleF r = new RectangleF(1 + in1, 1 + in1, Width - 2 - in1 * 2, Height - 2 - in1 * 2);
            float radius = Radius;

            if (Style == BtnStyle.Primary)
            {
                // 玻璃胶囊：半透明有色底 + 亮描边 + 跟随鼠标的光斑，不再用实心渐变块
                if (hovT > 0.02) GlassSurface.Shadow(g, r, radius, (float)(hovT * 24));
                using (GraphicsPath path = Ui.Round(r, radius))
                {
                    GraphicsState st = g.Save();
                    g.SetClip(path, CombineMode.Intersect);

                    Color t1, t2;
                    if (Ui.Dark)
                    {
                        t1 = Color.FromArgb((int)Ease.Lerp(96, 132, hovT), 0x9E, 0x92, 0xFF);
                        t2 = Color.FromArgb((int)Ease.Lerp(70, 96, hovT), 0x5D, 0x4F, 0xE4);
                    }
                    else
                    {
                        t1 = Color.FromArgb((int)Ease.Lerp(214, 236, hovT), 0xEC, 0xEE, 0xFF);
                        t2 = Color.FromArgb((int)Ease.Lerp(188, 214, hovT), 0xBF, 0xC9, 0xFD);
                    }
                    using (LinearGradientBrush b = new LinearGradientBrush(
                        new RectangleF(r.X, r.Y - 2, r.Width, r.Height + 4), t1, t2, 90f))
                    {
                        g.FillPath(b, path);
                    }
                    using (LinearGradientBrush sh = new LinearGradientBrush(
                        new RectangleF(r.X, r.Y, r.Width, r.Height * 0.85f),
                        Color.FromArgb(Ui.Dark ? 56 : 116, 255, 255, 255),
                        Color.FromArgb(0, 255, 255, 255), 90f))
                    {
                        g.FillPath(sh, path);
                    }
                    if (hovT > 0.04 && mx > -9000)
                    {
                        float glowR = Math.Max(28f, r.Width * 0.5f);
                        using (GraphicsPath bp = new GraphicsPath())
                        {
                            bp.AddEllipse(mx - glowR, my - glowR, glowR * 2, glowR * 2);
                            using (PathGradientBrush pb = new PathGradientBrush(bp))
                            {
                                pb.CenterColor = Color.FromArgb((int)((Ui.Dark ? 54 : 88) * hovT), 255, 255, 255);
                                pb.SurroundColors = new Color[] { Color.FromArgb(0, 255, 255, 255) };
                                g.FillPath(pb, bp);
                            }
                        }
                    }
                    GlassSurface.Sweep(g, path, r, (float)((hovT * 1.6) % 1.2), 46);
                    g.Restore(st);

                    using (LinearGradientBrush eb = new LinearGradientBrush(
                        new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2),
                        Ui.Dark ? Color.FromArgb(160, 255, 255, 255) : Color.FromArgb(245, 255, 255, 255),
                        Ui.Dark ? Color.FromArgb(96, 0x9C, 0x8B, 0xFF) : Color.FromArgb(155, 0x74, 0x86, 0xEF), 62f))
                    using (Pen pen = new Pen(eb, 1.1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
                TextRenderer.DrawText(g, Text, Font, Rectangle.Round(r), Ui.AccentInk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }
            else
            {
                GlassSurface.Shadow(g, r, radius, Style == BtnStyle.Secondary ? (float)(4 + hovT * 12) : 0);
                using (GraphicsPath path = Ui.Round(r, radius))
                {
                    GraphicsState st = g.Save();
                    g.SetClip(path, CombineMode.Intersect);
                    Color tint = Color.FromArgb(
                        (int)Ease.Lerp(Ui.CardTint.A, Ui.CardHoverTint.A, hovT), 255, 255, 255);
                    using (SolidBrush b = new SolidBrush(tint)) g.FillPath(b, path);
                    g.Restore(st);
                    using (LinearGradientBrush eb = new LinearGradientBrush(
                        new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2),
                        Ui.EdgeTop, Ui.EdgeBottom, 55f))
                    using (Pen pen = new Pen(eb, 1.1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
                Color tc = Style == BtnStyle.Ghost ? Ui.TextSub : Ui.TextMain;
                TextRenderer.DrawText(g, Text, Font, Rectangle.Round(r), tc,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }
        }

        private static Color Blend(Color c, double t)
        {
            int add = (int)(t * 22);
            return Color.FromArgb(255,
                Math.Min(255, c.R + add), Math.Min(255, c.G + add), Math.Min(255, c.B + add));
        }
    }

    internal class Segmented : Control
    {
        private string[] items = new string[0];
        private int index;
        private int hoverIndex = -1;
        private double lastT = -1;
        private double slide;

        public event EventHandler Changed;

        public int Index
        {
            get { return index; }
            set
            {
                int v = value;
                if (v < 0) v = 0;
                if (v > items.Length - 1) v = items.Length - 1;
                if (v == index) return;
                index = v;
                Invalidate();
                if (Changed != null) Changed(this, EventArgs.Empty);
            }
        }

        public Segmented()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Height = 40;
            Width = 244;
            Cursor = Cursors.Hand;
            Font = Ui.NameFont;
            BackColor = Ui.Bg;
        }

        public void SetItems(params string[] list)
        {
            items = list == null ? new string[0] : list;
            if (index > items.Length - 1) index = items.Length - 1;
            if (index < 0) index = 0;
            slide = index;
            Invalidate();
        }

        private int HitTest(int x)
        {
            if (items.Length == 0) return -1;
            float segW = (Width - 8f) / items.Length;
            int i = (int)((x - 4f) / segW);
            if (i < 0) i = 0;
            if (i > items.Length - 1) i = items.Length - 1;
            return i;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int i = HitTest(e.X);
            if (i != hoverIndex) { hoverIndex = i; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hoverIndex = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            int i = HitTest(e.X);
            if (i >= 0) Index = i;
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.Clear(Ui.Bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            double now = Anim.T;
            double dt = lastT < 0 ? 0.016 : Math.Min(0.08, now - lastT);
            lastT = now;
            slide += (index - slide) * Math.Min(1, dt * 16);

            IGlassHost host = FindForm() as IGlassHost;
            Rectangle portal = new Rectangle(0, 0, Width, Height);
            if (host != null)
            {
                Point p = ((Form)host).PointToClient(PointToScreen(Point.Empty));
                portal = new Rectangle(p.X, p.Y, Width, Height);
                host.Surface.Backdrop(g, new Rectangle(0, 0, Width, Height), portal, Ui.PanelTint);
            }

            RectangleF track = new RectangleF(1, 1, Width - 2, Height - 2);
            using (GraphicsPath tp = Ui.Round(track, 13f))
            {
                using (SolidBrush b = new SolidBrush(Ui.Track)) g.FillPath(b, tp);
                using (Pen pen = new Pen(Ui.Hairline, 1f)) g.DrawPath(pen, tp);
            }

            if (items.Length == 0) return;
            float segW = (Width - 8f) / items.Length;
            RectangleF pill = new RectangleF(4f + segW * (float)slide, 4f, segW, Height - 8f);
            using (GraphicsPath pp = Ui.Round(pill, 10f))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(
                    new RectangleF(pill.X, pill.Y - 2, pill.Width, pill.Height + 4),
                    Ui.Accent, Ui.Accent2, 25f))
                {
                    g.FillPath(b, pp);
                }
                GraphicsState st = g.Save();
                g.SetClip(pp, CombineMode.Intersect);
                using (LinearGradientBrush sh = new LinearGradientBrush(
                    new RectangleF(pill.X, pill.Y, pill.Width, pill.Height * 0.9f),
                    Color.FromArgb(80, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f))
                {
                    g.FillPath(sh, pp);
                }
                g.Restore(st);
                using (LinearGradientBrush eb = new LinearGradientBrush(
                    new RectangleF(pill.X, pill.Y - 1, pill.Width, pill.Height + 2),
                    Color.FromArgb(170, 255, 255, 255), Color.FromArgb(24, 255, 255, 255), 60f))
                using (Pen pen = new Pen(eb, 1f)) g.DrawPath(pen, pp);
            }

            for (int i = 0; i < items.Length; i++)
            {
                RectangleF sr = new RectangleF(4f + segW * i, 4f, segW, Height - 8f);
                Color tc = (Math.Abs(slide - i) < 0.5) ? Color.White : Ui.TextSub;
                TextRenderer.DrawText(g, items[i], Font, Rectangle.Round(sr), tc,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }
        }
    }

    internal class Card : Control
    {
        private readonly Entry entry;
        private bool hover;
        private bool press;
        private double hovT, pressT, sweepT, grow, lastT = -1;
        private float mx = -9999, my = -9999;

        public Entry Data { get { return entry; } }

        public Card(Entry e)
        {
            entry = e;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Ui.Bg;
            Height = 76;
            Width = 380;
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; press = false; mx = my = -9999; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseMove(MouseEventArgs e) { mx = e.X; my = e.Y; base.OnMouseMove(e); }
        protected override void OnMouseDown(MouseEventArgs e) { press = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { press = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs pe)
        {
            PaintCard(pe);
        }

        private void PaintCard(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            double now = Anim.T;
            double dt = lastT < 0 ? 0.016 : Math.Min(0.08, now - lastT);
            lastT = now;
            hovT += ((hover ? 1 : 0) - hovT) * Math.Min(1, dt * 13);
            pressT += ((press ? 1 : 0) - pressT) * Math.Min(1, dt * 20);
            if (hover) sweepT = Math.Min(1, sweepT + dt * 1.7); else sweepT = 0;
            grow = Math.Min(1, grow + dt * 3.6);

            IGlassHost host = FindForm() as IGlassHost;
            Rectangle portal = new Rectangle(0, 0, Width, Height);
            if (host != null)
            {
                Point p = ((Form)host).PointToClient(PointToScreen(Point.Empty));
                portal = new Rectangle(p.X, p.Y, Width, Height);
            }

            float pop = (float)((1 - Ease.OutCubic(grow)) * 8);
            float lift = (float)(hovT * 1.6);
            float pin = (float)(pressT * 2.0);

            RectangleF rect = new RectangleF(
                1.5f + pop + pin,
                1.5f + pop * 0.7f - lift + pin,
                Width - 3 - pop * 2 - pin * 2,
                Height - 3 - pop * 1.7f - pin);

            Color tint = Color.FromArgb((int)Ease.Lerp(Ui.CardTint.A, Ui.CardHoverTint.A, hovT), 255, 255, 255);

            if (host != null)
            {
                Rectangle local = new Rectangle(0, 0, Width, Height);
                using (GraphicsPath path = Ui.Round(rect, 17))
                {
                    GlassSurface.Shadow(g, rect, 17, (float)(8 + hovT * 20));
                    // 整块先铺「背景 + 同一层雾」，圆角外的四个角才不会比周围亮/暗
                    host.Surface.Backdrop(g, local, portal, Ui.PanelTint);
                    GraphicsState st = g.Save();
                    g.SetClip(path, CombineMode.Intersect);
                    using (SolidBrush b = new SolidBrush(tint)) g.FillPath(b, path);
                    g.Restore(st);
                    // 高光/描边/图标/文字都在缓存层里，这里只贴一张图
                    Bitmap c = Content();
                    g.DrawImage(c, (int)Math.Round(rect.X - 1.5f), (int)Math.Round(rect.Y - 1.5f));

                    GlassSurface.Sweep(g, path, rect, (float)sweepT, 66);
                    // 液态光斑跟着鼠标走
                    if (hovT > 0.04 && mx > -9000)
                    {
                        float glowR = Math.Max(60f, rect.Width * 0.42f);
                        GraphicsState st2 = g.Save();
                        g.SetClip(path, CombineMode.Intersect);
                        using (GraphicsPath bp = new GraphicsPath())
                        {
                            bp.AddEllipse(mx - glowR, my - glowR, glowR * 2, glowR * 2);
                            using (PathGradientBrush pb = new PathGradientBrush(bp))
                            {
                                pb.CenterColor = Color.FromArgb((int)(34 * hovT), 255, 255, 255);
                                pb.SurroundColors = new Color[] { Color.FromArgb(0, 255, 255, 255) };
                                g.FillPath(pb, bp);
                            }
                        }
                        g.Restore(st2);
                    }
                }
            }
            else
            {
                using (GraphicsPath path = Ui.Round(rect, 17))
                using (SolidBrush b = new SolidBrush(Color.White)) g.FillPath(b, path);
            }
        }

        private Bitmap content;
        private int cDark = -1, cEn = -1, cW, cH, cOk = -1;

        private Bitmap Content()
        {
            int dk = Ui.Dark ? 1 : 0, en = L.En ? 1 : 0, ok = entry.Exists ? 1 : 0;
            if (content != null && cDark == dk && cEn == en && cW == Width && cH == Height && cOk == ok)
                return content;
            if (content != null) content.Dispose();
            cDark = dk; cEn = en; cW = Width; cH = Height; cOk = ok;
            content = new Bitmap(Math.Max(1, Width), Math.Max(1, Height),
                System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(content))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                RectangleF rect = new RectangleF(1.5f, 1.5f, Width - 3, Height - 3);

                // 顶部微光 + 渐变描边：不随背景变化，一起烤进位图
                using (GraphicsPath path = Ui.Round(rect, 17))
                {
                    using (LinearGradientBrush lg = new LinearGradientBrush(
                        new RectangleF(rect.X - 1, rect.Y - 1, rect.Width + 2, rect.Height * 0.85f),
                        Ui.Dark ? Color.FromArgb(26, 255, 255, 255) : Color.FromArgb(34, 255, 255, 255),
                        Color.FromArgb(0, 255, 255, 255), 90f))
                    {
                        g.FillPath(lg, path);
                    }
                    using (LinearGradientBrush eb = new LinearGradientBrush(
                        new RectangleF(rect.X - 1, rect.Y - 1, rect.Width + 2, rect.Height + 2),
                        Ui.EdgeTop, Ui.EdgeBottom, 55f))
                    using (Pen pen = new Pen(eb, 1.1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }

                bool exists = entry.Exists;
                float isz = 40;
                RectangleF tile = new RectangleF(rect.X + 14, rect.Y + (rect.Height - isz) / 2f, isz, isz);
                using (GraphicsPath tp = Ui.Round(tile, 12f))
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(
                        new RectangleF(tile.X, tile.Y - 2, tile.Width, tile.Height + 4),
                        Ui.AccentSoft, Color.FromArgb(12, 255, 255, 255), 60f))
                    {
                        g.FillPath(b, tp);
                    }
                    using (Pen pen = new Pen(Ui.Dark ? Color.FromArgb(40, 255, 255, 255) : Color.FromArgb(120, 255, 255, 255), 1f))
                    {
                        g.DrawPath(pen, tp);
                    }
                }
                RectangleF gr = new RectangleF(tile.X + 9, tile.Y + 10, tile.Width - 18, tile.Height - 20);
                Color gc = exists ? Ui.Glyph : Ui.Danger;
                if (entry.IsFolder) DrawFolderGlyph(g, gr, gc); else DrawFileGlyph(g, gr, gc);

                float tx = tile.Right + 13f;
                float tw = rect.Right - tx - 14f;
                if (tw < 40f) tw = 40f;

                using (StringFormat sf = new StringFormat())
                {
                    sf.FormatFlags = StringFormatFlags.NoWrap;
                    sf.LineAlignment = StringAlignment.Center;
                    sf.Trimming = StringTrimming.EllipsisCharacter;
                    using (SolidBrush b = new SolidBrush(exists ? Ui.TextMain : Ui.Danger))
                    {
                        g.DrawString(entry.Name, Ui.NameFont, b, new RectangleF(tx, rect.Y + 16, tw, 24), sf);
                    }
                    sf.Trimming = StringTrimming.EllipsisPath;
                    string sub = exists ? entry.Path : L.T("路径已不存在：", "Not found: ") + entry.Path;
                    using (SolidBrush b = new SolidBrush(exists ? Ui.TextSub : Ui.Danger))
                    {
                        g.DrawString(sub, Ui.SubFont, b, new RectangleF(tx, rect.Y + 41, tw, 20), sf);
                    }
                }
            }
            return content;
        }

        private static void DrawFolderGlyph(Graphics g, RectangleF r, Color c)
        {
            using (GraphicsPath p = new GraphicsPath())
            {
                float w = r.Width, h = r.Height;
                float tabW = w * 0.42f, tabH = h * 0.26f;
                p.AddLines(new PointF[]
                {
                    new PointF(r.X, r.Y + tabH),
                    new PointF(r.X, r.Y + 2),
                    new PointF(r.X + tabW, r.Y + 2),
                    new PointF(r.X + tabW + 3, r.Y + tabH),
                    new PointF(r.Right, r.Y + tabH),
                    new PointF(r.Right, r.Bottom - 2),
                    new PointF(r.X, r.Bottom - 2)
                });
                p.CloseFigure();
                using (Pen pen = new Pen(c, 1.7f)) pen.LineJoin = LineJoin.Round;
                using (Pen pen2 = new Pen(c, 1.7f))
                {
                    pen2.LineJoin = LineJoin.Round;
                    g.DrawPath(pen2, p);
                }
            }
        }

        private static void DrawFileGlyph(Graphics g, RectangleF r, Color c)
        {
            using (Pen pen = new Pen(c, 1.7f))
            {
                pen.LineJoin = LineJoin.Round;
                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddLines(new PointF[]
                    {
                        new PointF(r.X + 3, r.Y + 2),
                        new PointF(r.Right - 6, r.Y + 2),
                        new PointF(r.Right - 1, r.Y + 7),
                        new PointF(r.Right - 1, r.Bottom - 2),
                        new PointF(r.X + 3, r.Bottom - 2)
                    });
                    p.CloseFigure();
                    g.DrawPath(pen, p);
                }
                g.DrawLine(pen, r.X + 6, r.Y + r.Height * 0.55f, r.Right - 5, r.Y + r.Height * 0.55f);
                g.DrawLine(pen, r.X + 6, r.Y + r.Height * 0.75f, r.Right - 8, r.Y + r.Height * 0.75f);
            }
        }
    }

    internal class MenuColors : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground { get { return Ui.Dark ? Color.FromArgb(38, 40, 50) : Color.FromArgb(252, 252, 255); } }
        public override Color MenuBorder { get { return Ui.Dark ? Color.FromArgb(70, 74, 88) : Color.FromArgb(215, 222, 236); } }
        public override Color MenuItemBorder { get { return Color.Transparent; } }
        public override Color MenuItemSelected { get { return Ui.Dark ? Color.FromArgb(60, 64, 78) : Color.FromArgb(232, 240, 255); } }
        public override Color MenuItemSelectedGradientBegin { get { return MenuItemSelected; } }
        public override Color MenuItemSelectedGradientEnd { get { return MenuItemSelected; } }
        public override Color SeparatorDark { get { return Ui.Dark ? Color.FromArgb(60, 64, 76) : Color.FromArgb(228, 232, 240); } }
        public override Color SeparatorLight { get { return Ui.Dark ? Color.FromArgb(38, 40, 50) : Color.White; } }
    }

    internal class GlassList : Panel
    {
        private readonly List<Card> cards = new List<Card>();
        private float offset;
        private float target;
        private bool dragging;
        private int dragStartY;
        private float dragStartOffset;
        private double lastStepT = -1;

        private const int PadX = 16;
        private const int PadTop = 14;
        private const int PadBottom = 14;
        private const int Gap = 10;
        private const int CardH = 76;
        private const int BarW = 10;

        public GlassList()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Ui.Bg;
        }

        public int Count { get { return cards.Count; } }

        public int ContentHeight
        {
            get
            {
                if (cards.Count == 0) return ClientSize.Height;
                return PadTop + PadBottom + cards.Count * (CardH + Gap) - Gap;
            }
        }

        public bool Scrollable { get { return ContentHeight > ClientSize.Height; } }

        public void SetCards(List<Card> list)
        {
            ClearCards();
            foreach (Card c in list)
            {
                cards.Add(c);
                Controls.Add(c);
            }
            offset = 0;
            target = 0;
            Relayout();
            Invalidate();
        }

        public void ClearCards()
        {
            while (Controls.Count > 0)
            {
                Control c = Controls[0];
                Controls.RemoveAt(0);
                if (c.ContextMenuStrip != null)
                {
                    ContextMenuStrip cm = c.ContextMenuStrip;
                    c.ContextMenuStrip = null;
                    cm.Dispose();
                }
                c.Dispose();
            }
            cards.Clear();
            offset = 0;
            target = 0;
        }

        public void Relayout()
        {
            if (ClientSize.Width <= 0) return;
            int w = ClientSize.Width - PadX * 2 - (Scrollable ? BarW : 0);
            if (w < 80) w = 80;
            int y = PadTop - (int)Math.Round(offset);
            for (int i = 0; i < cards.Count; i++)
            {
                Card c = cards[i];
                if (c.Width != w) c.Width = w;
                if (c.Height != CardH) c.Height = CardH;
                int ty = y + i * (CardH + Gap);
                if (c.Top != ty) c.Top = ty;
                if (c.Left != PadX) c.Left = PadX;
            }
            Invalidate();
        }

        public void Step()
        {
            // 按时间步进，滚动速度不受帧率影响
            double now = Anim.T;
            double dt = lastStepT < 0 ? 0.016 : Math.Min(0.05, now - lastStepT);
            lastStepT = now;
            if (Math.Abs(target - offset) > 0.4f)
            {
                offset += (target - offset) * Math.Min(1f, (float)(dt * 16));
                if (Math.Abs(target - offset) < 0.4f) offset = target;
                Relayout();

            }
            else if (Math.Abs(target - offset) > 0.01f)
            {
                offset = target;
                Relayout();
            }
        }

        public void ScrollBy(int delta)
        {
            float t = target + delta;
            float max = Math.Max(0, ContentHeight - ClientSize.Height);
            if (t < 0) t = 0;
            if (t > max) t = max;
            target = t;
        }

        private Rectangle ThumbRect()
        {
            int view = ClientSize.Height;
            int content = ContentHeight;
            if (content <= view || view <= 0) return Rectangle.Empty;
            int h = (int)((long)view * view / content);
            if (h < 40) h = 40;
            int track = view - h;
            int y = (int)(offset * track / (content - view));
            return new Rectangle(ClientSize.Width - 7, 4 + y, 4, h - 8);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            ScrollBy(-e.Delta / 120 * 92);
            base.OnMouseWheel(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Rectangle t = ThumbRect();
            if (!t.IsEmpty && t.Contains(e.Location))
            {
                dragging = true;
                dragStartY = e.Y;
                dragStartOffset = offset;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (dragging)
            {
                int view = ClientSize.Height;
                int content = ContentHeight;
                int th = ThumbRect().Height;
                int span = view - th;
                if (span < 1) span = 1;
                float dy = e.Y - dragStartY;
                float v = dragStartOffset + dy * (content - view) / span;
                float max = Math.Max(0, content - view);
                if (v < 0) v = 0;
                if (v > max) v = max;
                offset = v;
                target = v;
                Relayout();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            dragging = false;
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Ui.Bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            IGlassHost host = FindForm() as IGlassHost;
            if (host != null)
            {
                Point p = ((Form)host).PointToClient(PointToScreen(Point.Empty));
                host.Surface.Backdrop(g, new Rectangle(0, 0, Width, Height),
                    new Rectangle(p.X, p.Y, Width, Height), Ui.PanelTint);
            }

            if (cards.Count == 0)
            {
                TextRenderer.DrawText(g,
                    L.T("还没有按钮\r\n点右上角「+ 添加」，或把文件、文件夹拖进来",
                        "No buttons yet\r\nClick \"+ Add\" at the top right, or drop files and folders here"),
                    Ui.NameFont, ClientRectangle, Ui.TextSub,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }

            Rectangle t = ThumbRect();
            if (!t.IsEmpty)
            {
                using (GraphicsPath tp = Ui.Round(new RectangleF(t.X, t.Y, t.Width, t.Height), 2f))
                using (SolidBrush b = new SolidBrush(Ui.Thumb))
                {
                    g.FillPath(b, tp);
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Relayout();
        }
    }

    internal class PromptForm : GlassForm
    {
        private readonly TextBox box;

        public string Value { get { return box.Text.Trim(); } }

        protected override int Veil { get { return Ui.Dark ? 26 : 62; } }

        public PromptForm(string title, string label, string value)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(392, 158);

            Label lb = new Label();
            lb.Text = label;
            lb.AutoSize = true;
            lb.Location = new Point(24, 20);
            lb.BackColor = Color.Transparent;
            lb.ForeColor = Ui.TextSub;
            Controls.Add(lb);

            box = new TextBox();
            box.Text = value;
            box.Location = new Point(26, 48);
            box.Width = 340;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.BackColor = Ui.Dark ? Color.FromArgb(40, 44, 54) : Color.FromArgb(250, 251, 255);
            box.ForeColor = Ui.TextMain;
            Controls.Add(box);

            FlatButton ok = new FlatButton();
            ok.Text = L.T("确定", "OK");
            ok.Style = BtnStyle.Primary;
            ok.Width = 90;
            ok.Height = 38;
            ok.Location = new Point(392 - 26 - 90, 106);
            ok.DialogResult = DialogResult.OK;
            Controls.Add(ok);

            FlatButton cancel = new FlatButton();
            cancel.Text = L.T("取消", "Cancel");
            cancel.Style = BtnStyle.Secondary;
            cancel.Font = Ui.BtnFontPlain;
            cancel.Width = 86;
            cancel.Height = 38;
            cancel.Location = new Point(ok.Left - 10 - 86, 106);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
            box.SelectAll();
        }
    }

    internal class SettingsForm : GlassForm
    {
        private readonly Action onChanged;
        private Segmented segLang;
        private Segmented segTheme;
        private FlatButton aboutBtn;
        private FlatButton doneBtn;

        protected override int Veil { get { return Ui.Dark ? 26 : 62; } }

        public SettingsForm(Action changed)
        {
            onChanged = changed;

            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(468, 392);

            segLang = new Segmented();
            segLang.Location = new Point(26, 94);
            segLang.Width = 250;
            segLang.Height = 42;
            segLang.SetItems("中文", "English");
            segLang.Index = AppSettings.English ? 1 : 0;
            segLang.Changed += delegate
            {
                bool en = segLang.Index == 1;
                if (en == L.En) return;
                L.En = en;
                AppSettings.English = en;
                AppSettings.Save();
                Invalidate(true);
                if (onChanged != null) onChanged();
            };
            Controls.Add(segLang);

            segTheme = new Segmented();
            segTheme.Location = new Point(26, 172);
            segTheme.Width = 250;
            segTheme.Height = 42;
            segTheme.Index = AppSettings.Dark ? 1 : 0;
            segTheme.Changed += delegate
            {
                bool dark = segTheme.Index == 1;
                if (dark == Ui.Dark) return;
                Ui.Dark = dark;
                AppSettings.Dark = dark;
                AppSettings.Save();
                SetDarkTitle(this, Ui.Dark);
                Invalidate(true);
                if (onChanged != null) onChanged();
            };
            Controls.Add(segTheme);

            aboutBtn = new FlatButton();
            aboutBtn.Style = BtnStyle.Secondary;
            aboutBtn.Font = Ui.BtnFontPlain;
            aboutBtn.Width = 280;
            aboutBtn.Height = 42;
            aboutBtn.Location = new Point(26, 252);
            aboutBtn.Click += delegate
            {
                using (AboutForm f = new AboutForm())
                {
                    f.ShowDialog(this);
                }
            };
            Controls.Add(aboutBtn);

            doneBtn = new FlatButton();
            doneBtn.Style = BtnStyle.Primary;
            doneBtn.Width = 108;
            doneBtn.Height = 42;
            doneBtn.Location = new Point(468 - 26 - 108, 392 - 26 - 42);
            doneBtn.Click += delegate { Close(); };
            Controls.Add(doneBtn);

            AcceptButton = doneBtn;
            CancelButton = doneBtn;

            RefreshTexts();
            SyncSegments();
        }

        private void SyncSegments()
        {
            segTheme.SetItems(L.T("浅色", "Light"), L.T("深色", "Dark"));
            segTheme.Index = Ui.Dark ? 1 : 0;
            segTheme.Invalidate();
            segLang.Invalidate();
        }

        private void RefreshTexts()
        {
            Text = L.T("设置", "Settings");
            aboutBtn.Text = L.T("关于本软件与使用说明", "About this app & manual");
            doneBtn.Text = L.T("完成", "Done");
            SyncSegments();
            Invalidate(true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            TextRenderer.DrawText(g, L.T("设置", "Settings"), Ui.TitleFont,
                new Point(26, 22), Ui.TextMain, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, L.T("语言 / Language", "Language"), Ui.SubFont,
                new Point(28, 74), Ui.TextSub, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, L.T("主题 / Theme", "Theme"), Ui.SubFont,
                new Point(28, 152), Ui.TextSub, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, L.T("关于 / About", "About"), Ui.SubFont,
                new Point(28, 230), Ui.TextSub, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }
    }


    internal class AboutForm : GlassForm
    {
        private const int PanelX = 24;
        private const int PanelY = 92;
        private const int PanelW = 500;
        private const int PanelH = 444;
        private const int InnerPad = 16;

        private float offset;
        private bool dragging;
        private int dragStartY;
        private float dragStartOffset;
        private FlatButton closeBtn;

        public AboutForm()
        {
            Text = L.T("关于", "About");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(548, 604);

            closeBtn = new FlatButton();
            closeBtn.Text = L.T("关闭", "Close");
            closeBtn.Style = BtnStyle.Primary;
            closeBtn.Width = 108;
            closeBtn.Height = 42;
            closeBtn.Location = new Point(548 - 24 - 108, 604 - 24 - 42);
            closeBtn.Click += delegate { Close(); };
            Controls.Add(closeBtn);

            AcceptButton = closeBtn;
            CancelButton = closeBtn;
        }

        private int cachedH = -1;
        private string cachedKey;
        private Bitmap textBmp;
        private int textW;

        private int TextW { get { return PanelW - InnerPad * 2 - 12; } }

        private int TextHeight()
        {
            string key = (L.En ? "en" : "zh") + "|" + TextW;
            if (cachedH > 0 && cachedKey == key) return cachedH;
            using (Bitmap tmp = new Bitmap(1, 1))
            using (Graphics g = Graphics.FromImage(tmp))
            {
                SizeF sf = g.MeasureString(Manual(), Ui.BodyFont, new SizeF(TextW, 0));
                cachedH = (int)Math.Ceiling(sf.Height) + 8;
            }
            cachedKey = key;
            return cachedH;
        }

        // 把整段说明文字预渲染成一张带透明通道的位图，滚动时只贴切片
        private void EnsureText()
        {
            if (textBmp != null && textBmpKey == ((L.En ? "en" : "zh"))) return;
            if (textBmp != null) textBmp.Dispose();
            textW = TextW;
            textBmpKey = L.En ? "en" : "zh";
            int h = TextHeight();
            textBmp = new Bitmap(textW, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(textBmp))
            {
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush br = new SolidBrush(Ui.TextMain))
                {
                    g.DrawString(Manual(), Ui.BodyFont, br, new RectangleF(0, 0, textW, h));
                }
            }
        }

        private string textBmpKey;

        private int ScrollRange()
        {
            int inner = PanelH - InnerPad * 2;
            int max = TextHeight() - inner;
            return max > 0 ? max : 0;
        }

        private float MaxOffset()
        {
            int max = TextHeight() - (PanelH - InnerPad * 2);
            return max > 0 ? max : 0;
        }

        protected override void TickContent()
        {
            if (Math.Abs(offset) > 0) { }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            float v = offset - e.Delta / 120f * 88f;
            if (v < 0) v = 0;
            if (v > MaxOffset()) v = MaxOffset();
            offset = v;
            Invalidate();
            base.OnMouseWheel(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Rectangle thumb = ThumbRect();
            if (!thumb.IsEmpty && thumb.Contains(e.Location))
            {
                dragging = true;
                dragStartY = e.Y;
                dragStartOffset = offset;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (dragging)
            {
                int inner = PanelH - InnerPad * 2;
                int th = ThumbRect().Height;
                int span = inner - th;
                if (span < 1) span = 1;
                float v = dragStartOffset + (e.Y - dragStartY) * MaxOffset() / span;
                if (v < 0) v = 0;
                if (v > MaxOffset()) v = MaxOffset();
                offset = v;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            dragging = false;
            base.OnMouseUp(e);
        }

        private Rectangle ThumbRect()
        {
            int inner = PanelH - InnerPad * 2;
            int th = TextHeight();
            if (th <= inner) return Rectangle.Empty;
            int h = (int)((long)inner * inner / th);
            if (h < 40) h = 40;
            int track = inner - h;
            int y = PanelY + InnerPad + (int)(offset * track / Math.Max(1, th - inner));
            return new Rectangle(PanelX + PanelW - 10, y, 5, h);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            TextRenderer.DrawText(g, L.T("目录跳转", "Folder Jump") + "  v1.0", Ui.TitleFont,
                new Point(30, 24), Ui.TextMain, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, L.T("作者：豆包", "Author: Doubao"), Ui.SubFont,
                new Point(32, 60), Ui.TextSub, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

            Rectangle panel = new Rectangle(PanelX, PanelY, PanelW, PanelH);
            RectangleF pr = new RectangleF(panel.X + 0.5f, panel.Y + 0.5f, panel.Width - 1, panel.Height - 1);
            GlassSurface.Shadow(g, pr, 18, 12);
            surface.DrawGlass(g, pr, 18, panel, panel, Ui.CardTint, true);

            Rectangle inner = new Rectangle(panel.X + InnerPad, panel.Y + InnerPad,
                panel.Width - InnerPad * 2, panel.Height - InnerPad * 2);
            EnsureText();
            if (textBmp != null)
            {
                int viewH = inner.Height;
                int srcY = (int)offset;
                int drawH = viewH;
                if (srcY + drawH > textBmp.Height) drawH = textBmp.Height - srcY;
                if (drawH > 0 && srcY >= 0)
                {
                    Rectangle destR = new Rectangle(inner.X, inner.Y, textBmp.Width, drawH);
                    g.DrawImage(textBmp, destR, new Rectangle(0, srcY, textBmp.Width, drawH), GraphicsUnit.Pixel);
                }
            }

            Rectangle thumb = ThumbRect();
            if (!thumb.IsEmpty)
            {
                using (GraphicsPath tp = Ui.Round(new RectangleF(thumb.X, thumb.Y, thumb.Width, thumb.Height), 2.5f))
                using (SolidBrush b = new SolidBrush(Ui.ThumbStrong))
                {
                    g.FillPath(b, tp);
                }
            }
        }

        private static string Manual()
        {
            if (L.En)
            {
                return
"A minimal folder launcher: turn frequently used folders and files into buttons and reach them in one click.\r\n" +
"\r\n" +
"1. Add buttons\r\n" +
"   - Click \"+ Add\" at the top right, then choose \"Add folder...\" or \"Add file...\".\r\n" +
"   - When adding files you can hold Ctrl to select several at once.\r\n" +
"   - You can also drag files or folders from Explorer straight into the window.\r\n" +
"\r\n" +
"2. Using the buttons\r\n" +
"   - Click a button: folders open in Explorer; a file opens its folder and selects the file.\r\n" +
"   - Right-click a button: Open / Rename / Change path / Delete.\r\n" +
"   - Delete only removes the button, your real files are never touched.\r\n" +
"   - If a path was deleted or moved, its button turns red and tells you to update the path.\r\n" +
"\r\n" +
"3. Settings (gear icon at the top right)\r\n" +
"   - Language: Chinese / English. Chinese by default.\r\n" +
"   - Theme: Light / Dark, applied immediately.\r\n" +
"   - About: this page.\r\n" +
"\r\n" +
"4. Where data is stored\r\n" +
"   - All buttons live in buttons.dat next to the exe; settings in settings.dat.\r\n" +
"   - The app is portable: copy the exe together with those two files and keep going.\r\n" +
"   - If the exe sits in a read-only folder (e.g. Program Files), data goes to %AppData%\\PathJump.\r\n" +
"\r\n" +
"5. Requirements\r\n" +
"   - Windows 10 / 11 with the built-in .NET Framework. No installation needed.\r\n";
            }

            return
"一个极简的目录跳转工具：把常用的文件夹、文件做成按钮，点一下就直接跳过去，不用一层层翻目录。\r\n" +
"\r\n" +
"一、添加按钮\r\n" +
"   - 点窗口右上角「+ 添加」，再选「添加文件夹…」或「添加文件…」。\r\n" +
"   - 添加文件时可以按住 Ctrl 多选，一次加好几个。\r\n" +
"   - 也可以直接把文件或文件夹从资源管理器拖进窗口。\r\n" +
"\r\n" +
"二、怎么用\r\n" +
"   - 点按钮：文件夹会用资源管理器打开；文件会打开它所在的目录，并自动选中这个文件。\r\n" +
"   - 右键按钮：打开 / 重命名 / 更换路径 / 删除按钮。\r\n" +
"   - 删除只删按钮，电脑上的文件不会被删，放心点。\r\n" +
"   - 路径失效（文件被删或移动）的按钮会变红，点它会提示你去更换路径。\r\n" +
"\r\n" +
"三、设置（右上角齿轮图标）\r\n" +
"   - 语言：中文 / English，默认中文，切换后界面立即更新。\r\n" +
"   - 主题：浅色 / 深色，切换后立即生效。\r\n" +
"   - 关于：就是当前这一页。\r\n" +
"\r\n" +
"四、数据保存\r\n" +
"   - 所有按钮存在 exe 同目录的 buttons.dat，设置存在 settings.dat。\r\n" +
"   - 程序是绿色免安装的：把 exe 连同这两个 dat 文件一起拷到别的电脑就能接着用。\r\n" +
"   - 如果 exe 放在不可写的目录（比如 Program Files），数据会自动改存到 %AppData%\\PathJump。\r\n" +
"\r\n" +
"五、运行环境\r\n" +
"   - Windows 10 / 11 自带 .NET Framework，双击即用，无需安装任何组件。\r\n";
        }
    }

    internal class LauncherForm : GlassForm
    {
        private readonly string dataFile;
        private readonly List<Entry> entries = new List<Entry>();
        private GlassList list;
        private FlatButton addBtn;
        private FlatButton settingsBtn;
        private GlassPanel header;
        private GlassPanel footer;

        public LauncherForm()
        {
            dataFile = Store.ResolveDataFile();

            ClientSize = new Size(468, 604);
            MinimumSize = new Size(392, 400);
            StartPosition = FormStartPosition.CenterScreen;
            Text = L.T("目录跳转", "Folder Jump");
            AllowDrop = true;

            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { }

            BuildList();
            BuildHeader();
            BuildFooter();

            DragEnter += OnDragEnter;
            DragDrop += OnDragDrop;

            LoadEntries();
            RebuildList();
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private void BuildHeader()
        {
            header = new GlassPanel();
            header.Dock = DockStyle.Top;
            header.Height = 76;
            header.DrawBottomLine = true;
            header.Paint += delegate(object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                TextRenderer.DrawText(g, L.T("目录跳转", "Folder Jump"), Ui.TitleFont,
                    new Point(22, 14), Ui.TextMain, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, L.T("点一下按钮，直接跳到对应文件夹", "One click jumps straight to the folder"),
                    Ui.SubFont, new Point(23, 46), Ui.TextSub, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            };
            header.MouseDown += delegate(object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, 0xA1, (IntPtr)0x2, IntPtr.Zero);
                }
            };

            settingsBtn = new FlatButton();
            settingsBtn.Text = "\uE713";
            settingsBtn.Font = Ui.GlyphFont;
            settingsBtn.Style = BtnStyle.Secondary;
            settingsBtn.Width = 40;
            settingsBtn.Height = 38;
            settingsBtn.Radius = 13;
            settingsBtn.Click += delegate { OpenSettings(); };

            addBtn = new FlatButton();
            addBtn.Text = L.T("+  添加", "+  Add");
            addBtn.Style = BtnStyle.Primary;
            addBtn.Width = 96;
            addBtn.Height = 38;
            addBtn.Click += delegate { ShowAddMenu(); };

            ContextMenuStrip addMenu = new ContextMenuStrip();
            addMenu.Renderer = new ToolStripProfessionalRenderer(new MenuColors());
            addMenu.ShowImageMargin = false;
            addMenu.Font = Ui.MenuFont;
            addMenu.ForeColor = Ui.TextMain;
            ToolStripMenuItem miFolder = new ToolStripMenuItem(L.T("添加文件夹…", "Add folder…"));
            miFolder.Click += delegate { AddFolder(); };
            ToolStripMenuItem miFile = new ToolStripMenuItem(L.T("添加文件…", "Add file…"));
            miFile.Click += delegate { AddFile(); };
            addMenu.Items.Add(miFolder);
            addMenu.Items.Add(miFile);
            addBtn.ContextMenuStrip = addMenu;

            header.Controls.Add(settingsBtn);
            header.Controls.Add(addBtn);
            header.Resize += delegate { PlaceHeaderButtons(); };

            Controls.Add(header);
            PlaceHeaderButtons();
        }

        private void PlaceHeaderButtons()
        {
            if (header == null || addBtn == null) return;
            addBtn.Location = new Point(header.Width - addBtn.Width - 22, 19);
            settingsBtn.Location = new Point(addBtn.Left - 10 - settingsBtn.Width, 19);
        }

        private void ShowAddMenu()
        {
            if (addBtn == null || addBtn.ContextMenuStrip == null) return;
            addBtn.ContextMenuStrip.Show(addBtn, new Point(-8, addBtn.Height + 6));
        }

        private void BuildList()
        {
            list = new GlassList();
            list.Dock = DockStyle.Fill;
            list.AllowDrop = true;
            list.DragEnter += OnDragEnter;
            list.DragDrop += OnDragDrop;
            Controls.Add(list);
        }

        private void BuildFooter()
        {
            footer = new GlassPanel();
            footer.Dock = DockStyle.Bottom;
            footer.Height = 36;
            footer.DrawBottomLine = false;
            footer.DrawTopLine = true;
            footer.Paint += delegate(object s, PaintEventArgs e)
            {
                TextRenderer.DrawText(e.Graphics,
                    L.T("右键按钮可重命名 / 更换路径 / 删除  ·  也可直接把文件或文件夹拖进窗口",
                        "Right-click to rename / change / delete  ·  Drag files or folders in"),
                    Ui.SubFont, new Point(22, 12), Ui.TextSub, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            };
            Controls.Add(footer);
        }

        protected override void TickContent()
        {
            if (list != null) list.Step();
        }

        private void RebuildList()
        {
            List<Card> cards = new List<Card>();
            foreach (Entry e in entries)
            {
                Card card = new Card(e);
                card.AllowDrop = true;
                card.DragEnter += OnDragEnter;
                card.DragDrop += OnDragDrop;
                card.MouseUp += delegate(object s, MouseEventArgs me)
                {
                    if (me.Button == MouseButtons.Left) OpenEntry(((Card)s).Data, false);
                };
                card.ContextMenuStrip = BuildCardMenu(card);
                cards.Add(card);
            }
            if (list != null) list.SetCards(cards);
        }

        private ContextMenuStrip BuildCardMenu(Card card)
        {
            Entry e = card.Data;
            ContextMenuStrip m = new ContextMenuStrip();
            m.Renderer = new ToolStripProfessionalRenderer(new MenuColors());
            m.ShowImageMargin = false;
            m.Font = Ui.MenuFont;
            m.ForeColor = Ui.TextMain;

            if (e.IsFolder)
            {
                ToolStripMenuItem open = new ToolStripMenuItem(L.T("打开文件夹", "Open folder"));
                open.Click += delegate { OpenEntry(e, false); };
                m.Items.Add(open);
            }
            else
            {
                ToolStripMenuItem openFile = new ToolStripMenuItem(L.T("打开文件", "Open file"));
                openFile.Click += delegate { OpenEntry(e, true); };
                m.Items.Add(openFile);

                ToolStripMenuItem openFolder = new ToolStripMenuItem(L.T("在资源管理器中显示", "Show in Explorer"));
                openFolder.Click += delegate { OpenEntry(e, false); };
                m.Items.Add(openFolder);
            }

            m.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem rename = new ToolStripMenuItem(L.T("重命名", "Rename"));
            rename.Click += delegate { RenameEntry(e); };
            m.Items.Add(rename);

            ToolStripMenuItem change = new ToolStripMenuItem(L.T("更换路径", "Change path"));
            change.Click += delegate { ChangePath(e); };
            m.Items.Add(change);

            m.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem del = new ToolStripMenuItem(L.T("删除按钮", "Delete button"));
            del.ForeColor = Ui.Danger;
            del.Click += delegate { DeleteEntry(e); };
            m.Items.Add(del);

            return m;
        }

        private void OpenEntry(Entry e, bool openFileItself)
        {
            try
            {
                if (!e.Exists)
                {
                    MessageBox.Show(this,
                        L.T("这个路径已经不存在了：\r\n", "This path no longer exists:\r\n") + e.Path +
                        L.T("\r\n\r\n可以在右键菜单里「更换路径」。", "\r\n\r\nUse \"Change path\" in the right-click menu."),
                        L.T("找不到路径", "Path not found"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProcessStartInfo psi;
                if (openFileItself && !e.IsFolder)
                {
                    psi = new ProcessStartInfo(e.Path);
                }
                else if (e.IsFolder)
                {
                    psi = new ProcessStartInfo("explorer.exe", "\"" + e.Path + "\"");
                }
                else
                {
                    psi = new ProcessStartInfo("explorer.exe", "/select,\"" + e.Path + "\"");
                }
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, L.T("打开失败：", "Failed to open: ") + ex.Message,
                    L.T("出错了", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddFolder()
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = L.T("选择一个文件夹，添加成按钮", "Pick a folder to add as a button");
                dlg.ShowNewFolderButton = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                AddPath(dlg.SelectedPath, true);
                RebuildList();
            }
        }

        private void AddFile()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = L.T("选择文件（可多选）", "Select files (multiple allowed)");
                dlg.Multiselect = true;
                dlg.Filter = L.T("所有文件|*.*", "All files|*.*");
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                foreach (string f in dlg.FileNames) AddPath(f, false);
                RebuildList();
            }
        }

        private void AddPath(string path, bool isFolder)
        {
            if (string.IsNullOrEmpty(path)) return;
            foreach (Entry e in entries)
            {
                if (string.Equals(e.Path, path, StringComparison.OrdinalIgnoreCase))
                {
                    list.ScrollBy(0);
                    return;
                }
            }

            Entry ne = new Entry();
            ne.Path = path;
            ne.IsFolder = isFolder;
            if (isFolder)
            {
                string trimmed = path.TrimEnd('\\', '/');
                ne.Name = System.IO.Path.GetFileName(trimmed);
                if (ne.Name.Length == 0) ne.Name = trimmed;
            }
            else
            {
                ne.Name = System.IO.Path.GetFileNameWithoutExtension(path);
                string ext = System.IO.Path.GetExtension(path);
                if (!string.IsNullOrEmpty(ext)) ne.Name += ext;
            }
            entries.Add(ne);
            SaveEntries();
        }

        private void RenameEntry(Entry e)
        {
            using (PromptForm dlg = new PromptForm(L.T("重命名", "Rename"),
                L.T("给这个按钮起个名字", "Name this button"), e.Name))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (dlg.Value.Length == 0) return;
                e.Name = dlg.Value;
                SaveEntries();
                RebuildList();
            }
        }

        private void ChangePath(Entry e)
        {
            if (e.IsFolder)
            {
                using (FolderBrowserDialog dlg = new FolderBrowserDialog())
                {
                    dlg.Description = L.T("选择新的文件夹", "Pick the new folder");
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    e.Path = dlg.SelectedPath;
                }
            }
            else
            {
                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Title = L.T("选择新的文件", "Pick the new file");
                    dlg.Filter = L.T("所有文件|*.*", "All files|*.*");
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    e.Path = dlg.FileName;
                }
            }
            SaveEntries();
            RebuildList();
        }

        private void DeleteEntry(Entry e)
        {
            DialogResult r = MessageBox.Show(this,
                L.T("确定删掉「", "Delete the button \"") + e.Name +
                L.T("」这个按钮吗？\r\n（只删按钮，不会动电脑里的文件）", "\"?\r\n(Only the button is removed, your files stay untouched.)"),
                L.T("删除按钮", "Delete button"), MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (r != DialogResult.OK) return;
            entries.Remove(e);
            SaveEntries();
            RebuildList();
        }

        private void OpenSettings()
        {
            Paused = true;
            try
            {
                using (SettingsForm f = new SettingsForm(new Action(RefreshUi)))
                {
                    f.ShowDialog(this);
                }
            }
            finally
            {
                Paused = false;
            }
            RefreshUi();
        }

        private void OnDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
            else e.Effect = DragDropEffects.None;
        }

        private void OnDragDrop(object sender, DragEventArgs e)
        {
            string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null || files.Length == 0) return;
            foreach (string f in files)
            {
                bool isDir = false;
                try { isDir = Directory.Exists(f); }
                catch { }
                AddPath(f, isDir);
            }
            RebuildList();
        }

        private void LoadEntries()
        {
            entries.Clear();
            entries.AddRange(Store.Load(dataFile));
        }

        private void SaveEntries()
        {
            Store.Save(dataFile, entries);
        }

        private void RefreshUi()
        {
            Text = L.T("目录跳转", "Folder Jump");
            SetDarkTitle(this, Ui.Dark);
            if (addBtn != null) addBtn.Text = L.T("+  添加", "+  Add");
            RebuildList();
            Invalidate(true);
        }
    }
}
