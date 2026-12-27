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
    int planted;
    int sy;
    Color[] seedMark;
    bool PlantButton(bool learn)
    {
        if (!SetCenter())
            return false;
        using (var b = Cut(-100, -45, 200, 348))
        {
            int streak = 0, mid = -1;
            for (int y = 0; y < b.Height; y++)
            {
                int ok = 0;
                for (int x = 24; x <= 176; x += 4)
                {
                    Color q = b.GetPixel(x, y);
                    if (q.G > 104 && q.G > q.R + 42 && q.G > q.B + 13)
                        ok++;
                }

                if (ok >= 12)
                {
                    if (++streak >= 42)
                    {
                        mid = y - 16;
                        break;
                    }
                }
                else
                    streak = 0;
            }

            if (mid < 25 || mid + 20 >= b.Height)
            {
                issue = " • Нет кнопки";
                return false;
            }

            using (var t = b.Clone(new Rectangle(26, mid - 17, 104, 34), b.PixelFormat))
            {
                string word = SafeCollect.ReadWhite(t, false);
                if (word != "посадить")
                {
                    issue = " [" + word + "]";
                    return false;
                }
            }

            Color[] icon = new Color[100];
            int idx = 0, diff = 0;
            for (int j = -13; j <= 14; j += 3)
                for (int i = 138; i <= 165; i += 3)
                {
                    Color c = b.GetPixel(i, mid + j);
                    icon[idx] = c;
                    if (!learn)
                    {
                        var d = seedMark[idx];
                        if (Math.Abs(c.R - d.R) + Math.Abs(c.G - d.G) + Math.Abs(c.B - d.B) > 90)
                            diff++;
                    }

                    idx++;
                }

            if (learn)
            {
                seedMark = icon;
                sy = mid - 45;
            }

            return Math.Abs(sy - (mid - 45)) <= 4 && diff <= 25;
        }
    }

    static bool Plank(Color q)
    {
        return q.R > 155 && q.G > 90 && q.R > q.G + 31 && q.G > q.B + 53 && q.B < 95;
    }

    static int Bank(int[] v, int pos, int sign, int scale)
    {
        if (pos < scale || pos >= v.Length - scale)
            return 0;
        int score = 0;
        for (int i = 2; i < scale; i += 2)
            score += v[pos + sign * i] - v[pos - sign * i];
        return score;
    }

    bool SeedTile(out Point tile)
    {
        tile = Point.Empty;
        if (!SetCenter())
            return false;
        if (sy > 178)
            return Locate(out tile);
        using (var b = Cut(-530, -320, 1060, 450))
        {
            int[] x = new int[1060], y = new int[450];
            for (int j = 0; j < 450; j += 2)
                for (int i = 0; i < 1060; i += 2)
                    if (Plank(b.GetPixel(i, j)))
                    {
                        x[i]++;
                        x[i + 1]++;
                        y[j]++;
                        y[j + 1]++;
                    }

            int best = 0;
            for (int span = 187; span <= 500; span++)
            {
                double size = span * .1;
                int sx = 0, cx = 0;
                for (int i = 0; i < 10; i++)
                {
                    int left = 530 - (int)Math.Round((i + .5) * size);
                    int a = Bank(x, left, -1, 15), z = Bank(x, left + span, 1, 15);
                    int s = a + z + Math.Min(a, z);
                    if (s > sx)
                    {
                        sx = s;
                        cx = i;
                    }
                }

                if (sx < 510)
                    continue;
                for (int j = 0; j < 10; j++)
                {
                    int top = sy + 146 - (int)Math.Round((j + .5) * size);
                    int a = Bank(y, top, -1, 15), z = Bank(y, top + span, 1, 15);
                    int s = sx + a + z + Math.Min(a, z);
                    if (Math.Max(a, z) > 185 && s > best)
                    {
                        best = s;
                        tile = new Point(cx, j);
                    }
                }
            }

            return best > 950;
        }
    }

    static Point At(int index)
    {
        int row = index / 10;
        return new Point(row % 2 == 0 ? index % 10 : 9 - index % 10, row);
    }

    IEnumerable<int> Sow(bool single)
    {
        planted = 0;
        grid.Hide();
        yield return 280;
        if (!PlantButton(true))
        {
            Stop("Выбери семена на пустой клетке");
            yield break;
        }

        Point here = Point.Empty;
        bool mapped = SeedTile(out here);
        if (!single && !mapped)
        {
            Stop("Приблизь камеру и проверь поле");
            yield break;
        }

        int origin = Number(here) - 1, miss = 0;
        for (int k = 0; k < 100; k++)
        {
            Point dest = At((origin + k) % 100);
            for (int m = 0; here != dest; m++)
            {
                if (m >= 24 || GetForegroundWindow() != target)
                {
                    Stop("Потеряна сетка");
                    yield break;
                }

                byte key = Direction(here, dest);
                Point next = new Point(here.X + (key == 37 ? -1 : key == 39 ? 1 : 0), here.Y + (key == 38 ? -1 : key == 40 ? 1 : 0));
                held = key;
                Send(key, false);
                yield return 55;
                Release();
                yield return 240;
                bool found = false;
                for (int t = 0; t < 6; t++)
                {
                    if (SeedTile(out here) && here == next)
                    {
                        found = true;
                        break;
                    }

                    yield return 110;
                }

                if (!found)
                {
                    Stop("Потеряна сетка");
                    yield break;
                }
            }

            Note = "Посажено семян " + planted + "  •  " + (k + 1) + "/100";
            if (!PlantButton(false))
            {
                if (++miss >= 100)
                    yield break;
                continue;
            }

            yield return 90;
            if (!PlantButton(false) || GetForegroundWindow() != target || !ClickAt(-25, sy))
            {
                Stop("Проверь семена");
                yield break;
            }

            yield return 650;
            if (PlantButton(false))
            {
                Stop("Проверь семена");
                yield break;
            }

            planted++;
            if (single)
            {
                Stop("Посажено семян " + planted + (mapped ? " • №" + Number(here) : ""));
                yield break;
            }

            if (planted >= seedLimit.Value)
                yield break;
        }
    }
}
