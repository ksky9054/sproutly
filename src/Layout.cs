using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

partial class Garden
{
    IntPtr lastDiscord;
    int requested = -1;
    long requestDeadline;

    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr window);

    [System.Diagnostics.Conditional("DIAGNOSTIC")]
    static void TraceRun(string message)
    {
        try { System.IO.File.AppendAllText(System.IO.Path.Combine(Application.StartupPath,"test.log"),DateTime.Now.ToString("HH:mm:ss.fff")+" "+message+Environment.NewLine); }
        catch (System.IO.IOException) {}
    }

    void ConnectAction(Control key, Control name, int id)
    {
        key.Cursor = name.Cursor = Cursors.Hand;
        EventHandler activate = delegate
        {
            if (id==4) { Close(); return; }
            if (id==3) { requested=-1; Stop("Остановлено"); return; }
            if (!Discord(lastDiscord))
            {
                lastDiscord=IntPtr.Zero;
                foreach (string app in new[] {"Discord","DiscordPTB","DiscordCanary","DiscordDevelopment"})
                    foreach (var proc in System.Diagnostics.Process.GetProcessesByName(app))
                    using (proc)
                    {
                        IntPtr win = proc.MainWindowHandle;
                        if (win==IntPtr.Zero) continue;
                        if (lastDiscord!=IntPtr.Zero) { Note="Перейдите в приложение Discord."; return; }
                        lastDiscord=win;
                    }
            }
            if (!Discord(lastDiscord) || !SetForegroundWindow(lastDiscord))
            {
                Note="Перейдите в приложение Discord.";
                return;
            }
            requested=id;
            requestDeadline=clock.ElapsedMilliseconds+900;
        };
        key.Click += activate;
        name.Click += activate;
    }

    // Coordinates in Discord's window, including its non-client border.
    int hudX, headerY, bagY, worldY;
    int ActionY { get { return bagY - 63 - worldY; } }
    int HeaderY { get { return headerY - worldY; } }
    int Foot { get { return (int)Math.Round(cell * .22); } }
    long layoutTime = -1000;
    Rect layoutRect;
    bool layoutValid;
    Bitmap sampleFrame;
    void CaptureFrame(Rect r)
    {
        int ww = r.r-r.l, hh = r.b-r.t;
        if (frame == null || frame.Width != ww || frame.Height != hh)
        {
            if (frame != null) frame.Dispose();
            frame = new Bitmap(ww, hh, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            pixels = new byte[ww*hh*4];
            xs = new int[ww];
            ys = new int[hh];
            tracking = false;
        }
        using (var g = Graphics.FromImage(frame))
        {
            if (sampleFrame != null) g.DrawImageUnscaled(sampleFrame, 0, 0);
            else g.CopyFromScreen(r.l, r.t, 0, 0, frame.Size);
        }
        var bits = frame.LockBits(new Rectangle(0,0,ww,hh),System.Drawing.Imaging.ImageLockMode.ReadOnly,frame.PixelFormat);
        try { Marshal.Copy(bits.Scan0,pixels,0,pixels.Length); }
        finally { frame.UnlockBits(bits); }
    }

    bool ColorAt(int x,int y,int red,int green,int blue,int tolerance)
    {
        int i = (y*xs.Length+x)*4;
        return Math.Abs(pixels[i+2]-red)<=tolerance && Math.Abs(pixels[i+1]-green)<=tolerance && Math.Abs(pixels[i]-blue)<=tolerance;
    }

    bool ReadHud(Rect r, bool fresh)
    {
        int width = r.r-r.l, height = r.b-r.t;
        if (width < 800 || height < 540) return false;
        if (!fresh && layoutValid && clock.ElapsedMilliseconds-layoutTime < 130 &&
            r.l==layoutRect.l && r.r==layoutRect.r && r.t==layoutRect.t && r.b==layoutRect.b) return true;
        layoutValid = false;
        CaptureFrame(r);
        int anchor = -1, line = -1, bottom = -1;
        // The blue, green and red navigation buttons are unaffected by weather.
        for (int y=28; y<height/2 && line<0; y+=2)
        {
            for (int x=356; x<width-356; x+=4)
            {
                if (!ColorAt(x,y,23,119,63,29)) continue;
                int start = x;
                while (start>0 && ColorAt(start-1,y,23,119,63,29)) start--;
                int end=x;
                while (end<width && ColorAt(end,y,23,119,63,29)) end++;
                x=end;
                if (end-start<76 || end-start>120) continue;
                int mid=(start+end)/2;
                if (mid<356 || mid>=width-356) continue;
                int blue=0, red=0;
                for (int i=70;i<157;i+=4)
                {
                    if (ColorAt(mid-i,y,16,119,195,34)) blue++;
                    if (ColorAt(mid+i,y,219,48,55,34)) red++;
                }
                if (blue<6 || red<6) continue;
                int last=y;
                while (last<y+40 && ColorAt(mid+36,last+1,23,119,63,29)) last++;
                if(last<y+2) continue;
                anchor=mid-1; line=last-18;
                break;
            }
        }
        if (line<0) return false;
        for (int y=line+320;y<height-52;y++)
        {
            int brown=0;
            for (int x=anchor-300;x<=anchor+300;x+=10)
                if (ColorAt(x,y,100,62,33,5)) brown++;
            if (brown>=52) { bottom=y; break; }
        }
        if (bottom<0) return false;
        if (hudX!=anchor || headerY!=line || bagY!=bottom) tracking=false;
        hudX=anchor; headerY=line; bagY=bottom;
        worldY=(line-34+bottom+97)/2;
        center=new Point(r.l+anchor,r.t+worldY);
        layoutTime=clock.ElapsedMilliseconds;
        layoutRect=r;
        layoutValid=true;
        return true;
    }

    static bool Boardwalk(int r,int g,int b)
    {
        // Relative channel separation keeps the brown planks visible in a storm.
        return (r>=150 && g>88 && r-g>38 && g-b>50 && b<98 && g<172)
            || (r>=79 && r<164 && g>=65 && r-g>=9 && r-g<48 && g-b>=13 && g-b<65 && b>=38 && b<100)
            ;
    }

    static int Inspect(string path)
    {
        using (var image = new Bitmap(path))
        using (var g = new Garden())
        {
            g.sampleFrame=image;
            Rect r=new Rect { r=image.Width, b=image.Height };
            int x,y;
            bool ok=g.Detect(r,out x,out y);
            System.IO.File.WriteAllText("inspection.txt",String.Format("layout={0} x={1} header={2} bag={3} world={4} grid={5} {6},{7} pitch={8} tile={9},{10} side={11} ready={12}",
                g.layoutValid,g.hudX,g.headerY,g.bagY,g.worldY,ok,x,y,g.cell,g.gx,g.gy,ok?g.Which():0, g.layoutValid && g.Ready()));
            return ok ? 0 : 71;
        }
    }
}
