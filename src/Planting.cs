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

            TraceRun("plant mid "+mid+" learn "+learn);
            if (mid < 25 || mid + 20 >= b.Height)
            {
                issue = ". Нет кнопки";
                return false;
            }

            using (var t = b.Clone(new Rectangle(26, mid - 17, 104, 34), b.PixelFormat))
            {
                if (!SafeCollect.ReadWhite(t, Prompt.Plant))
                {
                    TraceRun("unrecognized plant label");
                    issue = ". Нет кнопки";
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

    // Empty soil stays nearly uniform even under rain. Reject bright,
    // green or blue details, including the small tips of new seedlings.
    static bool BareSoil(byte[] image,int stride,int x,int y,double pitch)
    {
        int pad=(int)(pitch*.34), n=0, other=0, foliage=0;
        if(pad<5 || x<pad || y<pad || x+pad>=stride || y+pad>=image.Length/4/stride)
            return false;
        for(int j=-pad;j<=pad;j++)
            for(int i=-pad;i<=pad;i++)
            {
                int k=4*((y+j)*stride+x+i);
                int r=image[k+2],g=image[k+1],b=image[k];
                n++;
                if(g>r+6 || b>r+12 || (g>124 && r>170) || (r>171 && r-g>75))
                    foliage++;
                if(r<35 || r>166 || g>124 || b>105 || r+4<g || g+7<b) other++;
            }
        // Young trees can have a bare trunk and just a few leaves at the top.
        int tips=0;
        for(int j=Math.Max(0,y-(int)(pitch*.55));j<y-pad;j++)
            for(int i=x-pad/2;i<=x+pad/2;i++)
            {
                int k=4*(j*stride+i);
                if(image[k+1]>image[k+2]+13 && image[k+1]>image[k]+12) tips++;
            }
        if(tips>Math.Max(5,n/55)) return false;
        return other*100<n*12 && foliage*100<n*3;
    }

    // Selected hotbar cards have a dashed white border. Remember the slot
    // throughout the run, including on occupied tiles that hide Plant.
    Color slotIcon;
    static Color SlotIcon(Bitmap bar,int slot)
    {
        int red=0,green=0,blue=0;
        for(int y=32;y<=40;y++)
            for(int x=33+76*slot;x<=41+76*slot;x++)
            {
                Color c=bar.GetPixel(x,y);
                red+=c.R; green+=c.G; blue+=c.B;
            }
        return Color.FromArgb(red/81,green/81,blue/81);
    }

    static bool SameSeed(Color a,Color b)
    {
        return Math.Abs(a.R-b.R)+Math.Abs(a.G-b.G)+Math.Abs(a.B-b.B)<110;
    }

    int SelectedSlot(bool learn=false)
    {
        if(!SetCenter()) return -1;
        using(var b=Cut(-272,bagY-worldY+12,553,76))
        {
            int best=0, slot=-1;
            for(int n=0;n<7;n++)
            {
                int cx=37+76*n, score=0;
                for(int d=-22;d<=22;d++)
                    for(int side=-1;side<=1;side+=2)
                    {
                        for(int offset=26;offset<=33;offset++)
                        {
                            Color c=b.GetPixel(cx+side*offset,36+d);
                            if(c.R>115 && c.G>105 && c.B>97 && Math.Abs(c.R-c.B)<65)
                            {
                                score++;
                                break;
                            }
                        }
                    }
                if(score>best && score>=22) { slot=n; best=score; }
            }
            if(slot>=0)
            {
                Color icon=SlotIcon(b,slot);
                if(learn) slotIcon=icon;
                else if(!SameSeed(slotIcon,icon)) return -1;
            }
            TraceRun("seed slot "+slot+" score="+best);
            return slot;
        }
    }

    bool NextEmpty(Point here,bool[,] visited,out Point dest)
    {
        int best=int.MaxValue;
        dest=here;
        for(int row=0;row<10;row++)
            for(int col=0;col<10;col++)
            {
                if(visited[col,row]) continue;
                var tile=new Point(col,row);
                int dx=(int)Math.Round((col-here.X)*cell);
                int dy=Foot+(int)Math.Round((row-here.Y)*cell);
                int x=lastX+(int)((col+.5)*cell),y=lastY+(int)((row+.5)*cell);
                if(tile==here || (dx==0 && row==here.Y-1) || !VisibleTile(x,y) ||
                    !ClearTile(dx,dy) || !BareSoil(pixels,frame.Width,x,y,cell)) continue;
                int cost=Distance(here,tile)*120+Number(tile);
                if(cost<best) { best=cost; dest=tile; }
            }
        return best<int.MaxValue;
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
        seedMark=null;
        int slot=SelectedSlot(true);
        bool available=PlantButton(true);
        Point here=Point.Empty;
        bool mapped=Locate(out here);
        int field=mapped ? Which() : 0;
        if ((!single || !available) && (!mapped || field==0))
        {
            Stop("Приблизь камеру и проверь поле");
            yield break;
        }

        bool[,] visited=new bool[10,10];
        for(int step=0;step<100;step++)
        {
            if (available)
            {
                yield return 90;
                if ((slot>=0 && SelectedSlot()!=slot) || !PlantButton(false) ||
                    !ClickAt(-25,sy))
                {
                    Stop("Проверь семена");
                    yield break;
                }
                yield return 650;
                if (!SetCenter() || PlantButton(false))
                {
                    Stop("Проверь семена");
                    yield break;
                }
                planted++;
                Note="Посажено семян "+planted+(mapped?"    №"+Number(here):"");
                if(single || planted>=seedLimit.Value) yield break;
            }

            if(slot>=0 && SelectedSlot()!=slot) yield break;
            Point current,dest;
            if(!Locate(out current) || current!=here || Which()!=field)
            {
                Stop("Потеряна сетка");
                yield break;
            }
            visited[here.X,here.Y]=true;
            if(!NextEmpty(here,visited,out dest))
            {
                if(planted==0) Stop("Нет видимых пустых клеток");
                yield break;
            }
            Note="Иду на пустую клетку №"+Number(dest);
            int dx=(int)Math.Round((dest.X-here.X)*cell);
            int dy=Foot+(int)Math.Round((dest.Y-here.Y)*cell);
            if(!Header() || !ClickAt(dx,dy))
            {
                Stop("Цель закрыта. Проверьте грядку.");
                yield break;
            }
            yield return 250;
            bool arrived=false;
            for(int t=0;t<40;t++)
            {
                if(Locate(out current) && current==dest && Which()==field)
                {
                    yield return 135;
                    if(Locate(out current) && current==dest && Which()==field)
                    {
                        arrived=true;
                        break;
                    }
                }
                yield return 85;
            }
            if(!arrived)
            {
                Stop("Не удалось дойти до №"+Number(dest));
                yield break;
            }
            here=dest;
            available=PlantButton(seedMark==null);
            if(!available)
            {
                yield return 180;
                available=PlantButton(seedMark==null);
                if (!available && slot<0)
                {
                    Stop("Выбери семена в сумке");
                    yield break;
                }
            }
        }
    }
}
