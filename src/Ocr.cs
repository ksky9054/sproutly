using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.RegularExpressions;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

enum Prompt { Harvest, Plant, SellCrops, FullBag, Count }

partial class SafeCollect
{
    // Match whole labels only. Never infer a sale from "Sell" or a hold from "Hold".
    static readonly string[][] labels = {
        new[] { "Удерживайте, чтобы собрать урожай", "Hold to harvest", "Hold to harvest crop", "Hold to harvest crops", "Hold to collect harvest" },
        new[] { "Посадить", "Plant" },
        new[] { "Продать культуры", "Sell crops" },
        new[] { "Больше не унести", "Bag is full", "Bag full", "Can't carry any more", "Can't carry more", "Inventory full" },
        new[] { "100", "101" }
    };

    static string Normalize(string s)
    {
        return Regex.Replace(s.ToLowerInvariant().Replace('’', '\''), @"\s+", "").TrimEnd('!', '.');
    }

    static bool Allowed(Prompt action, string text)
    {
        string key = Normalize(text);
        foreach (string label in labels[(int)action])
        {
            string expected = Normalize(label);
            if (key == expected || (action == Prompt.Harvest && key == expected.Replace(",", "")))
                return true;
        }
        return false;
    }

    static readonly Dictionary<Prompt, List<Shape>> templates = new Dictionary<Prompt, List<Shape>>();
    sealed class Shape
    {
        public int width, height, count;
        public byte[] pixels;

        public static Shape Crop(byte[] data, int w, int h)
        {
            int left = w, top = h, right = -1, bottom = -1, n = 0;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    if (data[y*w+x] != 0)
                    {
                        left = Math.Min(x, left);
                        right = Math.Max(x, right);
                        top = Math.Min(y, top);
                        bottom = Math.Max(y, bottom);
                        n++;
                    }
            if (n < 25 || bottom - top < 6 || left == 0 || right == w-1 || top == 0 || bottom == h-1)
                return null;
            var s = new Shape { width = right-left+1, height = bottom-top+1, count = n };
            s.pixels = new byte[s.width*s.height];
            for (int y = 0; y < s.height; y++)
                Array.Copy(data, (top+y)*w+left, s.pixels, y*s.width, s.width);
            return s;
        }

        public bool Matches(Shape expected)
        {
            if (Math.Abs(width-expected.width) > 2 || Math.Abs(height-expected.height) > 1)
                return false;
            int common = 0;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    if (pixels[y*width+x] != 0)
                        common += expected.pixels[(y*expected.height/height)*expected.width+x*expected.width/width];
            return common * 200 >= 88 * (count + expected.count);
        }
    }

    static IEnumerable<string> Variants(string label)
    {
        yield return label;
        if (label == "100") yield break;
        yield return label.ToUpperInvariant();
        if (label.StartsWith("Hold to ")) yield return "Hold to " + Char.ToUpperInvariant(label[8]) + label.Substring(9);
        if (label == "Sell crops") yield return "Sell Crops";
    }

    static List<Shape> Samples(Prompt action)
    {
        List<Shape> samples;
        if (templates.TryGetValue(action, out samples))
            return samples;
        samples = new List<Shape>();
        using (var b = new Bitmap(540, 42))
        using (var g = Graphics.FromImage(b))
        {
            foreach (string face in new[] { "Arial", "Segoe UI" })
                for (int size = 12; size <= 22; size++)
                using (var font = new Font(face, size, FontStyle.Bold, GraphicsUnit.Pixel))
                foreach (string label in labels[(int)action])
                foreach (string variant in Variants(label))
                foreach (int mode in action == Prompt.Harvest ? new[] {1,2,3} : new[] {0})
                {
                    bool dark = mode == 1 || mode == 2;
                    g.Clear(dark ? Color.Gold : Color.Black);
                    g.DrawString(variant, font, dark ? Brushes.Black : Brushes.White, 4, 4);
                    int w = Math.Min(b.Width, (int)g.MeasureString(variant, font).Width+12);
                    int h = b.Height;
                    var data = new byte[w*h];
                    var bits = b.LockBits(new Rectangle(0,0,w,h), System.Drawing.Imaging.ImageLockMode.ReadOnly, b.PixelFormat);
                    try
                    {
                        byte[] row = new byte[w*4];
                        for (int y = 0; y < h; y++)
                        {
                            System.Runtime.InteropServices.Marshal.Copy(bits.Scan0 + y*bits.Stride,row,0,row.Length);
                            for (int x = 0; x < w; x++)
                            {
                                int r = row[x*4+2], green = row[x*4+1], blue = row[x*4];
                                bool ink = mode == 1 ? green < 112 && r < 137 :
                                    mode == 2 ? Math.Max(r,Math.Max(green,blue)) < 126 :
                                    mode == 3 ? Math.Min(r,Math.Min(green,blue)) > 205 :
                                    r > 185 && green > 160 && blue > 160;
                                if (ink) data[y*w+x] = 1;
                            }
                        }
                    }
                    finally { b.UnlockBits(bits); }
                    Shape sample = Shape.Crop(data,w,h);
                    if (sample != null)
                        samples.Add(sample);
                }
        }
        templates[action] = samples;
        return samples;
    }

    static readonly Dictionary<string,OcrEngine> engines = new Dictionary<string,OcrEngine>();
    static string preferred = "en";
    public static bool templatesOnly;

    static string Recognize(Shape shape, string lang, int scale)
    {
        try
        {
            OcrEngine engine;
            if (!engines.TryGetValue(lang, out engine))
            {
                engine = OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language(lang));
                engines[lang] = engine;
            }
            if (engine == null)
                return "";
            int w = (shape.width+12)*scale, h = (shape.height+10)*scale;
            byte[] data = new byte[w*h];
            for (int i = 0; i < data.Length; i++)
                data[i] = 255;
            for (int y = 0; y < shape.height*scale; y++)
                for (int x = 0; x < shape.width*scale; x++)
                    if (shape.pixels[y/scale*shape.width+x/scale] != 0)
                        data[(y+5*scale)*w+x+6*scale] = 0;
            using (var sb = new SoftwareBitmap(BitmapPixelFormat.Gray8,w,h))
            {
                var buf = typeof(WindowsRuntimeBufferExtensions).GetMethod("AsBuffer", new Type[] {typeof(byte[])}).Invoke(null,new object[]{data});
                typeof(SoftwareBitmap).GetMethod("CopyFromBuffer").Invoke(sb,new object[]{buf});
                var op = engine.RecognizeAsync(sb);
                for (int i = 0; i < 100 && op.Status == Windows.Foundation.AsyncStatus.Started; i++)
                    System.Threading.Thread.Sleep(5);
                return op.Status == Windows.Foundation.AsyncStatus.Completed ? op.GetResults().Text : "";
            }
        }
        catch { return ""; }
    }

    static bool Match(Prompt action, byte[] pixels, int width, int height)
    {
        Shape shape = Shape.Crop(pixels,width,height);
        if (shape == null)
            return false;
        foreach (Shape sample in Samples(action))
            if (shape.Matches(sample))
                return true;
        if (templatesOnly)
            return false;
        foreach (string lang in new[] { preferred, preferred == "ru" ? "en" : "ru" })
        {
            string text = Recognize(shape,lang,action == Prompt.Count ? 7 : 3);
            if (Allowed(action,text))
            {
                if (action != Prompt.Count)
                    preferred = lang;
                return true;
            }
        }
        return false;
    }

    public static bool Approved(Bitmap b)
    {
        byte[] ink = new byte[b.Width*b.Height];
        int low = b.Height, high = -1, count = 0;
        for (int y = 0; y < b.Height; y++)
            for (int x = 0; x < b.Width; x++)
            {
                Color c = b.GetPixel(x,y);
                if (c.R > 140 && c.B > 80 && c.R > c.G+35 && c.B > c.G+15)
                    return false;
                if (c.G < 112 && c.R < 137)
                {
                    count++;
                    low = Math.Min(low,y);
                    high = Math.Max(high,y);
                    ink[y*b.Width+x] = 1;
                }
            }
        return count >= 250 && low >= 4 && high <= b.Height-5 && high-low <= 22 &&
            Match(Prompt.Harvest,ink,b.Width,b.Height);
    }

    public static bool ReadWhite(Bitmap b, Prompt action)
    {
        byte[] ink = new byte[b.Width*b.Height];
        for (int y = 0; y < b.Height; y++)
            for (int x = 0; x < b.Width; x++)
            {
                Color c = b.GetPixel(x,y);
                if (action == Prompt.Count ? c.R > 168 && c.G > 142 && c.B < 135 && c.G-c.B > 50
                    : c.R > 185 && c.G > 160 && c.B > 160)
                    ink[y*b.Width+x] = 1;
            }
        return Match(action,ink,b.Width,b.Height);
    }
}
