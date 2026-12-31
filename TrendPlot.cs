using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CurrencyConverter
{
    internal sealed class TrendPlot : Control
    {
        private List<Day> rows;
        private string code;
        public TrendPlot() { DoubleBuffered=true; BackColor=Color.White; }
        public void SetData(List<Day> data,string currency)
        {
            rows=data;
            code=currency;
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if(rows==null || rows.Count==0) return;
            var g=e.Graphics;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            using(var font=new Font("Segoe UI",9))
            using(var line=new Pen(Ui.Blue,3))
            using(var dot=new SolidBrush(Ui.Teal))
            using(var center=new StringFormat { Alignment=StringAlignment.Center })
            {
                const int left=85,right=575,top=44,bottom=229;
                double low=double.MaxValue,high=0;
                foreach(var day in rows)
                {
                    double v=(double)day[code];
                    low=Math.Min(low,v);
                    high=Math.Max(high,v);
                }
                double pad=high==low?high*0.01:(high-low)*0.15;
                low=Math.Max(0,low-pad);
                high+=pad;
                g.DrawString("وحدات "+code+" لكل دولار أمريكي",Font,dot,Width/2,3,center);
                for(int i=0;i<=4;i++)
                {
                    float y=bottom-i*(bottom-top)/4f;
                    g.DrawLine(Pens.Gainsboro,left,y,right,y);
                    double value=low+i*(high-low)/4;
                    g.DrawString(value.ToString(value>99999?"0.##E+0":"F4"),font,Brushes.DimGray,40,y-9,center);
                }
                var points=new PointF[rows.Count];
                int span=(rows[rows.Count-1].Date-rows[0].Date).Days;
                float lastLabel=-100;
                for(int i=0;i<rows.Count;i++)
                {
                    // المسافة الأفقية محسوبة بالأيام الفعلية لا برقم الصف.
                    int elapsed=(rows[i].Date-rows[0].Date).Days;
                    float x=span==0?(left+right)/2f:left+(right-left)*(float)elapsed/span;
                    float y=bottom-(float)(((double)rows[i][code]-low)/(high-low))*(bottom-top);
                    points[i]=new PointF(x,y);
                    if(i==rows.Count-1 || (x-lastLabel>=85 && right-x>=85))
                    {
                        g.DrawString(rows[i].Date.ToString("dd-MM-yyyy"),font,Brushes.DimGray,x,bottom+6,center);
                        lastLabel=x;
                    }
                }
                if(points.Length>1) g.DrawLines(line,points);
                foreach(var p in points) g.FillEllipse(dot,p.X-4,p.Y-4,8,8);
                g.DrawString("التاريخ",Font,dot,Width/2,260,center);
            }
        }
    }
}
