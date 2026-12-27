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
    static string Translate(string s)
    {
        return s.Replace("Нет видимых пустых клеток","No visible empty tiles").Replace("Выбери семена в сумке","Select seeds in the bag").Replace("Иду на пустую клетку №","Moving to empty tile #").Replace("Шаг вправо","Step right").Replace("Сбор не подтверждён","Harvest unconfirmed").Replace("Удерживаю сбор","Holding to harvest").Replace("Открой Magic Garden", "Open Magic Garden").Replace("Посажено семян ", "Seeds planted ").Replace("Выбери семена на пустой клетке", "Select seeds on an empty tile").Replace("Приблизь камеру и проверь поле", "Zoom in and check the field").Replace("Проверь семена", "Check seeds").Replace("Для сбора нажми F8 в Discord.", "Press F8 in Discord to harvest.").Replace("Не видно границ полей", "Cannot identify field boundaries").Replace("Шаг сетки ", "Grid spacing ").Replace(" пикс.", " px").Replace("Укажите нижний правый угол грядки.", "Select the bottom right corner.").Replace("Не вижу грядку. Проверьте сетку.", "Field not found. Check the grid.").Replace("Потеряна сетка", "Grid lost").Replace("Цель закрыта. Проверьте грядку.", "Target obscured. Check the field.").Replace("Не удалось дойти до №", "Could not reach #").Replace("Не вижу нужную клетку. Проверьте сетку.", "Tile not found. Check the grid.").Replace("Возврат", "Return").Replace("Счётчик", "Counter").Replace("Кнопка", "Button").Replace("Сумка", "Bag").Replace("Продажа урожая. Клетка ", "Selling crops. Tile ").Replace("Нет кнопки продажи", "Sell button missing").Replace("Проверьте продажу или снимок", "Check the sale or photo").Replace("Возвращаюсь на клетку ", "Returning to tile ").Replace("В саду F8, клетка ", "Press F8 in garden, tile ").Replace("Иду на первую клетку", "Moving to tile #1").Replace("Встаньте на грядку", "Stand on a field").Replace("Иду к растению №", "Moving to plant #").Replace("Поле ", "Field ").Replace("Клетка ", "Tile ").Replace(" из ", " of ").Replace("Открываю камеру", "Opening camera").Replace("Проверьте камеру вручную.", "Check the camera.").Replace("Проверяю снимок", "Checking photo").Replace("Проверьте снимок перед сбором.", "Check the photo before picking.").Replace("Удерживаю пробел на клетке ", "Holding Space on tile ").Replace("Фотографирую новый плод", "Taking a crop photo").Replace("Проверьте журнал и снимок.", "Check the journal and photo.").Replace("Проверьте сумку", "Check bag").Replace("F8 далее", "F8 to resume").Replace("Пауза перед обратным проходом", "Waiting for the next pass").Replace("Остановлено. Проверьте позицию.", "Stopped. Check position.").Replace("Остановлено", "Stopped").Replace("Нет видимых растений", "No visible crops").Replace("Скрыто", "Hidden").Replace("Клеток:", "Tiles").Replace("Нажатий:", "Actions").Replace("Продаж:", "Sales").Replace("Нажатие выполнено", "Action completed").Replace("Нет кнопки сбора", "No harvest button").Replace("Перейдите в приложение Discord.", "Switch to Discord.").Replace("Размер участка не больше 10x10.", "Maximum field size is 10x10.").Replace("Запуск", "Starting").Replace("Ошибка ввода. Сбор остановлен.", "Input error. Harvest stopped.");
    }

    static bool english;
    static Color C(int rgb)
    {
        return Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
    }

    static Color pine = C(0x54301e), mint = C(0x339845), fog = C(0xffedc4), paper = C(0xfff2d4);
    static GraphicsPath Round(int x, int y, int w, int h, int r)
    {
        int d = Math.Min(Math.Min(w, h), r * 2);
        var p = new GraphicsPath();
        p.AddArc(x, y, d, d, 180, 90);
        p.AddArc(x + w - d, y, d, d, 270, 90);
        p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        p.AddArc(x, y + h - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    static void Box(Graphics g, int x, int y, int w, int h, int radius, int a, int b, int edge)
    {
        using (var path = Round(x, y, w, h, radius))
        using (var br = new LinearGradientBrush(new Rectangle(x, y, w, h + 1), C(a), C(b), 90f))
        {
            g.FillPath(br, path);
            if (edge >= 0)
                using (var pen = new Pen(C(edge), 1.6f))
                    g.DrawPath(pen, path);
        }
    }

    static void Oval(Graphics g, int color, int x, int y, int w, int h)
    {
        using (var br = new SolidBrush(C(color)))
            g.FillEllipse(br, x, y, w, h);
    }

    static void DrawSprout(Graphics g)
    {
        using (var stream = typeof(Garden).Assembly.GetManifestResourceStream("sproutly.png"))
        using (var img = Image.FromStream(stream))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(img, 17, 7, 88, 88);
        }
    }

    sealed class Candy : Button
    {
        public int tone;
        bool hover, down;
        public Candy()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            BackColor = Color.Transparent;
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hover = down = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            down = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            down = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var saved = g.Save();
            g.TranslateTransform(-Left, -Top);
            InvokePaint(Parent, new PaintEventArgs(g, Bounds));
            g.Restore(saved);
            int w = Width - 4, h = Height - 6, y = down ? 4 : 1, r = Math.Min(16, h / 2);
            int top = tone == 1 ? 0x66ce43 : tone == 2 ? 0xff6353 : tone == 3 ? 0x53bdf6 : 0xffe49b;
            int bottom = tone == 1 ? 0x299438 : tone == 2 ? 0xd72c29 : tone == 3 ? 0x167bc3 : 0xf9ba4b;
            int shadow = tone == 1 ? 0x1c622d : tone == 2 ? 0x972620 : tone == 3 ? 0x13588d : 0xa95920;
            Box(g, 2, 4, w, h, r, shadow, shadow, 0x602810);
            Box(g, 2, y, w, h, r, top, bottom, shadow);
            using (var path = Round(3, y + 1, w - 2, h - 3, r - 1))
            using (var pen = new Pen(Color.FromArgb(hover || Focused ? 240 : 95, 255, 255, 223), 1.6f))
                g.DrawPath(pen, path);
            var f = TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
            if (tone != 0)
                TextRenderer.DrawText(g, Text, Font, new Rectangle(2, y + 1, w, h), C(shadow), f);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(2, y, w, h), tone == 0 ? pine : Color.White, f);
        }
    }

    sealed class Toggle : CheckBox
    {
        public Toggle()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(paper);
            Box(g, 1, 2, 36, 21, 11, Checked ? 0x229437 : 0xad804b, Checked ? 0x73c937 : 0xe1b875, Checked ? 0x317528 : 0x926338);
            int x = Checked ? 18 : 3;
            Oval(g, 0x996c39, x, 5, 17, 17);
            Oval(g, 0xfff9df, x, 4, 17, 17);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(43, 0, Width - 43, Height), pine, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine);
            if (Focused)
                ControlPaint.DrawFocusRectangle(g, new Rectangle(42, 1, Width - 43, Height - 2));
        }
    }

    sealed class Stepper : NumericUpDown
    {
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            foreach (Control c in Controls)
                if (c is TextBox)
                    c.SetBounds(0, 0, Width, Height);
                else
                {
                    c.Visible = false;
                    c.SetBounds(-50, 0, 1, 1);
                }
        }
    }

    Dictionary<Control, string[]> copy = new Dictionary<Control, string[]>();
    Button ru, en;
    void Place(Control c, int x, int y, int width, int height, string a, string b)
    {
        c.AutoSize = false;
        c.SetBounds(x, y, width, height);
        c.Text = a;
        Controls.Add(c);
        copy[c] = new[]
        {
            a,
            b
        };
    }

    Label Caption(string a, string b, int x, int y, int width, int size, bool bold, Color bg, Color fg)
    {
        var l = new Label
        {
            Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
            BackColor = bg,
            ForeColor = fg,
            TextAlign = ContentAlignment.MiddleLeft
        };
        Place(l, x, y, width, 26, a, b);
        return l;
    }

    Button Btn(string a, string b, int x, int y, int width, int height)
    {
        var t = new Candy
        {
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        t.FlatAppearance.BorderSize = 0;
        Place(t, x, y, width, height, a, b);
        using (var p = Round(1, 0, width - 2, height - 1, Math.Min(17, height / 2)))
            t.Region = new Region(p);
        return t;
    }

    NumericUpDown Input(string a, string b, int x, int y, int min, int max, int value)
    {
        Caption(a, b, x, y, 143, 9, false, paper, pine);
        var n = new Stepper
        {
            Minimum = min,
            Maximum = max,
            Value = value,
            BorderStyle = BorderStyle.None,
            ForeColor = pine,
            BackColor = C(0xffe6b2),
            TextAlign = HorizontalAlignment.Center,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        n.SetBounds(x + 174, y + 4, 52, 18);
        n.Region = new Region(new Rectangle(0, 0, 36, 19));
        Controls.Add(n);
        var minus = Btn("−", "−", x + 142, y - 2, 29, 31);
        var plus = Btn("+", "+", x + 213, y - 2, 29, 31);
        minus.Click += delegate
        {
            if (n.Enabled)
                n.DownButton();
        };
        plus.Click += delegate
        {
            if (n.Enabled)
                n.UpButton();
        };
        n.EnabledChanged += delegate
        {
            minus.Enabled = plus.Enabled = n.Enabled;
        };
        return n;
    }

    void Key(int i, string a, string b)
    {
        int x = 34 + i % 3 * 177, y = 417 + i / 3 * 35;
        int k = new int[]
        {
            8,
            9,
            10,
            2,
            5,
            6,
            3,
            4,
            7
        }[i];
        var l = Caption("F" + k, "F" + k, x, y, 39, 9, true, C(0x2877ad), Color.White);
        using (var p = Round(0, 0, 39, 26, 9))
            l.Region = new Region(p);
        l.TextAlign = ContentAlignment.MiddleCenter;
        var text = Caption(a, b, x + 44, y, 126, 9, false, paper, pine);
        if (k == 8 || k == 6 || k == 7 || k == 9 || k == 10)
            ConnectAction(l,text,k-6);
        else if(k==2 || k==5)
            ConnectAction(l,text,7+k-2);
    }

    string raw = "";
    string Note
    {
        set
        {
            if (value != raw) TraceRun(value);
            raw = value;
            status.Text = seedView && value.StartsWith("Для сбора нажми") ? (english ? "Press Ctrl + F8 to start planting" : "Нажми Ctrl + F8 для посадки") : english ? Translate(value) : value;
        }
    }

    void Lang(bool eng)
    {
        english = eng;
        foreach (var pair in copy)
            pair.Key.Text = pair.Value[eng ? 1 : 0];
        ((Candy)ru).tone = eng ? 0 : 1;
        ((Candy)en).tone = eng ? 1 : 0;
        ru.Invalidate();
        en.Invalidate();
        Note = raw;
        grid.Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Box(g, 2, 2, 575, 615, 28, 0xffcb65, 0xac5424, 0x552613);
        Box(g, 7, 7, 565, 602, 23, 0xcb7633, 0x8c431d, 0x753210);
        var state = g.Save();
        using (var path = Round(9, 9, 561, 598, 21))
            g.SetClip(path);
        var rnd = new Random(8);
        for (int y = 12; y < 618; y += 43)
        {
            using (var pen = new Pen(C(0x85401b), 2))
                g.DrawLine(pen, 0, y, 580, y);
            for (int i = 0; i < 34; i++)
            {
                int u = rnd.Next(-60, 562), v = y + rnd.Next(3, 40);
                using (var pen = new Pen(Color.FromArgb(42, i % 2 == 0 ? C(0xffcd6c) : C(0x582504)), rnd.Next(1, 4)))
                    g.DrawBezier(pen, u, v, u + 23, v - 7, u + 41, v + 8, u + 94, v);
            }
        }

        g.Restore(state);
        foreach (var r in new[]
        {
            new Rectangle(17, 100, 546, 109),
            new Rectangle(17, 218, 546, 146),
            new Rectangle(17, 373, 546, 158)
        }

        )
        {
            Box(g, r.X, r.Y + 4, r.Width, r.Height, 21, 0x803b14, 0x783113, 0x672c0d);
            Box(g, r.X, r.Y, r.Width, r.Height, 21, 0xffedb5, 0xf2bc68, 0x8a4218);
            Box(g, r.X + 4, r.Y + 4, r.Width - 8, r.Height - 9, 17, 0xfff2d4, 0xfff2d4, 0xfffcde);
        }

        foreach (int y in new[]
        {
            126,
            241,
            395
        }

        )
        {
            Box(g, 35, y - 6, 12, 12, 6, 0xffeb78, 0xffa52f, 0xa65c19);
            using (var line = new Pen(C(0xe4c28a), 1))
                g.DrawLine(line, 254, y, 538, y);
        }

        foreach (int y in new[]
        {
            258,
            292,
            326
        }

        )
            foreach (int x in new[]
            {
                32,
                303
            }

            )
                if (!seedView || y == 326 && x == 32)
                    Box(g, x + 144, y - 2, 96, 29, 14, 0xe5bc7e, 0xffebba, 0xb87a3d);
        Box(g, 19, 545, 542, 51, 19, 0x693312, 0x82421c, 0xe79a49);
        DrawSprout(g);
        using (var p = new GraphicsPath())
        using (var font = new FontFamily("Segoe UI"))
        {
            p.AddString("Sproutly", font, (int)FontStyle.Bold, 36, new Point(107, 9), StringFormat.GenericDefault);
            using (var pen = new Pen(C(0x642709), 5)
            {
                LineJoin = LineJoin.Round
            }

            )
                g.DrawPath(pen, p);
            using (var br = new LinearGradientBrush(new Point(0, 22), new Point(0, 47), C(0xfffce0), C(0xffd051)))
                g.FillPath(br, p);
        }
    }

    Point drag;
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && e.Y < 100)
        {
            drag = e.Location;
            Capture = true;
        }
        else
            drag = Point.Empty;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!drag.IsEmpty && e.Button == MouseButtons.Left && Capture)
            Location = new Point(Left + e.X - drag.X, Top + e.Y - drag.Y);
    }

    List<Control> harvestPage = new List<Control>(), seedPage = new List<Control>();
    Candy cropsTab, seedsTab;
    NumericUpDown seedLimit;
    bool seedView;
    void Page(bool sow)
    {
        seedView = sow;
        foreach (Control c in harvestPage)
            c.Visible = !sow;
        foreach (Control c in seedPage)
            c.Visible = sow;
        cropsTab.tone = sow ? 0 : 1;
        seedsTab.tone = sow ? 1 : 0;
        cropsTab.Invalidate();
        seedsTab.Invalidate();
        if (status != null)
            Note = raw;
        Invalidate();
    }

    void Pages()
    {
        cropsTab = (Candy)Btn("Сбор", "Harvest", 98, 56, 107, 36);
        seedsTab = (Candy)Btn("Посадка", "Planting", 209, 56, 113, 36);
        cropsTab.Click += delegate
        {
            Page(false);
        };
        seedsTab.Click += delegate
        {
            Page(true);
        };
        int start = Controls.Count;
        Caption("АВТОПОСАДКА", "AUTO PLANT", 54, 113, 197, 10, true, paper, pine);
        Caption("Сажаем выбранные семена на текущем поле", "Plant selected seeds on the current field", 34, 140, 494, 10, true, paper, pine);
        Caption("Без покупки семян, продажи или ускорения роста", "No buying, selling or boosting", 34, 169, 494, 10, false, paper, pine);
        Caption("ПОРЯДОК ПОСАДКИ", "PLANTING STEPS", 54, 228, 197, 10, true, paper, pine);
        Caption("1. Встань на грядку и выбери семена в сумке.", "1. Stand on the field and select seeds in the bag.", 34, 258, 506, 10, false, paper, pine);
        Caption("2. Ctrl + F8 найдёт ближайшие свободные клетки.", "2. Ctrl + F8 finds the nearest empty tiles.", 34, 289, 506, 10, false, paper, pine);
        seedLimit = Input("Лимит семян", "Seed limit", 32, 326, 1, 100, 10);
        Caption("За один запуск", "Per run", 304, 326, 204, 9, true, paper, pine);
        Caption("КЛАВИШИ ПОСАДКИ", "PLANTING KEYS", 54, 382, 197, 10, true, paper, pine);
        string[] a =
        {
            "Посадить одно семя",
            "Засеять свободные клетки",
            "Остановить"
        }, b =
        {
            "Plant one seed",
            "Plant empty tiles",
            "Stop"
        };
        for (int i = 0; i < 3; i++)
        {
            string key = i == 0 ? "Ctrl + F6" : i == 1 ? "Ctrl + F8" : "F9";
            var l = Caption(key, key, 34, 417 + i * 35, 96, 10, true, C(0x2877ad), Color.White);
            l.TextAlign = ContentAlignment.MiddleCenter;
            var text = Caption(a[i], b[i], 146, 417 + i * 35, 376, 10, false, paper, pine);
            ConnectAction(l,text,i==0 ? 5 : i==1 ? 6 : 3);
        }

        for (int i = start; i < Controls.Count; i++)
            seedPage.Add(Controls[i]);
        Page(false);
    }
}
