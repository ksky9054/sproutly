using System;
using System.Drawing;

partial class Garden
{
    static int TestLayout()
    {
        using (var garden=new Garden())
        using (var screen=new Bitmap(1920,1032))
        using (var draw=Graphics.FromImage(screen))
        {
            garden.sampleFrame=screen;
            Rect bounds=new Rect { r=screen.Width, b=screen.Height };
            int left,top;
            draw.Clear(Color.Black);
            if (garden.Detect(bounds,out left,out top)) return 70;
            foreach (int pitch in new[] { 45,27,60,30 })
            {
                bool dim=pitch<40;
                int header=dim?140:147, bag=dim?638:735;
                int px=1176, py=(header+bag+63)/2;
                int x=px-(int)Math.Round(4.5*pitch), y=py-(int)Math.Round(3.28*pitch);
                draw.Clear(dim?Color.FromArgb(95,120,152):Color.FromArgb(215,220,200));
                using (var brush=new SolidBrush(dim?Color.FromArgb(99,79,51):Color.FromArgb(220,147,32)))
                    draw.FillRectangle(brush,x-pitch,y-pitch,pitch*12,pitch*12);
                draw.FillRectangle(Brushes.SaddleBrown,x,y,pitch*10,pitch*10);
                using (var brush=new SolidBrush(Color.FromArgb(0,103,180)))
                {
                    draw.FillRectangle(brush,px-180,header-18,120,37);
                    brush.Color=dim?Color.FromArgb(34,126,70):Color.FromArgb(8,107,49);
                    draw.FillRectangle(brush,px-47,header-18,96,37);
                    brush.Color=Color.FromArgb(208,33,40);
                    draw.FillRectangle(brush,px+60,header-18,120,37);
                    brush.Color=Color.FromArgb(100,62,33);
                    draw.FillRectangle(brush,px-320,bag,640,90);
                    brush.Color=Color.FromArgb(125,0,180);
                    draw.FillRectangle(brush,px-75,bag-90,150,55);
                }
                if (!garden.Detect(bounds,out left,out top)) return 72;
                if (Math.Abs(left-x)>5 || Math.Abs(top-y)>5 ||
                    Math.Abs(garden.cell-pitch)>.6 || garden.gx!=4 || garden.gy!=3) return 73;
                if (!garden.Ready()) return 74;
                Point here=new Point(4,3), dest;
                var visited=new bool[10,10];
                if(!garden.NextEmpty(here,visited,out dest) || dest!=new Point(5,3)) return 79;
                visited[4,4]=true;
                draw.FillRectangle(Brushes.Lime,x+5*pitch,y+3*pitch,pitch,pitch);
                if(!garden.Detect(bounds,out left,out top) ||
                    !garden.NextEmpty(here,visited,out dest) || dest!=new Point(3,3)) return 80;
                draw.FillRectangle(Brushes.ForestGreen,x,y,pitch*10,Math.Min(10*pitch,bag-y));
                if(!garden.Detect(bounds,out left,out top) ||
                    garden.NextEmpty(here,visited,out dest)) return 81;
                draw.FillRectangle(Brushes.Gold,px-75,bag-90,150,55);
                if (garden.Ready() || garden.Rare()) return 75;
            }
            using (var bar=new Bitmap(553,76))
            using (var painter=Graphics.FromImage(bar))
            {
                painter.Clear(Color.Brown);
                painter.FillEllipse(Brushes.Orange,23,22,28,28);
                Color first=SlotIcon(bar,0);
                if(!SameSeed(first,SlotIcon(bar,0))) return 82;
                painter.FillEllipse(Brushes.DeepPink,23,22,28,28);
                if(SameSeed(first,SlotIcon(bar,0))) return 83;
            }
            using (var count=new Bitmap(33,15))
            using (var painter=Graphics.FromImage(count))
            {
                painter.Clear(Color.Black);
                painter.FillRectangle(Brushes.Gold,7,3,4,9);
                painter.FillRectangle(Brushes.Gold,13,3,7,9);
                if (OverflowDigits(count)) return 76;
                painter.FillRectangle(Brushes.Gold,21,3,4,9);
                if (!OverflowDigits(count)) return 77;
            }
        }
        return 0;
    }
}
