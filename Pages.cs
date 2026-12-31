using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace CurrencyConverter
{
    internal partial class HomePage : Page
    {
        public HomePage(MainForm app):base(app,"مرحبًا بك في نظام تحويل العملات") { InitializeComponent(); }
        public override void DisplayData()
        {
            var latest=App.Rates.Latest;
            summary.Text=latest==null?"ابدأ باستيراد الأسعار من شاشة أسعار العملات.":
                String.Format("أحدث الأسعار   {0:dd-MM-yyyy}      •      عدد العملات   {1}      •      عدد الأيام   {2}",
                latest.Date,latest.Codes.Count(),App.Rates.Dates.Count());
        }
    }

    internal partial class RatesPage : Page
    {
        private static readonly Dictionary<string,string> names=new Dictionary<string,string> {
            {"USD","دولار أمريكي"},{"ILS","شيكل إسرائيلي"},{"JOD","دينار أردني"},
            {"EGP","جنيه مصري"},{"SAR","ريال سعودي"},{"AED","درهم إماراتي"},
            {"KWD","دينار كويتي"},{"QAR","ريال قطري"},{"BHD","دينار بحريني"},
            {"OMR","ريال عماني"},{"TRY","ليرة تركية"},{"EUR","يورو"},{"GBP","جنيه إسترليني"}
        };
        public RatesPage(MainForm app):base(app,"أسعار العملات") { InitializeComponent(); }
        public override void DisplayData()
        {
            dates.Items.Clear();
            foreach(var d in App.Rates.Dates.Reverse()) dates.Items.Add(d);
            if(dates.Items.Count>0) dates.SelectedIndex=0;
            else ShowDay();
        }
        private void ShowDay()
        {
            grid.Rows.Clear();
            if(dates.SelectedItem==null) { info.Text="لا توجد أسعار متاحة."; return; }
            var day=App.Rates[(DateTime)dates.SelectedItem];
            foreach(string c in day.Codes)
                grid.Rows.Add(c,names.ContainsKey(c)?names[c]:c,day[c].ToString("F4"));
            info.Text=String.Format("عدد العملات   {0}      •      تاريخ البيانات   {1:dd-MM-yyyy}",grid.Rows.Count,day.Date);
        }
        private void Import(object sender,EventArgs e)
        {
            using(var dialog=new OpenFileDialog { Multiselect=true,Filter="JSON (*.json)|*.json" })
            {
                if(dialog.ShowDialog()!=DialogResult.OK) return;
                int count=App.LoadFiles(dialog.FileNames);
                DisplayData();
                if(count>0) MessageBox.Show("عدد الملفات التي تم تحميلها بنجاح   "+count);
            }
        }
    }

    internal partial class ConvertPage : Page
    {
        private readonly string from,to;
        public ConvertPage(MainForm app,string from,string to):base(app,"تحويل العملات")
        {
            this.from=from??"USD";
            this.to=to??"ILS";
            InitializeComponent();
        }
        public override void DisplayData()
        {
            var day=App.Rates.Latest;
            if(day==null)
            {
                date.Text="لا توجد أسعار. استورد ملفات الأسعار أولًا.";
                save.Enabled=swap.Enabled=calculate.Enabled=amount.Enabled=false;
                return;
            }
            date.Text="أحدث تاريخ للأسعار    "+day.Date.ToString("dd-MM-yyyy");
            foreach(string c in day.Codes) { source.Items.Add(c); target.Items.Add(c); }
            source.SelectedItem=from;
            target.SelectedItem=day.Codes.Contains(to)?to:day.Codes.Last();
            UpdateResult();
        }
        private void UpdateResult()
        {
            result.Clear();
            unit.Text=status.Text="";
            status.ForeColor=Color.Firebrick;
            if(source.SelectedIndex<0 || target.SelectedIndex<0) return;
            try
            {
                var day=App.Rates.Latest;
                string a=source.Text,b=target.Text;
                unit.Text=String.Format("1 {0} = {1:F6} {2}",a,Exchange.Convert(day,a,b,1m),b);
                decimal value;
                if(!Exchange.Parse(amount.Text,out value))
                {
                    status.Text="أدخل مبلغًا غير سالب، مثل 100.50 دون فواصل الآلاف.";
                    return;
                }
                result.Text=Exchange.Convert(day,a,b,value).ToString("F4")+" "+b;
            }
            catch(OverflowException) { status.Text="القيمة أكبر من النطاق المسموح به."; }
        }
        private void Swap(object sender,EventArgs e)
        {
            int old=source.SelectedIndex;
            source.SelectedIndex=target.SelectedIndex;
            target.SelectedIndex=old;
            UpdateResult();
        }
        private void Save(object sender,EventArgs e)
        {
            if(source.SelectedIndex<0 || target.SelectedIndex<0) return;
            status.ForeColor=Ui.Teal;
            status.Text=App.Saved.Add(source.Text,target.Text)?"تمت الإضافة للمفضلة.":"هذا الزوج موجود بالفعل.";
        }
    }

    internal partial class FavoritesPage : Page
    {
        public FavoritesPage(MainForm app):base(app,"التحويلات المفضلة") { InitializeComponent(); }
        public override void DisplayData()
        {
            grid.Rows.Clear();
            foreach(var pair in App.Saved.All) grid.Rows.Add(pair.Item1,pair.Item2);
            info.Text=grid.Rows.Count==0?"لا توجد أزواج محفوظة في هذه الجلسة.":"انقر مرتين على الزوج لفتح شاشة التحويل.";
        }
        private void Use(DataGridViewRow row)
        {
            if(row==null) { info.Text="اختر زوجًا أولًا."; return; }
            string a=(string)row.Cells[0].Value,b=(string)row.Cells[1].Value;
            var day=App.Rates.Latest;
            if(day==null || !day.Codes.Contains(a) || !day.Codes.Contains(b))
            { info.Text="هذا الزوج غير متوفر في أحدث ملف أسعار."; return; }
            App.Navigate(2,a,b);
        }
        private void Delete(object sender,EventArgs e)
        {
            var row=grid.CurrentRow;
            if(row==null) { info.Text="اختر زوجًا أولًا."; return; }
            App.Saved.Remove(Tuple.Create((string)row.Cells[0].Value,(string)row.Cells[1].Value));
            DisplayData();
        }
    }

    internal partial class HistoryPage : Page
    {
        public HistoryPage(MainForm app):base(app,"التحليل التاريخي") { InitializeComponent(); }
        public override void DisplayData()
        {
            if(App.Rates.Latest!=null)
            {
                start.Value=App.Rates.Dates.First();
                end.Value=App.Rates.Latest.Date;
                foreach(string c in App.Rates.Currencies) code.Items.Add(c);
                if(code.Items.Count>0) code.SelectedIndex=code.Items.Contains("ILS")?code.Items.IndexOf("ILS"):0;
            }
            DrawHistory(null,EventArgs.Empty);
        }
        private void ResetPlot(object sender,EventArgs e)
        {
            plot.SetData(null,null);
            stats.Text="اضغط على عرض الرسم لتحديث النتائج.";
        }
        private void DrawHistory(object sender,EventArgs e)
        {
            ResetPlot(sender,e);
            if(code.SelectedIndex<0) { stats.Text="لا توجد عملات متاحة للتحليل."; return; }
            try
            {
                string c=code.Text;
                var rows=App.Rates.History(start.Value,end.Value,c);
                if(rows.Count==0) { stats.Text="لا توجد بيانات لهذه العملة خلال الفترة المحددة."; return; }
                var values=rows.Select(d=>d[c]).ToList();
                stats.Text=String.Format("الأيام  {0}     |     الأدنى  {1:F4}     |     الأعلى  {2:F4}     |     المتوسط  {3:F4}",
                    rows.Count,values.Min(),values.Max(),values.Average());
                plot.SetData(rows,c);
            }
            catch(ArgumentException ex) { stats.Text=ex.Message; }
            catch(OverflowException) { stats.Text="الأسعار تتجاوز نطاق الحساب."; }
        }
    }
}
