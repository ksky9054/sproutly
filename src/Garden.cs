using System.Drawing.Drawing2D;
using System;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

partial class Garden : Form
{
    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr h, out uint id);
    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int k);
    [DllImport("user32.dll")]
    static extern void keybd_event(byte k, byte scan, uint flags, UIntPtr extra);
    [DllImport("user32.dll")]
    static extern uint MapVirtualKey(uint key, uint mode);
    static bool Down(int k)
    {
        return GetAsyncKeyState(k) < 0;
    }

    static void Send(byte k, bool up)
    {
        keybd_event(k, (byte)MapVirtualKey(k, 0), (k == 32 ? 0u : 1u) | (up ? 2u : 0u), UIntPtr.Zero);
    }

    NumericUpDown w, h, hold, delay, count, repeat;
    Label status;
    [StructLayout(LayoutKind.Sequential)]
    struct Rect
    {
        public int l, t, r, b;
    }

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr h, out Rect r);
    [DllImport("user32.dll")]
    static extern void mouse_event(uint flags, uint x, uint y, uint data, UIntPtr extra);
    [DllImport("user32.dll")]
    static extern IntPtr WindowFromPoint(Point pt);
    [DllImport("user32.dll")]
    static extern IntPtr GetAncestor(IntPtr h, uint flags);
    Point camera;
    bool gold;
    static bool Yellow(Color c)
    {
        return c.R > 215 && c.G > 150 && c.G < 248 && c.B < 100;
    }

    bool FindPhoto(bool shutter)
    {
        Rect r;
        if (!GetWindowRect(target, out r))
            return false;
        if (!SetCenter()) return false;
        int width = 900, height = 750, left = center.X-270, top = center.Y + ActionY - 95;
        using (var b = new Bitmap(width * 3 / 5, height / 3))
        {
            using (var gr = Graphics.FromImage(b))
                gr.CopyFromScreen(left, top, 0, 0, b.Size);
            for (int y = 0; y < b.Height - 40; y += 3)
            {
                int streak = 0;
                for (int x = 0; x < b.Width - 38; x += 2)
                {
                    if (Yellow(b.GetPixel(x, y)))
                    {
                        streak++;
                        continue;
                    }

                    int len = streak * 2;
                    streak = 0;
                    if (shutter ? (len < 135 || len > 172 || Math.Abs(camera.X - offset - (left + x - len / 2)) > 14 || Math.Abs(camera.Y - (top + y + 19)) > 15) : (len < 360 || len > 415))
                        continue;
                    int pink = 0, blue = 0, px = shutter ? x - 30 : x + 26;
                    for (int j = -12; j <= 12; j++)
                        for (int k = 5; k < 36; k++)
                        {
                            var c = b.GetPixel(px + j, y + k);
                            if (c.R > 140 && c.B > 90 && c.R > c.G + 35 && c.B > c.G + 10)
                                pink++;
                            if (c.B > 100 && c.B > c.R + 25 && c.B > c.G + 12)
                                blue++;
                        }

                    if (blue < 22 || (!shutter && pink < 6))
                    {
                        if (!shutter && len >= 370 && Yellow(b.GetPixel(x - 55, y + 37)))
                        {
                            harvestBox = new Rectangle(left + x - len / 2 - 192, top + y + 3, 384, 42);
                            gold = true;
                            return false;
                        }

                        continue;
                    }

                    Point p = new Point(left + (shutter ? x - len / 2 : px), top + y + 19);
                    if (!shutter)
                    {
                        camera = p;
                        offset = 223;
                    }

                    if (GetForegroundWindow() != target || GetAncestor(WindowFromPoint(p), 2) != target)
                        return false;
                    Cursor.Position = p;
                    mouse_event(6, 0, 0, 0, UIntPtr.Zero);
                    return true;
                }
            }
        }

        return false;
    }

    int offset;
    bool OrdinaryCamera()
    {
        if (ordinary.IsEmpty || GetForegroundWindow() != target)
            return false;
        if (GetAncestor(WindowFromPoint(ordinary), 2) != target)
            return false;
        camera = ordinary;
        offset = 100;
        Cursor.Position = camera;
        mouse_event(6, 0, 0, 0, UIntPtr.Zero);
        return true;
    }

    Point ordinary;
    bool CameraNear(Bitmap b, int x, int y)
    {
        int pink = 0, blue = 0;
        for (int u = x - 11; u <= x + 11; u++)
            for (int v = y - 13; v <= y + 13; v++)
            {
                Color c = b.GetPixel(u, v);
                if (c.R > 135 && c.B > 85 && c.R > c.G + 35 && c.B > c.G + 10)
                    pink++;
                if (c.B > 100 && c.B > c.R + 25 && c.B > c.G + 12)
                    blue++;
            }

        return pink >= 6 && blue > 25;
    }

    bool Ready()
    {
        ordinary = Point.Empty;
        if (!SetCenter()) return false;
        using (var b = Cut(-155, ActionY-32, 310, 64))
        {
            for (int y=4; y<=19; y+=3)
            {
                int start=-1;
                for (int x=0;x<b.Width;x++)
                {
                    Color c=b.GetPixel(x,y);
                    if (c.R>77 && c.R<189 && c.G<65 && c.B>120 && c.B>c.R+15)
                    {
                        if (start<0) start=x;
                        continue;
                    }
                    int len = start<0 ? 0 : x-start;
                    start=-1;
                    if (len<92 || len>165 || Math.Abs(x-len/2-155)>38) continue;
                    Color baseColor=b.GetPixel(x-14,y+32);
                    if (baseColor.G>=70 || baseColor.B<baseColor.R+10) continue;
                    if (x+38<b.Width && CameraNear(b,x+25,y+19))
                        ordinary=new Point(center.X-155+x+25,center.Y+ActionY-32+y+19);
                    return true;
                }
            }
        }
        return false;
    }

    Timer timer = new Timer();
    Stopwatch clock = Stopwatch.StartNew();
    long due;
    IntPtr target;
    byte held;
    IEnumerator<int> run;
    bool[] prior = new bool[5];
    Color green = Color.FromArgb(22, 102, 72);
    Label Line(string s, int y, int size = 10, bool bold = false)
    {
        var l = new Label
        {
            Text = s,
            AutoSize = true,
            Location = new Point(22, y),
            Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular)
        };
        Controls.Add(l);
        return l;
    }

    NumericUpDown Field(string s, int y, int min, int max, int value)
    {
        Line(s, y + 2);
        var n = new NumericUpDown
        {
            Minimum = min,
            Maximum = max,
            Value = value,
            Location = new Point(316, y),
            Width = 103
        };
        Controls.Add(n);
        return n;
    }

    sealed class Board : Form
    {
        public int cols, rows, col, row, field;
        public Point aim = new Point(-1, -1);
        public float pitch;
        public bool marking;
        public Board()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.Fuchsia;
            TransparencyKey = BackColor;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
        }

        protected override bool ShowWithoutActivation
        {
            get
            {
                return true;
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x080800A0;
                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            using (var edge = new Pen(Color.FromArgb(150, 235, 195), 2))
            using (var lines = new Pen(Color.FromArgb(141, 192, 169)))
            using (var ink = new SolidBrush(Color.FromArgb(19, 51, 46)))
            using (var font = new Font("Segoe UI", 10, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                    {
                        int x = 3 + (int)Math.Round(j * pitch), y = 3 + (int)Math.Round(i * pitch);
                        int a = 3 + (int)Math.Round((j + 1) * pitch) - x, b = 3 + (int)Math.Round((i + 1) * pitch) - y;
                        int n = 1 + i * cols + (i % 2 == 0 ? j : cols - j - 1);
                        g.DrawRectangle(lines, x, y, a, b);
                        if ((pitch >= 38 || n == 1 || i == row && j == col) && !(field != 0 && i == rows - 1 && j < 2 && pitch < 40))
                        {
                            string s = n.ToString();
                            int len = 5 + s.Length * 6;
                            g.FillRectangle(ink, x + 1, y + 1, len, 14);
                            TextRenderer.DrawText(g, s, font, new Rectangle(x + 1, y + 1, len, 14), i == row && j == col ? Color.Gold : Color.White, TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                        }
                    }

                g.DrawRectangle(edge, 3, 3, (int)Math.Round(cols * pitch), (int)Math.Round(rows * pitch));
                if (col >= 0 && col < cols && row >= 0 && row < rows)
                    using (var p = new Pen(Color.Gold, 3))
                        g.DrawRectangle(p, 5 + (int)Math.Round(col * pitch), 5 + (int)Math.Round(row * pitch), (int)pitch - 4, (int)pitch - 4);
                if (aim.X >= 0 && aim.X < cols && aim.Y < rows)
                    using (var targetPen = new Pen(Color.FromArgb(93, 220, 255), 3))
                        g.DrawRectangle(targetPen, 6 + (int)(aim.X * pitch), 6 + (int)(aim.Y * pitch), (int)pitch - 6, (int)pitch - 6);
                if (!marking && field != 0)
                    TextRenderer.DrawText(g, (english ? " Field " : " Поле ") + field + " ", Font, new Point(5, 5 + (int)(rows * pitch) - 22), Color.White, Color.FromArgb(17, 62, 54));
                if (marking)
                    TextRenderer.DrawText(g, english ? "F4   Bottom right" : "F4   Нижний правый угол", Font, new Point(5, 20), Color.White, Color.DarkSlateGray);
            }
        }
    }

    Board grid = new Board();
    bool enabledGrid, marking;
    int gx, gy;
    double cell = 46.3;
    IntPtr game;
    PointF start;
    Point first;
    bool[] gp = new bool[4];
    long refresh;
    bool Discord(IntPtr handle)
    {
        uint pid;
        GetWindowThreadProcessId(handle, out pid);
        if (pid == 0)
            return false;
        try
        {
            using (var p = Process.GetProcessById((int)pid))
            {
                string n = p.ProcessName.ToLowerInvariant();
                return n == "discord" || n == "discordcanary" || n == "discordptb" || n == "discorddevelopment";
            }
        }
        catch
        {
            return false;
        }
    }

    void Align(IntPtr win)
    {
        Rect r;
        if (!GetWindowRect(win, out r))
            return;
        game = win;
        gx = gy = 0;
        marking = false;
        start = new PointF((r.r - r.l) / 2f + 216 - (float)cell / 2, (r.b - r.t) / 2f + 27 - (float)cell / 2);
        refresh = 0;
    }

    bool tracking;
    int lastX, lastY;
    long seen;
    Bitmap frame;
    byte[] pixels;
    int[] xs, ys;
    static double Edge(int[] v, int pos, int dir)
    {
        if (pos < 19 || pos >= v.Length - 19)
            return 0;
        double value = 0;
        for (int k = 2; k < 19; k += 2)
            value += v[pos + dir * k] - v[pos - dir * k];
        return Math.Max(0, value / 9);
    }

    static int Measure(int[] profile, int player, int previous)
    {
        int result = 0;
        double best = 0;
        var starts = new List<int>();
        var ends = new List<int>();
        for (int i = 20; i < profile.Length - 20; i++)
        {
            int dir = i < player ? -1 : 1;
            double peak = Edge(profile, i, dir);
            if (peak < 19 || peak < Edge(profile, i - 1, dir) || peak <= Edge(profile, i + 1, dir))
                continue;
            if (dir < 0)
                starts.Add(i);
            else
                ends.Add(i);
        }

        foreach (int a in starts)
            foreach (int b in ends)
            {
                int span = b - a;
                if (span < 260 || span > 1100)
                    continue;
                double pitch = span * .1;
                double left = Edge(profile, a, -1), right = Edge(profile, b, 1);
                double balance = Math.Min(left, right);
                double score = balance * 2 + Math.Min(160, left + right);
                bool divider = false;
                foreach (int end in ends)
                    if (end < b - 28 && Edge(profile, end, 1) > Math.Max(28, right * .43))
                        divider = true;
                foreach (int start in starts)
                    if (start > a + 28 && Edge(profile, start, -1) > Math.Max(28, left * .43))
                        divider = true;
                if (divider)
                    score *= .25;
                score /= 1 + span / 1500.0;
                double offset = (player - a) / pitch;
                if (Math.Abs(offset - Math.Floor(offset) - .5) > .23)
                    score *= .12;
                int plank=(int)Math.Round(pitch);
                if (Edge(profile,a-plank,1)>19) score*=1.6;
                if (Edge(profile,b+plank,-1)>19) score*=1.6;
                if (Math.Abs(previous - span) < 5)
                    score *= 1.30;
                if (score > best)
                {
                    best = score;
                    result = span;
                }
            }

        return result;
    }

    int Match(int[] v, int size, int player, int old, bool locked, int minimum)
    {
        double max = 0;
        int best = int.MinValue;
        int begin = locked ? old - size / 2 : player - size - 85, finish = locked ? old + size / 2 : player + 85;
        begin = Math.Max(begin, player - size + 1);
        finish = Math.Min(finish, player - 1);
        for (int i = begin; i <= finish; i++)
        {
            double a = Edge(v, i, -1), b = Edge(v, i + size, 1);
            double score = a + b + Math.Min(a, b) * .7;
            if (score < minimum)
                continue;
            double off = (player - i) * 10.0 / size;
            if (Math.Abs(off - Math.Floor(off) - 0.5) > 0.21)
                score *= 0.29;
            score /= 1 + Math.Abs(i - (locked ? old : player - size / 2)) / (locked ? 450.0 : 550.0);
            if (score > max)
            {
                best = i;
                max = score;
            }
        }

        return best;
    }

    bool Detect(Rect r, out int left, out int top)
    {
        left = top = 0;
        if (!ReadHud(r,true)) return false;
        int ww = frame.Width, hh = frame.Height;
        int px=hudX, py=worldY, x0=0, y0=0;
        Array.Clear(xs, 0, ww);
        Array.Clear(ys, 0, hh);
        for (int y = headerY+20; y < bagY; y++)
        {
            for (int x = Math.Max(0,px-1100) + y % 4; x < Math.Min(ww,px+1100); x += 4)
            {
                int k = 4 * (y * ww + x), red = pixels[k + 2], green = pixels[k + 1], blue = pixels[k];
                if (Boardwalk(red,green,blue))
                {
                    if (Math.Abs(x-px)>215 || y<bagY-168 || y>bagY-33) xs[x]++;
                    ys[y]++;
                }
            }
        }

        // Each scanline samples one column in four. Remove the phase bias
        // before scoring edges, especially near the action panel.
        int sum=xs[0]+xs[1]+xs[2];
        for (int i=0;i<ww-3;i++)
        {
            sum+=xs[i+3];
            int raw=xs[i];
            xs[i]=(sum+2)/4;
            sum-=raw;
        }
        Array.Copy(xs,0,xs,2,ww-3);
        int measured = Measure(xs, px - x0, (int)Math.Round(cell * 10));
        if (measured>0 && Math.Abs(measured-10*cell)>5 && tracking)
        {
            int oldSpan=(int)Math.Round(cell*10);
            int oldEdge=Match(xs,oldSpan,px,lastX,true,32);
            if (oldEdge!=int.MinValue && Math.Max(Edge(xs,oldEdge,-1),Edge(xs,oldEdge+oldSpan,1))>25 &&
                (Math.Min(Edge(xs,oldEdge,-1),Edge(xs,oldEdge+oldSpan,1))>13 ||
                (Math.Abs(measured-oldSpan)>oldSpan*.20 && Match(ys,oldSpan,py+Foot,lastY,true,55)!=int.MinValue)))
                measured=oldSpan;
        }
        if (measured > 0 && (!tracking || Math.Abs(measured - 10 * cell) > 3))
        {
            tracking = false;
            cell = measured / 10.0;
        }

        int span = (int)Math.Round(10 * cell);
        bool use = tracking && clock.ElapsedMilliseconds - seen < 600;
        int u = Match(xs, span, px - x0, lastX, use, 34);
        py+=Foot;
        int v = Match(ys, span, py - y0, lastY, use, 48);
        if (u == int.MinValue || v == int.MinValue)
        {
            tracking = false;
            return false;
        }

        if (!use && (Math.Max(Edge(xs, u, -1), Edge(xs, u + span, 1)) < 21 || Math.Max(Edge(ys, v, -1), Edge(ys, v + span, 1)) < 55))
            return false;
        if (use && Math.Abs(lastX - u) <= 2)
            u = lastX;
        if (use && Math.Abs(lastY - v) <= 2)
            v = lastY;
        lastX = u;
        lastY = v;
        tracking = true;
        TraceRun("grid "+u+","+v+" pitch="+cell+" pos="+((px-u)/cell)+","+((py-v)/cell)+" side="+Which());
        seen = clock.ElapsedMilliseconds;
        left = u + x0;
        top = v + y0;
        gx = (int)Math.Floor((px - left) / cell);
        gy = (int)Math.Floor((py - top) / cell);
        return true;
    }

    int gridRequest=-1;
    void GridTick()
    {
        IntPtr win = GetForegroundWindow();
        int hot=gridRequest;
        gridRequest=-1;
        for (int i = 0; i < 4; i++)
        {
            bool d = GetAsyncKeyState(113 + i) != 0;
            if (d && !gp[i])
                hot = i;
            gp[i] = d;
        }

        Rect r;
        if (hot >= 0 && !Down(18) && !Down(17) && !Down(16) && Discord(win) && GetWindowRect(win, out r))
        {
            if (game != win)
                Align(win);
            Point m = new Point(Cursor.Position.X - r.l, Cursor.Position.Y - r.t);
            if (hot == 0)
            {
                enabledGrid = !enabledGrid;
                marking = false;
                Pop("F2", enabledGrid ? "Сетка включена" : "Сетка скрыта", enabledGrid ? "Grid on" : "Grid off", 0x8ddcff);
            }
            else if (run == null && m.X >= 0 && m.Y >= 0 && m.X < r.r - r.l && m.Y < r.b - r.t)
            {
                if (hot == 1)
                {
                    Pop("F3", "Верхний левый", "Top left", 0x8ddcff);
                    first = m;
                    start = m;
                    marking = true;
                    gx = gy = 0;
                    enabledGrid = true;
                }

                if (hot == 2)
                    Pop("F4", marking ? "Нижний правый" : "Сначала F3", marking ? "Bottom right" : "Press F3 first", 0x8ddcff);
                if (hot == 2 && marking)
                {
                    double dx = (m.X - first.X) / (double)w.Value, dy = (m.Y - first.Y) / (double)h.Value;
                    tracking = false;
                    if (dx >= 16 && dx <= 130 && Math.Abs(dx - dy) < dx * .12)
                    {
                        cell = (dx + dy) / 2;
                        marking = false;
                        Note = "Шаг сетки " + cell.ToString("0.0") + " пикс.";
                    }
                    else
                        Note = "Укажите нижний правый угол грядки.";
                }

                if (hot == 3)
                {
                    Pop("F5", "Поиск сетки", "Finding grid", 0x8ddcff);
                    Align(win);
                    enabledGrid = true;
                    tracking = false;
                }
            }

            refresh = 0;
            grid.Invalidate();
        }

        if (run != null || selling || !enabledGrid || win != game || !GetWindowRect(game, out r))
        {
            if (grid.Visible)
                grid.Hide();
            return;
        }

        if (clock.ElapsedMilliseconds < refresh)
            return;
        refresh = clock.ElapsedMilliseconds + 45;
        int c = (int)w.Value, drows = (int)h.Value;
        int left = (int)Math.Round(r.l + start.X - gx * cell) - 3, top = (int)Math.Round(r.t + start.Y - gy * cell) - 3;
        if (!marking)
        {
            int xx, yy;
            if (!Detect(r, out xx, out yy))
            {
                if (clock.ElapsedMilliseconds - seen > 130 && grid.Visible)
                    grid.Hide();
                return;
            }

            left = r.l + xx - 3;
            top = r.t + yy - 3;
        }

        var area = new Rectangle(left, top, (int)Math.Ceiling(c * cell) + 8, (int)Math.Ceiling(drows * cell) + 8);
        Rectangle clip = Rectangle.Intersect(area, marking ? Rectangle.FromLTRB(r.l,r.t,r.r,r.b) :
            Rectangle.FromLTRB(r.l, r.t+headerY+20, r.r, r.t+bagY));
        if (clip.IsEmpty)
        {
            grid.Hide();
            return;
        }

        clip.Offset(-left, -top);
        int side = marking ? 0 : Which();
        Point aim = run != null && kind == 2 && smart.Checked && !selling ? goal : new Point(-1, -1);
        if (grid.field != side || grid.aim != aim)
        {
            grid.field = side;
            grid.aim = aim;
            grid.Invalidate();
        }

        if (grid.Bounds != area || grid.cols != c || grid.rows != drows || Math.Abs(grid.pitch - cell) > .15 || grid.col != gx || grid.row != gy || grid.marking != marking || !grid.Visible)
        {
            grid.cols = c;
            grid.rows = drows;
            grid.col = gx;
            grid.row = gy;
            grid.pitch = (float)cell;
            grid.marking = marking;
            grid.Bounds = area;
            var visibleArea = new Region(clip);
            visibleArea.Exclude(new Rectangle(r.l + hudX - 250 - left, r.t + bagY - 170 - top, 500, 174));
            visibleArea.Exclude(new Rectangle(r.l + hudX + 278 - left, r.t + bagY - 34 - top, 80, 54));
            grid.Region = visibleArea;
            grid.Invalidate();
        }

        if (!grid.Visible)
            grid.Show();
    }

    CheckBox smart = new Toggle
    {
        Text = "Пропускать пустые клетки и грядки при сборе (F8)",
        AutoSize = true,
        Checked = true,
        Location = new Point(22, 59)
    };
    static int Number(Point p)
    {
        return p.Y * 10 + (p.Y % 2 == 0 ? p.X + 1 : 10 - p.X);
    }

    static bool Plant(byte[] rgb, int stride, int x, int y, double pitch)
    {
        int n = 0, green = 0, other = 0, core = 0;
        int r = (int)(pitch * .32), s = Math.Max(1, (int)(pitch / 36));
        for (int j = -r; j <= r; j += s)
            for (int i = -r; i <= r; i += s)
            {
                if (j + pitch * .5 < 16 && i + pitch * .5 < 25)
                    continue;
                int k = 4 * ((y + j) * stride + x + i);
                int b = rgb[k], g = rgb[k + 1], a = rgb[k + 2];
                n++;
                bool leaf = g > a + 9 && g > b + 12 && g >= 67;
                bool fruit = (a > 172 && g < 110 && a - g > 85) || (b > 122 && b > a + 30 && b > g + 9) || (a > 175 && g > 150 && b < 82) || (b > 133 && a > 142 && g + 22 < b);
                if (leaf)
                    green++;
                if (fruit)
                    other++;
                if ((leaf || fruit) && Math.Abs(i) < pitch * .19 && Math.Abs(j) < pitch * .19)
                    core++;
            }

        return n > 0 && core * 100 >= n * 2 && (green * 100 >= n * 6 || other * 100 >= n * 5);
    }

    CheckBox duo = new Toggle
    {
        Checked = true,
        AutoSize = true
    };
    int plot;
    // Compare the paths outside each bed. The central plank separates two soil areas.
    static int Side(byte[] rgb, int stride, int x, int y, double pitch)
    {
        int[] score = new int[2];
        for (int d = 0; d < 2; d++)
        {
            int n = 0, light = 0, dark = 0;
            for (int row = Math.Max(0, y); row < Math.Min(rgb.Length / (stride * 4), y + 10 * pitch); row += 4)
                for (int i = 13; i <= 27; i += 3)
                {
                    int col = x + (int)(pitch * (d == 0 ? -i * .1 : 10 + i * .1));
                    if (col < 0 || col >= stride)
                        continue;
                    int k = (row * stride + col) * 4, b = rgb[k], g = rgb[k + 1], r = rgb[k + 2];
                    if (r + g + b < 75)
                        continue;
                    n++;
                    if ((g > 155 && b > 132 && r > 115) || (b>111 && b>r+14 && g>80))
                        light++;
                    else if (g < 130 && b < 119 && r < 176)
                        dark++;
                }

            if (n >= 50)
                score[d] = (light - dark) * 100 / n;
        }

        int diff = score[0] - score[1];
        return diff > 45 ? 1 : diff < -45 ? 2 : 0;
    }

    int Which()
    {
        return Side(pixels, frame.Width, lastX, lastY, cell);
    }

    IEnumerable<int> ChangeField(int dest)
    {
        Point p = Point.Empty;
        int from = 0;
        tracking = false;
        for (int i = 0; i < 12; i++)
        {
            if (Locate(out p) && (from = Which()) != 0)
                break;
            yield return 115;
        }

        if (from == 0)
        {
            Stop("Не видно границ полей");
            yield break;
        }

        if (from == dest)
            yield break;
        Note = "Поле " + dest;
        Point edge = new Point(dest == 2 ? 9 : 0, p.Y);
        foreach (int ms in GoTo(edge))
            yield return ms;
        if (run == null)
            yield break;
        if (Which() != from || !SetCenter() || !Header())
        {
            Stop("Не видно границ полей");
            yield break;
        }

        for (int j = 0; j < 2; j++)
        {
            if (GetForegroundWindow() != target)
            {
                Stop("Остановлено");
                yield break;
            }

            held = (byte)(dest == 2 ? 39 : 37);
            Send(held, false);
            yield return Math.Min(75, (int)hold.Value);
            Release();
            yield return Math.Max(240, (int)delay.Value);
        }

        tracking = false;
        for (int i = 0; i < 12; i++)
        {
            if (Locate(out p) && p.Y == edge.Y && Which() == dest && p.X == (dest == 2 ? 0 : 9))
                yield break;
            yield return 105;
        }

        Stop("Не видно границ полей");
    }

    Point goal;
    int unseen;
    static int Distance(Point a, Point b)
    {
        return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }

    bool ClearTile(int dx, int dy)
    {
        Rect r;
        if (sampleFrame==null && !GetWindowRect(target, out r))
            return false;
        int margin = (int)Math.Ceiling(cell * .35);
        int half = Math.Min(580,(bagY-headerY+130)*8/9);
        return Math.Abs(dx)+margin<half-30 && dy-margin>HeaderY+32 && dy+margin<bagY-worldY-10 &&
            !(dy+margin>ActionY-107 && Math.Abs(dx)<246+margin);
    }

    bool VisibleTile(int x, int y)
    {
        int pad = (int)Math.Ceiling(cell * .34);
        return x > pad && x < frame.Width - pad && y > pad && y < frame.Height - pad && x >= lastX - 2 && y >= lastY - 2;
    }

    IEnumerable<byte> Targets(int pass)
    {
        bool[, ] done = new bool[10, 10], known = new bool[10, 10];
        int width = (int)w.Value, height = (int)h.Value;
        for (int step = 0; step <= width * height; step++)
        {
            Point here;
            int attempts=0;
            while ((!Locate(out here) || !SetCenter() || (duo.Checked && Which()!=plot)) && ++attempts<7)
                yield return 255;
            if (attempts>=7)
            {
                Stop("Не вижу грядку. Проверьте сетку.");
                yield break;
            }

            int best = int.MaxValue;
            unseen = 0;
            for (int row = 0; row < height; row++)
                for (int col = 0; col < width; col++)
                {
                    if (done[col, row])
                        continue;
                    Point p = new Point(col, row);
                    int dx = (int)Math.Round((col - here.X) * cell), dy = Foot + (int)Math.Round((row - here.Y) * cell);
                    int x = lastX + (int)((col + .5) * cell), y = lastY + (int)((row + .5) * cell);
                    if (!VisibleTile(x, y) || !ClearTile(dx, dy) || (Math.Abs(dx) < cell * .5 && dy < Foot && dy > Foot - cell * 1.6))
                    {
                        if (!known[col, row])
                            unseen++;
                        continue;
                    }

                    known[col, row] = true;
                    if (p == here)
                    {
                        if (!Ready() && !Rare())
                            continue;
                    }
                    else if (!Plant(pixels, frame.Width, x, y, cell))
                        continue;
                    int rank = pass % 2 == 0 ? Number(p) : 101 - Number(p);
                    int cost = step == 0 ? rank : Distance(here, p) * 120 + rank;
                    if (cost < best)
                    {
                        best = cost;
                        goal = p;
                    }
                }

            if (best == int.MaxValue)
                yield break;
            done[goal.X, goal.Y] = true;
            yield return 0;
            for (int n = 0; n < (int)count.Value; n++)
                yield return 32;
        }
    }

    IEnumerable<int> Travel(Point p)
    {
        Point here;
        if (!Locate(out here) || !SetCenter() || (duo.Checked && Which() != plot))
        {
            Stop("Потеряна сетка");
            yield break;
        }

        if (here == p)
            yield break;
        if (Distance(here, p) == 1)
        {
            foreach (int ms in GoTo(p))
                yield return ms;
            yield break;
        }

        int dx = (int)Math.Round((p.X - here.X) * cell), dy = Foot + (int)Math.Round((p.Y - here.Y) * cell);
        int x = lastX + (int)((p.X + .5) * cell), y = lastY + (int)((p.Y + .5) * cell);
        if (!VisibleTile(x, y) || !Plant(pixels, frame.Width, x, y, cell) || !ClearTile(dx, dy) || !Header() || !ClickAt(dx, dy))
        {
            Stop("Цель закрыта. Проверьте грядку.");
            yield break;
        }

        yield return 200;
        for (int i = 0; i < 32; i++)
        {
            if (Locate(out here) && here == p)
            {
                yield return 105;
                if (Locate(out here) && here == p && (!duo.Checked || Which() == plot))
                    yield break;
            }

            yield return 85;
        }

        Stop("Не удалось дойти до №" + Number(p));
    }

    Garden()
    {
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Text = "Sproutly 1.1.1";
        Font = new Font("Segoe UI", 10);
        BackColor = fog;
        ForeColor = pine;
        DoubleBuffered = true;
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(580, 620);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.None;
        ClientSize = new Size(580, 620);
        BackColor = C(0x572714);
        using (var shape = Round(0, 0, 580, 620, 30))
            Region = new Region(shape);
        ru = Btn("RU", "RU", 351, 32, 49, 38);
        en = Btn("EN", "EN", 402, 32, 49, 38);
        ru.Click += delegate
        {
            Lang(false);
        };
        en.Click += delegate
        {
            Lang(true);
        };
        var mini = Btn("−", "−", 475, 32, 39, 38);
        ((Candy)mini).tone = 3;
        mini.Click += delegate
        {
            WindowState = FormWindowState.Minimized;
        };
        var close = Btn("×", "×", 517, 32, 39, 38);
        ((Candy)close).tone = 2;
        close.Click += delegate
        {
            Close();
        };
        int begin = Controls.Count;
        Caption("МАРШРУТ", "ROUTE", 54, 113, 197, 10, true, paper, pine);
        duo.BackColor = smart.BackColor = paper;
        Place(duo, 35, 141, 235, 26, "Оба поля (10x10)", "Both fields (10x10)");
        Place(smart, 303, 141, 243, 26, "Пропускать пустые клетки", "Skip empty tiles");
        Caption("Автофото включено. При 100/100 продаётся только урожай.", "Auto photo is on. At 100/100, only crops are sold.", 32, 172, 509, 9, false, paper, C(0x815b39));
        Caption("НАСТРОЙКИ ПОЛЯ", "FIELD SETTINGS", 54, 228, 197, 10, true, paper, pine);
        w = Input("Столбцы", "Columns", 32, 258, 1, 10, 10);
        h = Input("Ряды", "Rows", 303, 258, 1, 10, 10);
        hold = Input("Время шага, мс", "Key hold, ms", 32, 292, 15, 500, 55);
        delay = Input("Пауза, мс", "Step delay, ms", 303, 292, 50, 3000, 135);
        count = Input("Нажатий на клетку", "Actions per tile", 32, 326, 1, 30, 15);
        repeat = Input("Повтор, с (0 выкл.)", "Repeat, s (0 off)", 303, 326, 0, 3600, 0);
        Caption("КЛАВИШИ В DISCORD", "DISCORD SHORTCUTS", 54, 382, 197, 10, true, paper, pine);
        Key(0, "Старт / далее", "Start / resume");
        Key(1, "Стоп", "Stop");
        Key(2, "Выход", "Quit");
        Key(3, "Сетка", "Grid");
        Key(4, "Найти сетку", "Find grid");
        Key(5, "Собрать плод", "Pick one");
        Key(6, "Верхний левый", "Top left");
        Key(7, "Нижний правый", "Bottom right");
        Key(8, "Шаг вправо", "Step right");
        for (int i = begin; i < Controls.Count; i++)
            harvestPage.Add(Controls[i]);
        Pages();
        status = new Label
        {
            Location = new Point(34, 549),
            Size = new Size(355, 44),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            ForeColor = paper,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        Controls.Add(status);
        var b = Btn("Остановить", "Stop", 396, 548, 159, 46);
        ((Candy)b).tone = 2;
        Note = "Для сбора нажми F8 в Discord.";
        Lang(false);
        b.Click += delegate
        {
            requested=-1;
            Stop("Остановлено");
        };
        Controls.Add(b);
        timer.Interval = 10;
        timer.Tick += delegate
        {
            try
            {
                Tick();
                GridTick();
            }
            catch (Exception ex)
            {
                TraceRun(ex.ToString());
                Stop("Ошибка ввода. Сбор остановлен.");
            }
        };
        Shown += delegate
        {
            timer.Start();
        };
        FormClosing += delegate
        {
            timer.Stop();
            Bind(false);
            Stop("");
            toast.Dispose();
            grid.Dispose();
            if (frame != null)
                frame.Dispose();
        };
    }

    static IEnumerable<byte> Route(int width, int height, int presses, bool rev)
    {
        for (int i = 0; i < width * height; i++)
        {
            int pos = rev ? width * height - 1 - i : i;
            if (i > 0)
                yield return (byte)(i % width == 0 ? (rev ? 38 : 40) : (((pos / width) % 2 == 0) ^ rev ? 39 : 37));
            for (int j = 0; j < presses; j++)
                yield return 32;
        }
    }

    void Release()
    {
        if (held != 0)
        {
            Send(held, true);
            held = 0;
        }
    }

    bool paused;
    void Stop(string msg)
    {
        duo.Enabled = smart.Enabled = true;
        bool notify = run != null && msg.Length>0 && msg!="Остановлено";
        selling = false;
        paused = false;
        Release();
        run = null;
        TraceRun("stop "+msg);
        Note = msg + (returned != "" && !msg.Contains("Продаж:") ? " Возврат" + returned : "");
        if (notify) Pop(kind>=5 ? "Plant" : "F"+(kind+6),msg,Translate(msg),0xffcb78);
        foreach (Control c in Controls)
            if (c is NumericUpDown)
                c.Enabled = true;
    }

    Rectangle harvestBox;
    Bitmap ReadButton()
    {
        var b = new Bitmap(harvestBox.Width, harvestBox.Height);
        using (var g = Graphics.FromImage(b))
            if (sampleFrame==null) g.CopyFromScreen(harvestBox.Location, Point.Empty, b.Size);
            else g.DrawImageUnscaled(sampleFrame,-harvestBox.X,-harvestBox.Y);
        return b;
    }

    bool Price(Bitmap b)
    {
        int pink = 0, sharp = 0;
        for (int y = 27; y < b.Height; y++)
            for (int x = 154; x < 228; x++)
            {
                Color c = b.GetPixel(x, y);
                if (c.R > 135 && c.B > 80 && c.R > c.G + 35 && c.B > c.G + 15)
                {
                    pink++;
                    Color other = b.GetPixel(x - 2, y);
                    if (Math.Abs(c.G - other.G) + Math.Abs(c.B - other.B) + Math.Abs(c.R - other.R) > 85)
                        sharp++;
                }
            }

        if (pink < 4)
            return false;
        int border = 0;
        for (int y = 27; y < b.Height; y++)
            foreach (int x in new[]
            {
                152,
                230
            }

            )
            {
                Color c = b.GetPixel(x, y);
                if (c.R > 135 && c.B > 80 && c.R > c.G + 35 && c.B > c.G + 15)
                    border++;
            }

        return sharp >= 4 || border < 10 || pink < 600;
    }

    bool LightInk(Color c)
    {
        return c.R > 205 && c.G > 205 && c.B > 205;
    }

    bool DarkInk(Color c)
    {
        return c.R < 126 && c.G < 126 && c.B < 126;
    }

    bool whiteText;
    readonly bool[] harvestInk = new bool[384 * 44];
    bool Rare()
    {
        if (!SetCenter())
            return false;
        harvestBox = new Rectangle(center.X - 192, center.Y + ActionY - 22, 384, 44);
        using (var b = ReadButton())
            return ValidateRare(b);
    }

    bool ValidateRare(Bitmap b)
    {
        if (Price(b))
            return false;
        int dark = 0, light = 0;
        for (int y = 12; y < 33; y++)
            for (int x = 6; x < 378; x += 2)
            {
                Color c = b.GetPixel(x, y);
                if (DarkInk(c))
                    dark++;
                if (LightInk(c))
                    light++;
            }

        if ((dark < 240 || dark > 2200) && (light < 240 || light > 2200))
            return false;
        using (var mask = new Bitmap(384, 44))
        {
            for (int i = 0; i < 4; i++)
            {
                int mode = i % 2;
                if (mode == 0 && (dark < 240 || dark > 2200) || mode == 1 && (light < 240 || light > 2200))
                    continue;
                for (int y = 0; y < 44; y++)
                    for (int x = 0; x < 384; x++)
                    {
                        Color c = b.GetPixel(x, y);
                        bool ink = mode == 0 ? (i == 0 ? DarkInk(c) : Math.Max(c.R, Math.Max(c.G, c.B)) < 95) : i == 1 ? LightInk(c) : Math.Min(c.R, Math.Min(c.G, c.B)) > 232;
                        mask.SetPixel(x, y, y >= 8 && y <= 35 && x >= 3 && x < 381 && ink ? Color.Black : Color.White);
                    }

                if (SafeCollect.Approved(mask))
                {
                    whiteText = mode == 1;
                    for (int y = 8; y <= 35; y++)
                        for (int x = 3; x < 381; x++)
                        {
                            Color c = b.GetPixel(x, y);
                            harvestInk[y*384+x] = whiteText ? LightInk(c) : DarkInk(c);
                        }
                    return true;
                }
            }
        }

        return false;
    }

    bool[] BagMark()
    {
        if (!SetCenter()) return null;
        var ink=new bool[33*15];
        int n=0;
        using (var b=Cut(301,bagY-worldY-23,33,15))
            for(int y=0;y<15;y++)
                for(int x=0;x<33;x++)
                {
                    Color c=b.GetPixel(x,y);
                    if (c.R>=168 && c.G>=142 && (c.B>=125 || c.G-c.B>50))
                    {
                        ink[y*33+x]=true;
                        n++;
                    }
                }
        return n>=10 && n<220 ? ink : null;
    }

    static bool BagChanged(bool[] previous, bool[] next)
    {
        if(previous==null || next==null) return false;
        int diff=0;
        for(int i=0;i<previous.Length;i++) if (previous[i]!=next[i]) diff++;
        return diff>=5;
    }

    bool StillHarvest()
    {
        if (GetForegroundWindow() != target)
            return false;
        using (var b = ReadButton())
        {
            // The game animates the pressed label. Re-read the full text
            // if it shrinks or moves, and always reject a currency icon.
            bool same=SameHarvest(b) || ValidateRare(b);
            if(!same) TraceRun("hold label changed");
            return same;
        }
    }

    // English labels are shorter. Compare the actual text with the approved frame
    // instead of requiring ink in all four quarters of the button.
    readonly bool[] currentInk=new bool[384*44];
    bool SameHarvest(Bitmap b)
    {
        if (Price(b)) return false;
        int before=0, current=0;
        for (int y=8; y<=35; y++)
            for (int x=3; x<381; x++)
            {
                int i=y*384+x;
                Color c=b.GetPixel(x,y);
                if (harvestInk[i]) before++;
                currentInk[i]=whiteText ? LightInk(c) : DarkInk(c);
                if (currentInk[i]) current++;
            }
        if (before<250 || current<250) return false;
        // The text moves vertically when the button is depressed.
        // Match one rigid translation, never a partial label or the price row.
        for(int dy=-3;dy<=3;dy++)
        {
            int shared=0;
            for(int y=8;y<=35;y++)
                for(int x=3;x<381;x++)
                    if(harvestInk[y*384+x] && currentInk[(y+dy)*384+x]) shared++;
            if(shared*100>=85*Math.Max(before,current))
            {
                return true;
            }
        }
        return false;
    }

    bool Locate(out Point p)
    {
        p = Point.Empty;
        Rect r;
        int x, y;
        if (GetForegroundWindow() != target || !GetWindowRect(target, out r) || !Detect(r, out x, out y))
            return false;
        if (gx < 0 || gx >= 10 || gy < 0 || gy >= 10)
            return false;
        double dx = hudX - x - (gx + .5) * cell, dy = worldY + Foot - y - (gy + .5) * cell;
        if (Math.Abs(dx) > cell * .25 || Math.Abs(dy) > cell * .25)
            return false;
        p = new Point(gx, gy);
        return true;
    }

    static byte Direction(Point p, Point dest)
    {
        return (byte)(p.X > dest.X ? 37 : p.X < dest.X ? 39 : p.Y > dest.Y ? 38 : p.Y < dest.Y ? 40 : 0);
    }

    IEnumerable<int> GoTo(Point dest)
    {
        int misses = 0;
        for (int i = 0; i < 30; i++)
        {
            Point a, b;
            if (!Locate(out a) || (duo.Checked && Which()==0))
            {
                tracking = false;
                if (++misses >= 14)
                    break;
                yield return 95;
                continue;
            }

            if (a == dest)
            {
                yield return 90;
                if (Locate(out b) && b == dest)
                    yield break;
                continue;
            }

            byte k = Direction(a, dest);
            if (GetForegroundWindow() != target)
                break;
            held = k;
            Send(k, false);
            yield return Math.Min(85, (int)hold.Value);
            Release();
            yield return Math.Max(190, (int)delay.Value);
        }

        Stop("Не вижу нужную клетку. Проверьте сетку.");
    }

    IEnumerable<int> Play(int mode)
    {
        int pass = 0;
        plot = 1;
        do
        {
            int total = mode == 2 && duo.Checked ? 2 : 1;
            cells = sent = unseen = 0;
            int hidden = 0;
            for (int idx = 0; idx < total; idx++)
            {
                plot = pass % 2 == 0 ? idx + 1 : total - idx;
                goal = new Point(-1, -1);
                if (total == 2)
                {
                    foreach (int ms in ChangeField(plot))
                        yield return ms;
                    if (run == null)
                        yield break;
                }

                foreach (int ms in Harvest(mode, pass))
                    yield return ms;
                if (run == null)
                    yield break;
                hidden += unseen;
            }

            unseen = hidden;
            if (mode != 2 || repeat.Value == 0)
                yield break;
            pass++;
            Note = "Пауза перед обратным проходом";
            yield return (int)repeat.Value * 1000;
        }
        while (true);
    }

    IEnumerable<int> Harvest(int mode, int pass)
    {
        if (mode == 2 && !smart.Checked)
        {
            Note = "Иду на первую клетку";
            tracking = false;
            foreach (int wait in GoTo(Point.Empty))
                yield return wait;
            if (run == null)
                yield break;
        }

        Point expected = Point.Empty;
        unseen = 0;
        if (mode == 2 && smart.Checked)
        {
            tracking = false;
            yield return 120;
            if (!Locate(out expected))
            {
                Stop("Встаньте на грядку");
                yield break;
            }
        }

        int spaces = 0;
        bool skip = false;
        limits = 0;
        IEnumerable<byte> keys = mode == 0 ? new byte[]
        {
            32
        }

        : mode == 1 ? new byte[]
        {
            39
        }

        : smart.Checked ? Targets(pass) : Route((int)w.Value, (int)h.Value, (int)count.Value, false);
        foreach (byte k in keys)
        {
            if (k==255) { yield return 100; continue; }
            if (mode == 2 && FullColor())
            {
                foreach (int wait in Sell(expected))
                    yield return wait;
                if (run == null)
                    yield break;
                skip = false;
            }

            if (k == 0)
            {
                Note = "Иду к растению №" + Number(goal);
                foreach (int ms in Travel(goal))
                    yield return ms;
                if (run == null)
                    yield break;
                expected = goal;
                refresh = 0;
                yield return 95;
                continue;
            }

            retryCell:
                if (k == 32 && mode == 2)
                    Note = String.Format("Поле {0}, Клетка {1} из {2}", plot, smart.Checked ? Number(expected) : 1 + spaces / (int)count.Value, smart.Checked ? 100 : (int)(w.Value * h.Value));
            if (k == 32)
            {
                if (mode == 2)
                    spaces++;
                if (mode == 2 && (spaces - 1) % (int)count.Value == 0)
                {
                    skip = false;
                    cells++;
                }

                if (skip)
                    continue;
                if (!Ready())
                {
                    yield return 105;
                    if (GetForegroundWindow() != target)
                        yield break;
                    if (!Ready())
                    {
                        bool afterPhoto = false;
                        gold = false;
                        if (FindPhoto(false))
                        {
                            afterPhoto = true;
                            Note = "Открываю камеру";
                            yield return 1450;
                            if (!FindPhoto(true))
                            {
                                yield return 520;
                                if (!(Ready() && ordinary.IsEmpty) && !FindPhoto(true))
                                {
                                    Stop("Проверьте камеру вручную.");
                                    yield break;
                                }
                            }

                            Note = "Проверяю снимок";
                            yield return 2400;
                            gold = false;
                            if (!Ready() && FindPhoto(false))
                            {
                                Stop("Проверьте снимок перед сбором.");
                                yield break;
                            }
                        }

                        if (gold || !afterPhoto || !Ready())
                        {
                            bool rare = Rare();
                            if (!rare && gold)
                            {
                                yield return 180;
                                rare = Rare();
                            }

                            if (rare)
                            {
                                bool confirmed=false;
                                for (int trial=0; trial<2; trial++)
                                {
                                    yield return 95;
                                    if (!Rare() || FullColor()) break;
                                    bool[] before=BagMark();
                                    if (before==null || !StillHarvest()) break;
                                    Note = "Удерживаю сбор" + (mode==2 ? " №"+Number(expected) : "");
                                    held=32;
                                    Send(32,false);
                                    long began=clock.ElapsedMilliseconds;
                                    while(clock.ElapsedMilliseconds-began<4800)
                                    {
                                        yield return 30;
                                        if (!StillHarvest()) break;
                                    }
                                    Release();
                                    TraceRun("hold ms "+(clock.ElapsedMilliseconds-began));
                                    yield return 420;
                                    for (int check=0;check<5;check++)
                                    {
                                        if (BagChanged(before,BagMark()))
                                        {
                                            confirmed=true;
                                            sent++;
                                            TraceRun("bag changed");
                                            break;
                                        }
                                        yield return 140;
                                    }
                                    if (confirmed || FullColor() || !Rare()) break;
                                }
                                if (!confirmed && !FullColor())
                                {
                                    Stop("Сбор не подтверждён");
                                    yield break;
                                }
                                continue;
                            }
                        }

                        if (!gold && !afterPhoto)
                        {
                            skip = true;
                            continue;
                        }

                        if (!Ready())
                        {
                            skip = true;
                            continue;
                        }
                    }
                }

                sent++;
            }

            if (GetForegroundWindow() != target)
                yield break;
            if (k == 32 && OrdinaryCamera())
            {
                Note = "Фотографирую новый плод";
                yield return 1450;
                if (!FindPhoto(true))
                {
                    yield return 520;
                    if (!(Ready() && ordinary.IsEmpty) && !FindPhoto(true))
                    {
                        Stop("Проверьте камеру вручную.");
                        yield break;
                    }
                }

                yield return 1750;
                for(int wait=0;wait<22;wait++)
                {
                    if (Ready() && ordinary.IsEmpty) break;
                    yield return 220;
                }
                if (!Ready() || !ordinary.IsEmpty)
                {
                    Stop("Проверьте журнал и снимок.");
                    yield break;
                }
            }

            if (GetForegroundWindow() != target)
                yield break;
            if (k == 32 && (!Ready() || !ordinary.IsEmpty || GetForegroundWindow() != target))
                continue;
            held = k;
            Send(k, false);
            yield return k == 32 ? 65 : (int)hold.Value;
            Release();
            yield return k == 32 ? 305 : (int)delay.Value;
            if (k != 32 && mode == 2)
            {
                if (k == 39)
                    expected.X++;
                if (k == 37)
                    expected.X--;
                if (k == 40)
                    expected.Y++;
                if (k == 38)
                    expected.Y--;
                Point actual;
                if (!Locate(out actual) || actual != expected)
                {
                    yield return 135;
                    if (!Locate(out actual) || actual != expected)
                    {
                        foreach (int wait in GoTo(expected))
                            yield return wait;
                        if (run == null)
                            yield break;
                    }
                }

                refresh = 0;
                if (k == 40 || k == 38)
                    yield return 100;
            }

            if (k == 32 && mode == 2 && spaces % (int)count.Value == 0 && Ready())
            {
                if (FullColor())
                {
                    foreach (int wait in Sell(expected))
                        yield return wait;
                    if (run == null)
                        yield break;
                    if (Ready())
                    {
                        if (count.Value == 1)
                            cells--;
                        spaces--;
                        goto retryCell;
                    }
                }
                else if (count.Value >= 10)
                {
                    limits++;
                    paused = true;
                    Note = "Проверьте сумку. Клетка " + cells + ". F8 далее";
                    yield return 0;
                    foreach (int wait in GoTo(expected))
                        yield return wait;
                    if (run == null)
                        yield break;
                    if (Ready())
                    {
                        if (count.Value == 1)
                            cells--;
                        spaces--;
                        goto retryCell;
                    }
                }
            }
        }

        if (mode == 2 && FullColor())
        {
            foreach (int wait in Sell(expected))
                yield return wait;
            if (run == null)
                yield break;
        }
    }

    [DllImport("user32.dll")]
    static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint key);
    [DllImport("user32.dll")]
    static extern bool UnregisterHotKey(IntPtr h, int id);
    int pending = -1;
    bool registered;
    void Bind(bool active)
    {
        if (active == registered)
            return;
        registered = active;
        foreach (int id in new[]
        {
            0,
            2,
            5,
            6
        }

        )
        {
            if (active)
            {
                if (!RegisterHotKey(Handle, 1200 + id, (uint)(0x4000 + (id >= 5 ? 2 : 0)), (uint)(id == 0 || id == 5 ? 117 : 119)))
                    Note = "Hotkey unavailable / Клавиша занята";
            }
            else
                UnregisterHotKey(Handle, 1200 + id);
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x312 && registered)
        {
            pending = m.WParam.ToInt32() - 1200;
            return;
        }

        base.WndProc(ref m);
    }

    IntPtr prevWindow;
    int sent, cells, limits, kind;
    void Tick()
    {
        var now = GetForegroundWindow();
        if (now != prevWindow)
        {
            prevWindow = now;
            bool discord = Discord(now);
            Bind(discord);
            if (discord) lastDiscord = now;
            if (!discord) pending = -1;
        }

        int action = pending;
        if (requested >= 0)
        {
            if (now == lastDiscord && registered)
            {
                if(requested>=7) gridRequest=requested-7;
                else action=requested;
                requested = -1;
            }
            else if (clock.ElapsedMilliseconds > requestDeadline)
            {
                requested = -1;
                Note = "Перейдите в приложение Discord.";
            }
        }
        pending = -1;
        for (int i = 0; i < 5; i++)
        {
            bool d = GetAsyncKeyState(117 + i) != 0;
            if (i != 0 && i != 2 && d && !prior[i])
                action = i;
            prior[i] = d;
        }

        if (closingAt != 0)
        {
            if (clock.ElapsedMilliseconds >= closingAt)
                Close();
            return;
        }

        if (action >= 0) TraceRun("key="+action+" discord="+registered);
        if (action >= 0 && (registered || action >= 3 || run != null))
            NotifyKey(action);
        if (action == 4)
        {
            Stop("Остановлено");
            closingAt = clock.ElapsedMilliseconds + 1150;
            return;
        }

        if (run != null && Down(27))
            Pop("Esc", "Стоп", "Stopped", 0xff9078);
        if (run != null && kind >= 5 && Down(17) && !Down(27) && action != 3)
        {
            if (held != 0)
                Stop("Остановлено");
            return;
        }

        if (action == 3 || Down(27) || Down(16) || (Down(17) && action < 5) || Down(18) || Down(91) || Down(92))
        {
            if (run != null && (!paused || action == 3 || Down(27)))
                Stop("Остановлено");
            return;
        }

        if (run != null)
        {
            if (paused)
            {
                if (action == 2 && GetForegroundWindow() == target)
                {
                    paused = false;
                    due = clock.ElapsedMilliseconds + 250;
                }

                return;
            }

            if (action >= 0 || GetForegroundWindow() != target)
            {
                Stop("Остановлено. Проверьте позицию.");
                return;
            }

            if (clock.ElapsedMilliseconds < due)
                return;
            if (!run.MoveNext())
            {
                if (run == null)
                    return;
                Stop(kind==1 ? "Шаг вправо" : kind >= 5 ? "Посажено семян " + planted : kind == 2 && smart.Checked && cells == 0 ? "Нет видимых растений. Скрыто " + unseen : kind == 2 ? String.Format("Клеток: {0}    Нажатий: {1}    Продаж: {2}", cells, sent, sales) + returned + (smart.Checked && unseen > 0 ? ". Скрыто " + unseen : "") : sent > 0 ? "Нажатие выполнено" : "Нет кнопки сбора");
                return;
            }

            due = clock.ElapsedMilliseconds + run.Current;
            return;
        }

        if (action < 0) return;
        target = GetForegroundWindow();
        uint pid;
        GetWindowThreadProcessId(target, out pid);
        using (var p = Process.GetProcessById((int)pid))
        {
            string name = p.ProcessName.ToLowerInvariant();
            if (name != "discord" && name != "discordcanary" && name != "discordptb" && name != "discorddevelopment")
            {
                Note = "Перейдите в приложение Discord.";
                return;
            }
        }

        foreach (Control c in Controls)
            if (c is NumericUpDown)
                c.Enabled = false;
        if (action == 2)
        {
            tracking=false;
            if (w.Value > 10 || h.Value > 10)
            {
                Stop("Размер участка не больше 10x10.");
                return;
            }

            marking = false;
            Align(target);
        }

        duo.Enabled = smart.Enabled = false;
        Note = "Запуск";
        returned = "";
        sales = 0;
        kind = action;
        if (action >= 5)
            Page(true);
        else if (action == 2)
            Page(false);
        run = BeginAction(action).GetEnumerator();
        due = clock.ElapsedMilliseconds + 180;
    }

    IEnumerable<int> BeginAction(int action)
    {
        for(int i=0;i<5 && !SetCenter();i++) yield return 100;
        if(!SetCenter())
        {
            Stop("Открой Magic Garden");
            yield break;
        }
        foreach(int delayMs in action>=5 ? Sow(action==5) : Play(action))
            yield return delayMs;
    }

    [STAThread]
    static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        using (var g = new Garden())
        {
            for (int i = 113; i <= 121; i++)
                GetAsyncKeyState(i);
            if (args.Length == 2 && args[0] == "--inspect") return Inspect(args[1]);
            if (args.Length > 0 && args[0] == "--test")
            {
                SafeCollect.templatesOnly = Array.IndexOf(args, "--templates-only") >= 0;
                int layoutTest=TestLayout();
                if (layoutTest!=0) return layoutTest;
                for (int u = 0; u < 10; u++)
                    for (int v = 0; v < 10; v++)
                    {
                        Point p = new Point(u, v);
                        for (int i = 0; i < u + v; i++)
                        {
                            byte dir = Direction(p, Point.Empty);
                            if (dir == 37)
                                p.X--;
                            else if (dir == 38)
                                p.Y--;
                            else
                                return 20;
                        }

                        if (p != Point.Empty)
                            return 21;
                    }

                foreach (int span in new int[]
                {
                    325,
                    390,
                    463,
                    509,
                    564,
                    600,
                    675,
                    780
                }

                )
                    for (int col = 0; col < 10; col++)
                    {
                        int[] profile = new int[2100];
                        int edge = 1050 - (int)Math.Round((col + .5) * span / 10);
                        for (int j = 0; j < span / 10; j++)
                        {
                            profile[edge - 1 - j] = 92;
                            profile[edge + span + j] = 92;
                        }

                        if (Math.Abs(Measure(profile, 1050, 463) - span) > 3)
                            return 45;
                        if (edge + span * 2 + span / 5 < profile.Length)
                        {
                            for (int j = 0; j < span / 10; j++)
                                profile[edge + span * 2 + span / 10 + j] = 121;
                            if (Math.Abs(Measure(profile, 1050, 463) - span) > 3)
                                return 46;
                        }
                    }

                using (var b = new Bitmap(384, 44))
                using (var canvas = Graphics.FromImage(b))
                using (var font = new Font("Arial", 18, FontStyle.Bold, GraphicsUnit.Pixel))
                {
                    for (int x = 0; x < 384; x++)
                        using (var p = new Pen(Color.FromArgb(160 + (int)(85 * Math.Sin(x * .018)), 160 + (int)(85 * Math.Sin(x * .018 + 2)), 160 + (int)(85 * Math.Sin(x * .018 + 4)))))
                            canvas.DrawLine(p, x, 0, x, 43);
                    canvas.DrawString("Удерживайте, чтобы собрать урожай", font, Brushes.Black, 12, 10);
                    if (!g.ValidateRare(b))
                        return 52;
                    canvas.FillEllipse(Brushes.DeepPink, 190, 30, 12, 12);
                    if (g.ValidateRare(b))
                        return 53;
                    canvas.Clear(Color.Gold);
                    canvas.DrawString("Удерживайте, чтобы вырастить", font, Brushes.Black, 15, 0);
                    if (g.ValidateRare(b))
                        return 54;
                    canvas.Clear(Color.Gold);
                    canvas.DrawString("Hold to Harvest", font, Brushes.Black, 120, 10);
                    if (!g.ValidateRare(b) || !g.SameHarvest(b))
                        return 55;
                    canvas.Clear(Color.Gold);
                    canvas.DrawString("Hold to Grow", font, Brushes.Black, 120, 10);
                    if (g.SameHarvest(b) || g.ValidateRare(b))
                        return 56;
                    canvas.Clear(Color.FromArgb(70, 145, 190));
                    canvas.DrawString("Hold to Harvest", font, Brushes.White, 120, 10);
                    if (!g.ValidateRare(b) || !g.SameHarvest(b))
                        return 57;
                    canvas.Clear(Color.FromArgb(70, 145, 190));
                    canvas.DrawString("Hold to Harvest", font, Brushes.White, 120, 13);
                    if (!g.SameHarvest(b)) return 78;
                    canvas.FillEllipse(Brushes.DeepPink, 190, 30, 12, 12);
                    if (g.ValidateRare(b) || g.SameHarvest(b))
                        return 58;
                }

                if (args.Length == 2 && args[1] == "--preview")
                {
                    System.IO.Directory.CreateDirectory("assets");
                    g.StartPosition = FormStartPosition.Manual;
                    g.Location = new Point(-5000, -5000);
                    g.ShowInTaskbar = false;
                    g.Show();
                    g.timer.Stop();
                    foreach (bool lang in new[]
                    {
                        false,
                        true
                    }

                    )
                    {
                        g.Lang(lang);
                        foreach (bool seed in new[]
                        {
                            true,
                            false
                        }

                        )
                        {
                            g.Page(seed);
                            using (var view = new Bitmap(g.Width, g.Height))
                            {
                                g.DrawToBitmap(view, new Rectangle(0, 0, g.Width, g.Height));
                                view.Save("assets/" + (seed ? "plant-" : "harvest-") + (lang ? "en" : "ru") + ".png");
                            }
                        }
                    }

                    using (var preview = new Toast())
                    {
                        preview.Flash("Ctrl + F8", "Автопосадка", 0x98ed94, new Point(-5000, -5000));
                        using (var pic = new Bitmap(316, 72))
                        {
                            preview.DrawToBitmap(pic, new Rectangle(0, 0, 316, 72));
                            pic.Save("assets/notification.png");
                        }
                    }
                }

                for (int start = 1; start <= 2; start++)
                {
                    int world = start == 1 ? 4 : 15, row = 3;
                    var visited = new HashSet<int>();
                    for (int field = 1; field <= 2; field++)
                    {
                        int origin = 11 * (field - 1);
                        while (world != origin || row != 0)
                        {
                            byte arrow = Direction(new Point(world, row), new Point(origin, 0));
                            world += arrow == 37 ? -1 : arrow == 39 ? 1 : 0;
                            row += arrow == 38 ? -1 : 0;
                        }

                        foreach (byte k in Route(10, 10, 1, false))
                        {
                            if (k == 39)
                                world++;
                            if (k == 37)
                                world--;
                            if (k == 40)
                                row++;
                            if (k == 32)
                            {
                                if (world < origin || world > origin + 9 || row > 9 || !visited.Add(world + row * 21))
                                    return 58;
                            }
                        }
                    }

                    if (visited.Count != 200)
                        return 59;
                }

                foreach (int size in new[]
                {
                    32,
                    40,
                    56,
                    60,
                    78,
                    100
                }

                )
                {
                    int width = size * 25;
                    byte[] bg = new byte[width * size * 10 * 4];
                    for (int x = 0; x < width; x++)
                        for (int y = 0; y < size * 10; y++)
                        {
                            int k = 4 * (y * width + x);
                            bool path = x < size * 2 || x >= size * 23;
                            bg[k] = (byte)(path ? 180 : 60);
                            bg[k + 1] = (byte)(path ? 190 : 98);
                            bg[k + 2] = (byte)(path ? 188 : 105);
                        }

                    if (Side(bg, width, size * 2, 0, size) != 1 || Side(bg, width, size * 13, 0, size) != 2)
                        return 61;
                }

                foreach (int size in new[]
                {
                    28,
                    32,
                    40,
                    46,
                    56,
                    60,
                    78,
                    100
                }

                )
                {
                    using (var sample = new Bitmap(size, size))
                    using (var draw = Graphics.FromImage(sample))
                    {
                        draw.Clear(Color.SaddleBrown);
                        draw.FillRectangle(Brushes.DarkSlateGray, 1, 1, 23, 14);
                        draw.DrawString("100", SystemFonts.DefaultFont, Brushes.White, 1, 1);
                        for (int n = 0; n < 2; n++)
                        {
                            if (n == 1)
                                draw.FillEllipse(Brushes.ForestGreen, size / 4, size / 4, size / 2, size / 2);
                            var bits = sample.LockBits(new Rectangle(0, 0, size, size), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
                            byte[] rgb = new byte[size * size * 4];
                            Marshal.Copy(bits.Scan0, rgb, 0, rgb.Length);
                            sample.UnlockBits(bits);
                            if (Plant(rgb, size, size / 2, size / 2, size) != (n == 1))
                                return 151 + n;
                        }
                    }
                }

                int test = SafeCollect.Test();
                if (test != 0)
                    return test;
                foreach (int a in new[]
                {
                    1,
                    3,
                    10
                }

                )
                    foreach (int b in new[]
                    {
                        1,
                        4,
                        10
                    }

                    )
                    {
                        int x = 0, y = 0;
                        foreach (bool rev in new[]
                        {
                            false,
                            true
                        }

                        )
                        {
                            int[, ] visits = new int[a, b];
                            foreach (byte k in Route(a, b, 3, rev))
                            {
                                if (k == 37)
                                    x--;
                                if (k == 39)
                                    x++;
                                if (k == 40)
                                    y++;
                                if (k == 38)
                                    y--;
                                if (k == 32)
                                    visits[x, y]++;
                            }

                            foreach (int v in visits)
                                if (v != 3)
                                    return 1;
                        }

                        if (x != 0 || y != 0)
                            return 2;
                    }

                return 0;
            }

            bool first;
            using (var mutex = new System.Threading.Mutex(true, "Sproutly.Desktop.SingleInstance", out first))
            {
                if (first)
                    Application.Run(g);
                else
                    MessageBox.Show("Закройте старую версию через F10 и повторите запуск.\nPress F10 to close the previous version, then restart.", "Sproutly");
            }
        }

        return 0;
    }
}
