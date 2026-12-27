using System;
using System.Drawing;

partial class SafeCollect
{
    static bool LabelTest(Prompt action, string label, int width, int height)
    {
        using (var b = new Bitmap(width,height))
        using (var g = Graphics.FromImage(b))
        using (var f = new Font("Arial", action == Prompt.Count ? 12 : 16, FontStyle.Bold, GraphicsUnit.Pixel))
        {
            g.Clear(action == Prompt.SellCrops ? Color.Firebrick : Color.DarkGreen);
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString(label, f, action == Prompt.Count ? Brushes.Gold : Brushes.White,
                    new RectangleF(0,0,width,height), format);
            return ReadWhite(b, action);
        }
    }

    public static int Test()
    {
        foreach (bool offline in templatesOnly ? new[] {true} : new[] {true,false})
        {
            templatesOnly = offline;
            using (var b = new Bitmap(390,44))
            using (var g = Graphics.FromImage(b))
            using (var f = new Font("Arial",18,FontStyle.Bold,GraphicsUnit.Pixel))
            {
                foreach (string text in new[] { "Удерживайте, чтобы собрать урожай", "Hold to Harvest", "Hold to harvest" })
                {
                    g.Clear(Color.Gold);
                    g.DrawString(text,f,Brushes.Black,12,10);
                    if (!Approved(b)) return 31;
                    g.FillEllipse(Brushes.DeepPink,190,30,12,12);
                    if (Approved(b)) return 32;
                }
                foreach (string text in new[] { "Удерживайте, чтобы вырастить", "Hold to Grow", "Hold to Harvest 5", "Hold to buy" })
                {
                    g.Clear(Color.Gold);
                    g.DrawString(text,f,Brushes.Black,12,10);
                    if (Approved(b)) return 33;
                }
            }
            if (!LabelTest(Prompt.Plant,"Plant",104,34) || !LabelTest(Prompt.Plant,"Посадить",104,34)) return 60;
            if (!LabelTest(Prompt.SellCrops,"Sell Crops",198,37) || !LabelTest(Prompt.SellCrops,"Продать культуры",198,37)) return 61;
            foreach (string text in new[] { "Sell", "Sell all", "Sell Pets", "Sell Seeds", "Продать семена", "Продать питомцев" })
                if (LabelTest(Prompt.SellCrops,text,198,37)) return 62;
            if (LabelTest(Prompt.Plant,"Buy",104,34) || LabelTest(Prompt.Plant,"Plant 5",104,34)) return 63;
            if (!LabelTest(Prompt.FullBag,"Bag is full",224,29) || !LabelTest(Prompt.FullBag,"Больше не унести",224,29)) return 64;
            if (!LabelTest(Prompt.Count,"100",33,15) || !LabelTest(Prompt.Count,"101",33,15) || LabelTest(Prompt.Count,"99",33,15)) return 65;
        }
        return 0;
    }
}
