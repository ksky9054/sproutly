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
    bool selling;
    int sales;
    string returned = "";
    Point center;
    string issue;
    Bitmap Cut(int dx, int dy, int width, int height)
    {
        var b = new Bitmap(width, height);
        using (var g = Graphics.FromImage(b))
            g.CopyFromScreen(center.X + dx, center.Y + dy, 0, 0, b.Size);
        return b;
    }

    bool SetCenter()
    {
        Rect r;
        if (GetForegroundWindow() != target || !GetWindowRect(target, out r) || r.r - r.l < 1160 || r.b - r.t < 760)
            return false;
        center = new Point((r.l + r.r) / 2 + 216, (r.t + r.b) / 2);
        return true;
    }

    bool FullColor()
    {
        if (!SetCenter())
            return false;
        using (var b = Cut(301, 276, 33, 15))
        {
            int n = 0, min = 33, max = 0;
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                {
                    Color c = b.GetPixel(x, y);
                    if (c.R > 168 && c.G > 142 && c.B < 135 && c.G - c.B > 50)
                    {
                        n++;
                        min = Math.Min(min, x);
                        max = Math.Max(max, x);
                    }
                }

            return n >= 38 && max - min >= 20;
        }
    }

    bool Full()
    {
        if (!FullColor())
            return false;
        using (var b = Cut(301, 276, 33, 15))
        {
            string s = SafeCollect.ReadWhite(b, true);
            issue = "Счётчик «" + s + "»";
            if (s == "100")
                return true;
            int[] hits = new int[3];
            int matches = 0;
            for (int y = 1; y < 14; y++)
                for (int x = 5; x < 29; x++)
                {
                    Color c = b.GetPixel(x, y);
                    if (c.R > 168 && c.G > 142 && c.B < 135 && c.G - c.B > 50)
                    {
                        hits[(x - 5) / 8]++;
                        if (x >= 11 && x <= 19)
                        {
                            Color d = b.GetPixel(x + 8, y);
                            if (d.R > 168 && d.G > 142 && d.B < 135 && d.G - d.B > 50)
                                matches++;
                        }
                    }
                }

            if (hits[0] >= 10 && hits[1] >= 18 && hits[2] >= 18 && matches >= 13)
                return true;
        }

        using (var b = Cut(-151, -290, 224, 29))
        {
            string s = SafeCollect.ReadWhite(b, false);
            return s.StartsWith("большенеунести");
        }
    }

    bool ClickAt(int dx, int dy)
    {
        Point p = new Point(center.X + dx, center.Y + dy);
        if (GetForegroundWindow() != target || GetAncestor(WindowFromPoint(p), 2) != target || Down(120) || Down(27))
            return false;
        Cursor.Position = p;
        if (GetForegroundWindow() != target || Cursor.Position != p)
            return false;
        mouse_event(6, 0, 0, 0, UIntPtr.Zero);
        return true;
    }

    bool Header()
    {
        using (var b = Cut(-50, -344, 236, 30))
        {
            int red = 0, greenCount = 0;
            for (int x = 0; x < b.Width; x += 3)
                for (int y = 0; y < 30; y += 3)
                {
                    Color c = b.GetPixel(x, y);
                    if (x < 99 && c.G > 65 && c.G > c.R + 39 && c.G > c.B + 20)
                        greenCount++;
                    if (x > 110 && c.R > 145 && c.R > c.B + 75 && c.R > c.G + 75)
                        red++;
                }

            return red > 180 && greenCount > 125;
        }
    }

    bool Crops()
    {
        using (var b = Cut(-122, 216, 198, 37))
        {
            int n = 0;
            for (int x = 0; x < b.Width; x += 4)
                for (int y = 0; y < b.Height; y += 4)
                {
                    Color c = b.GetPixel(x, y);
                    if (c.R > 130 && c.R > c.G + 75 && c.R > c.B + 75)
                        n++;
                }

            if (n < 270)
                return false;
            string s = SafeCollect.ReadWhite(b, false);
            issue = "Кнопка «" + s + "»";
            return s == "продатькультуры";
        }
    }

    IEnumerable<int> Sell(Point expected)
    {
        selling = true;
        grid.Hide();
        yield return 140;
        Point a;
        issue = "Сумка";
        bool ok = Locate(out a) && a == expected && (!duo.Checked || Which() == plot) && Full() && Header() && ClickAt(122, -329);
        if (ok)
        {
            Note = "Продажа урожая • клетка " + cells;
            yield return 1150;
            tracking = false;
            ok = false;
            issue = "Нет кнопки продажи";
            for (int i = 0; i < 8; i++)
            {
                if (FullColor() && Header() && Crops())
                {
                    yield return 100;
                    ok = FullColor() && Header() && Crops() && ClickAt(-12, 236);
                    break;
                }

                yield return 280;
            }

            if (ok)
            {
                issue = "Проверьте продажу или снимок";
                yield return 1400;
                for (int i = 0; i < 10 && FullColor(); i++)
                    yield return 250;
                ok = SetCenter() && !FullColor() && Header() && Crops() && ClickAt(1, -329);
                if (ok)
                {
                    sales++;
                    Note = "Возвращаюсь на клетку " + cells;
                    yield return 1250;
                }
            }
        }

        selling = false;
        if (!ok)
        {
            paused = true;
            Note = issue + " • В саду F8, клетка " + cells;
            yield return 0;
        }

        tracking = false;
        if (duo.Checked)
        {
            foreach (int ms in ChangeField(plot))
                yield return ms;
            if (run == null)
                yield break;
        }

        foreach (int wait in GoTo(expected))
            yield return wait;
        if (ok && run != null)
            returned += " " + plot + "/" + (expected.Y * 10 + ((expected.Y % 2 == 0) ? expected.X + 1 : 10 - expected.X));
    }
}
