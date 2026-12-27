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
            if (sampleFrame==null) g.CopyFromScreen(center.X + dx, center.Y + dy, 0, 0, b.Size);
            else g.DrawImageUnscaled(sampleFrame,-center.X-dx,-center.Y-dy);
        return b;
    }

    bool SetCenter()
    {
        if (sampleFrame!=null) return layoutValid;
        Rect r;
        return GetForegroundWindow()==target && GetWindowRect(target,out r) && ReadHud(r,false);
    }

    bool FullColor()
    {
        if (!SetCenter())
            return false;
        using (var b = Cut(301, bagY-worldY-23, 33, 15))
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

            if(n<25 || max-min<15) return false;
            if(max-min>=20) return true;
            return SafeCollect.ReadWhite(b,Prompt.Count) || OverflowDigits(b);
        }
    }

    // 101 is narrower than 100. Require three separate groups of yellow ink.
    static bool OverflowDigits(Bitmap b)
    {
        int groups=0, width=0;
        for(int x=0;x<b.Width;x++)
        {
            int ink=0;
            for(int y=0;y<b.Height;y++)
            {
                Color c=b.GetPixel(x,y);
                if(c.R>168 && c.G>142 && c.B<135 && c.G-c.B>50) ink++;
            }
            if(ink>=1) width++;
            else if(width>0)
            {
                if(width<2 || width>8 || (groups!=1 && width>5)) return false;
                groups++;
                width=0;
            }
        }
        return groups==3 && width==0;
    }

    bool Full()
    {
        if (!FullColor())
            return false;
        using (var b = Cut(301, bagY-worldY-23, 33, 15))
        {
            issue = "Счётчик";
            if (SafeCollect.ReadWhite(b, Prompt.Count) || OverflowDigits(b))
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

        using (var b = Cut(-151, HeaderY+39, 224, 29))
        {
            return SafeCollect.ReadWhite(b, Prompt.FullBag);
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
        using (var b = Cut(-50, HeaderY-15, 236, 30))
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
        using (var b = Cut(-122, ActionY-19, 198, 37))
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
            issue = "Нет кнопки продажи";
            bool crops=SafeCollect.ReadWhite(b, Prompt.SellCrops);
            TraceRun("sell crops label "+crops);
            return crops;
        }
    }

    IEnumerable<int> Sell(Point expected)
    {
        selling = true;
        grid.Hide();
        yield return 140;
        Point a;
        issue = "Сумка";
        bool ok = Locate(out a) && a == expected && (!duo.Checked || Which() == plot) && Full() && Header() && ClickAt(122, HeaderY);
        if (ok)
        {
            Note = "Продажа урожая. Клетка " + Number(expected);
            yield return 1150;
            tracking = false;
            ok = false;
            issue = "Нет кнопки продажи";
            for (int i = 0; i < 8; i++)
            {
                if (FullColor() && Header() && Crops())
                {
                    yield return 100;
                    ok = FullColor() && Header() && Crops() && ClickAt(-12, ActionY);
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
                ok = SetCenter() && !FullColor() && Header() && ClickAt(1, HeaderY);
                if (ok)
                {
                    sales++;
                    Note = "Возвращаюсь на клетку " + Number(expected);
                    yield return 1250;
                }
            }
        }

        selling = false;
        if (!ok)
        {
            paused = true;
            Note = issue + ". В саду F8, клетка " + Number(expected);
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
