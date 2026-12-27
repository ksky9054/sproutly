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

class SafeCollect
{
    static OcrEngine engine;
    public static string result;
    public static bool Approved(Bitmap b)
    {
        result = "Проверка кнопки";
        return Check(b, 112) || Check(b, 145) || Check(b, 90);
    }

    static bool Check(Bitmap b, int limit)
    {
        try
        {
            if (engine == null)
                engine = OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("ru"));
            if (engine == null)
                return false;
            int width = b.Width, height = b.Height;
            byte[] data = new byte[width * height * 9];
            int low = height, high = -1, ink = 0;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    Color c = b.GetPixel(x, y);
                    if (c.R > 140 && c.B > 80 && c.R > c.G + 35 && c.B > c.G + 15)
                        return false;
                    bool dark = c.G < limit && c.R < limit + 25;
                    if (dark)
                    {
                        ink++;
                        low = Math.Min(low, y);
                        high = Math.Max(high, y);
                    }

                    for (int j = 0; j < 3; j++)
                        for (int i = 0; i < 3; i++)
                            data[(3 * y + j) * width * 3 + 3 * x + i] = dark ? (byte)0 : (byte)255;
                }

            result = "Границы текста " + low + "-" + high;
            if (ink < 350 || low < 4 || high > height - 5 || high - low > 22)
                return false;
            using (var sb = new SoftwareBitmap(BitmapPixelFormat.Gray8, width * 3, height * 3))
            {
                var buf = typeof(WindowsRuntimeBufferExtensions).GetMethod("AsBuffer", new Type[] { typeof(byte[]) }).Invoke(null, new object[] { data });
                typeof(SoftwareBitmap).GetMethod("CopyFromBuffer").Invoke(sb, new object[] { buf });
                var op = engine.RecognizeAsync(sb);
                for (int i = 0; i < 150 && op.Status == Windows.Foundation.AsyncStatus.Started; i++)
                    System.Threading.Thread.Sleep(10);
                if (op.Status != Windows.Foundation.AsyncStatus.Completed)
                    return false;
                string words = op.GetResults().Text;
                result = words;
                return System.Text.RegularExpressions.Regex.Replace(words.ToLowerInvariant(), @"[\s,\.]+", "") == "удерживайтечтобысобратьурожай";
            }
        }
        catch
        {
            return false;
        }
    }

    public static string ReadWhite(Bitmap b, bool digits)
    {
        try
        {
            if (engine == null)
                engine = OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("ru"));
            if (engine == null)
                return "";
            int scale = digits ? 7 : 3, width = (b.Width + 12) * scale, height = (b.Height + 10) * scale;
            byte[] data = new byte[width * height];
            for (int i = 0; i < data.Length; i++)
                data[i] = 255;
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                {
                    Color c = b.GetPixel(x, y);
                    if (digits ? c.R > 168 && c.G > 142 && c.B < 135 && c.G - c.B > 50 : c.R > 185 && c.G > 160 && c.B > 160)
                    {
                        for (int j = 0; j < scale; j++)
                            for (int i = 0; i < scale; i++)
                                data[((y + 5) * scale + j) * width + (x + 6) * scale + i] = 0;
                    }
                }

            using (var sb = new SoftwareBitmap(BitmapPixelFormat.Gray8, width, height))
            {
                var buf = typeof(WindowsRuntimeBufferExtensions).GetMethod("AsBuffer", new Type[] { typeof(byte[]) }).Invoke(null, new object[] { data });
                typeof(SoftwareBitmap).GetMethod("CopyFromBuffer").Invoke(sb, new object[] { buf });
                var op = engine.RecognizeAsync(sb);
                for (int i = 0; i < 80 && op.Status == Windows.Foundation.AsyncStatus.Started; i++)
                    System.Threading.Thread.Sleep(10);
                if (op.Status != Windows.Foundation.AsyncStatus.Completed)
                    return "";
                return System.Text.RegularExpressions.Regex.Replace(op.GetResults().Text.ToLowerInvariant(), @"\s", "");
            }
        }
        catch
        {
            return "";
        }
    }

    public static int Test()
    {
        using (var b = new Bitmap(390, 44))
        using (var g = Graphics.FromImage(b))
        using (var f = new Font("Arial", 18, FontStyle.Bold, GraphicsUnit.Pixel))
        {
            g.Clear(Color.Gold);
            g.DrawString("Удерживайте, чтобы собрать урожай", f, Brushes.Black, 12, 10);
            if (!Approved(b))
                return 31;
            g.FillEllipse(Brushes.DeepPink, 190, 30, 12, 12);
            if (Approved(b))
                return 32;
            g.Clear(Color.Gold);
            g.DrawString("Удерживайте, чтобы вырастить", f, Brushes.Black, 20, 10);
            if (Approved(b))
                return 33;
            g.DrawString("5", f, Brushes.Black, 180, 28);
            if (Approved(b))
                return 34;
            return 0;
        }
    }
}
