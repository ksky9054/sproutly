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

partial class Garden
{
    sealed class Toast : Form
    {
        readonly Stopwatch watch = new Stopwatch();
        readonly Timer fade = new Timer
        {
            Interval = 25
        };
        string key = "", caption = "";
        int shade;
        public Toast()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(316, 72);
            DoubleBuffered = true;
            BackColor = C(0x261c19);
            using (var p = Round(0, 0, 316, 72, 22))
                Region = new Region(p);
            fade.Tick += delegate
            {
                long t = watch.ElapsedMilliseconds;
                if (t >= 1650)
                {
                    fade.Stop();
                    Hide();
                    return;
                }

                if (t > 1200)
                    Opacity = .9 * (1650 - t) / 450;
            };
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
                var p = base.CreateParams;
                p.ExStyle |= 0x080800A0;
                return p;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                fade.Dispose();
            base.Dispose(disposing);
        }

        public void Flash(string code, string text, int color, Point loc)
        {
            key = code;
            caption = text;
            shade = color;
            Location = loc;
            Opacity = .90;
            watch.Restart();
            if (!Visible)
                Show();
            Invalidate();
            Update();
            fade.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Box(g, 1, 1, 313, 69, 21, 0x382a22, 0x241d1c, 0x8e7252);
            Box(g, 13, 13, 94, 44, 13, 0x493b32, 0x302721, shade);
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            using (var f = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var sm = new Font("Segoe UI", 8, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, key, f, new Rectangle(13, 13, 94, 44), C(shade), flags | TextFormatFlags.HorizontalCenter);
                TextRenderer.DrawText(g, "SPROUTLY", sm, new Rectangle(124, 11, 179, 19), C(0xffcc79), flags);
                if(TextRenderer.MeasureText(g,caption,f,Size.Empty,flags).Width<=182)
                    TextRenderer.DrawText(g, caption, f, new Rectangle(123, 29, 186, 29), Color.White, flags);
                else
                    using(var body=new Font("Segoe UI",9,FontStyle.Bold))
                        TextRenderer.DrawText(g,caption,body,new Rectangle(123,28,181,36),Color.White,
                            TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
        }
    }

    Toast toast = new Toast();
    long closingAt;
    void Pop(string key, string a, string b, int color = 0x98ed94)
    {
        var area = Screen.FromHandle(GetForegroundWindow()).WorkingArea;
        toast.Flash(key, english ? b : a, color, new Point(area.Left + 32, area.Top + area.Height / 2 - 36));
    }

    void NotifyKey(int id)
    {
        if (id == 4)
        {
            Pop("F10", "Выход", "Closing", 0xffbd73);
            return;
        }

        if (id == 3 || run != null && !paused)
        {
            Pop(id >= 5 ? "Ctrl + F" + (id == 5 ? 6 : 8) : "F" + (id + 6), "Стоп", "Stopped", 0xff9078);
            return;
        }

        if (id == 0)
            Pop("F6", "Собрать плод", "Pick one");
        if (id == 1)
            Pop("F7", "Шаг вправо", "Step right");
        if (id == 2)
            Pop("F8", paused ? "Продолжение" : "Автосбор", paused ? "Resuming" : "Harvest");
        if (id == 5)
            Pop("Ctrl + F6", "Одно семя", "Plant one");
        if (id == 6)
            Pop("Ctrl + F8", "Автопосадка", "Auto plant");
    }
}
