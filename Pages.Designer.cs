using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    internal partial class HomePage
    {
        private Label summary;
        private void InitializeComponent()
        {
            summary=Ui.Label(Body,"",25,80,620,55,12);
            summary.ForeColor=Ui.Teal;
            string[] names={"أسعار العملات","تحويل العملات","المفضلة","التحليل التاريخي"};
            string[] notes={"استعرض أسعار يوم محدد أو استورد ملفات جديدة.",
                "احسب قيمة المبلغ وفق أحدث أسعار متاحة.",
                "ارجع إلى أزواج العملات المحفوظة لهذه الجلسة.",
                "تتبّع تغير سعر الدولار وقارن قيم الفترة المختارة."};
            for(int i=0;i<4;i++)
            {
                int target=i+1;
                int y=150+85*i;
                Ui.Action(Body,names[i],465,y,180,delegate { App.Navigate(target); });
                Ui.Label(Body,notes[i],25,y,420,42);
            }
        }
    }
    internal partial class RatesPage
    {
        private ComboBox dates;
        private DataGridView grid;
        private Label info;
        private void InitializeComponent()
        {
            Ui.Label(Body,"التاريخ",542,81,103,40);
            dates=Choice(340,85,200);
            dates.FormattingEnabled=true;
            dates.FormatString="dd-MM-yyyy";
            dates.SelectedIndexChanged+=delegate { ShowDay(); };
            Ui.Action(Body,"استيراد JSON",25,78,170,Import);
            grid=Table(135,350,"الرمز","العملة","لكل دولار");
            info=Ui.Label(Body,"",25,490,620,36);
        }
    }
    internal partial class ConvertPage
    {
        private ComboBox source,target;
        private TextBox amount,result;
        private Label date,unit,status;
        private Button save,swap,calculate;
        private void InitializeComponent()
        {
            date=Ui.Label(Body,"",25,72,620,34);
            Ui.Label(Body,"من عملة",450,118,155,34);
            source=Choice(65,118,370);
            Ui.Label(Body,"المبلغ",450,169,155,34);
            amount=Ui.Input(Body,65,169,370);
            amount.Text="100";
            swap=Ui.Action(Body,"⇄    تبديل العملات",65,216,370,Swap);
            Ui.Label(Body,"إلى عملة",450,273,155,34);
            target=Choice(65,273,370);
            Ui.Label(Body,"المبلغ بعد التحويل",440,322,165,34);
            result=Ui.Input(Body,65,322,370);
            result.ReadOnly=true;
            result.BackColor=Ui.Paper;
            result.ForeColor=Ui.Teal;
            calculate=Ui.Action(Body,"تحويل",320,380,285,delegate { UpdateResult(); });
            save=Ui.Action(Body,"إضافة للمفضلة",65,380,245,Save);
            save.BackColor=Ui.Teal;
            unit=Ui.Label(Body,"",25,432,620,42,14);
            unit.RightToLeft=RightToLeft.No;
            unit.TextAlign=ContentAlignment.MiddleCenter;
            status=Ui.Label(Body,"",25,478,620,40);
            status.TextAlign=ContentAlignment.MiddleCenter;
            amount.TextChanged+=delegate { UpdateResult(); };
            source.SelectedIndexChanged+=delegate { UpdateResult(); };
            target.SelectedIndexChanged+=delegate { UpdateResult(); };
            AcceptButton=calculate;
        }
    }
    internal partial class FavoritesPage
    {
        private DataGridView grid;
        private Label info;
        private void InitializeComponent()
        {
            info=Ui.Label(Body,"",25,76,620,38);
            grid=Table(125,320,"من عملة","إلى عملة");
            grid.CellDoubleClick+=delegate(object sender,DataGridViewCellEventArgs e) {
                if(e.RowIndex>=0) Use(grid.Rows[e.RowIndex]);
            };
            Ui.Action(Body,"استخدام الزوج",435,465,210,delegate { Use(grid.CurrentRow); });
            Ui.Action(Body,"حذف المحدد",25,465,180,Delete).BackColor=Color.FromArgb(157,57,67);
        }
    }
    internal partial class HistoryPage
    {
        private DateTimePicker start,end;
        private ComboBox code;
        private Label stats;
        private TrendPlot plot;
        private DateTimePicker Picker(int x)
        {
            return Ui.Place(Body,new DateTimePicker { Format=DateTimePickerFormat.Custom,
                CustomFormat="dd-MM-yyyy",RightToLeftLayout=true },x,108,155,33);
        }
        private void InitializeComponent()
        {
            Ui.Label(Body,"من تاريخ",490,73,155,31);
            Ui.Label(Body,"إلى تاريخ",325,73,155,31);
            Ui.Label(Body,"العملة",199,73,114,31);
            start=Picker(490);
            end=Picker(325);
            code=Choice(199,108,114);
            Ui.Action(Body,"عرض الرسم",25,101,158,DrawHistory);
            plot=Ui.Place(Body,new TrendPlot(),20,160,630,290);
            stats=Ui.Label(Body,"",15,457,640,61,11);
            stats.TextAlign=ContentAlignment.MiddleCenter;
            stats.BackColor=Ui.Paper;
            stats.ForeColor=Ui.Teal;
            start.ValueChanged+=ResetPlot;
            end.ValueChanged+=ResetPlot;
            code.SelectedIndexChanged+=ResetPlot;
        }
    }
}
