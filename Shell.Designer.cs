using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace CurrencyConverter
{
    internal static class Ui
    {
        public static readonly Color Navy=Color.FromArgb(22,51,80), Blue=Color.FromArgb(30,103,163),
            Teal=Color.FromArgb(0,117,111), Paper=Color.FromArgb(242,247,251);
        public static T Place<T>(Control parent,T item,int x,int y,int w,int h) where T:Control
        {
            item.SetBounds(x,y,w,h);
            parent.Controls.Add(item);
            return item;
        }
        public static Label Label(Control p,string text,int x,int y,int w,int h,float size=11)
        {
            return Place(p,new Label { Text=text,TextAlign=ContentAlignment.MiddleLeft,
                ForeColor=Navy,Font=new Font("Segoe UI",size,size>=14?FontStyle.Bold:FontStyle.Regular) },x,y,w,h);
        }
        public static Button Action(Control p,string title,int x,int y,int width,EventHandler click)
        {
            var b=Place(p,new Button { Text=title,FlatStyle=FlatStyle.Flat,BackColor=Blue,
                ForeColor=Color.White,Cursor=Cursors.Hand,UseVisualStyleBackColor=false },x,y,width,42);
            b.FlatAppearance.BorderSize=0;
            b.Click+=click;
            return b;
        }
        public static TextBox Input(Control p,int x,int y,int width)
        {
            return Place(p,new TextBox { RightToLeft=RightToLeft.No,TextAlign=HorizontalAlignment.Right,
                Font=new Font("Segoe UI",13),MaxLength=50 },x,y,width,34);
        }
    }

    internal partial class LoginForm
    {
        private TextBox user,password;
        private Label error;
        private void InitializeComponent()
        {
            Text="تسجيل الدخول";
            Font=new Font("Segoe UI",11);
            BackColor=Color.White;
            RightToLeft=RightToLeft.Yes;
            StartPosition=FormStartPosition.CenterScreen;
            FormBorderStyle=FormBorderStyle.FixedDialog;
            MaximizeBox=false;
            ClientSize=new Size(440,405);
            var header=Ui.Label(this,"نظام تحويل العملات    ",0,0,440,82,19);
            header.BackColor=Ui.Navy;
            header.ForeColor=Color.White;
            Ui.Label(this,"اسم المستخدم",40,102,360,30);
            user=Ui.Input(this,40,135,360);
            Ui.Label(this,"كلمة المرور",40,183,360,30);
            password=Ui.Input(this,40,216,360);
            password.UseSystemPasswordChar=true;
            error=Ui.Label(this,"",40,257,360,40,10);
            error.ForeColor=Color.Firebrick;
            AcceptButton=Ui.Action(this,"تسجيل الدخول",40,310,360,Login);
        }
    }

    internal partial class MainForm
    {
        private Panel host;
        private readonly List<Button> links=new List<Button>();
        private void InitializeComponent()
        {
            Text="نظام تحويل العملات  |  Currency Converter";
            ClientSize=new Size(990,625);
            MinimumSize=new Size(925,615);
            StartPosition=FormStartPosition.CenterScreen;
            RightToLeft=RightToLeft.Yes;
            Font=new Font("Segoe UI",11);
            host=new Panel { Dock=DockStyle.Fill,BackColor=Ui.Paper };
            var menu=new Panel { Dock=DockStyle.Right,Width=208,BackColor=Ui.Navy };
            Controls.Add(host);
            Controls.Add(menu);
            string[] titles={"الرئيسية","أسعار العملات","تحويل العملات","المفضلة","التحليل التاريخي"};
            string[] icons={"⌂","≡","⇄","★","↗"};
            var toggle=Ui.Action(menu,"☰   القائمة",0,12,208,delegate {
                menu.Width=menu.Width==208?62:208;
            });
            toggle.BackColor=Ui.Navy;
            for(int i=0;i<titles.Length;i++)
            {
                int n=i;
                var link=Ui.Action(menu,titles[i],0,94+i*58,208,delegate { Navigate(n); });
                link.AccessibleName=titles[i];
                link.BackColor=Ui.Navy;
                links.Add(link);
            }
            var exit=Ui.Action(menu,"تسجيل الخروج",0,menu.Height-65,208,delegate {
                LoggedOut=true; Close();
            });
            exit.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;
            exit.BackColor=Ui.Teal;
            menu.Resize+=delegate {
                bool small=menu.Width==62;
                toggle.Text=small?"☰":"☰   القائمة";
                exit.Text=small?"خروج":"تسجيل الخروج";
                foreach(Control c in menu.Controls) c.Width=menu.Width;
                for(int i=0;i<links.Count;i++) links[i].Text=small?icons[i]:titles[i];
            };
        }
    }

    internal abstract class Page : Form
    {
        protected readonly MainForm App;
        protected readonly Panel Body;
        protected Page(MainForm app,string title)
        {
            App=app;
            TopLevel=false;
            FormBorderStyle=FormBorderStyle.None;
            RightToLeft=RightToLeft.Yes;
            AutoScaleMode=AutoScaleMode.None;
            Font=app.Font;
            BackColor=Ui.Paper;
            Dock=DockStyle.Fill;
            Body=Ui.Place(this,new Panel { BackColor=Color.White },0,0,670,535);
            Resize+=delegate { Body.Location=new Point((ClientSize.Width-670)/2,(ClientSize.Height-535)/2); };
            Ui.Label(Body,title,25,12,620,48,19);
            Ui.Place(Body,new Panel { BackColor=Ui.Teal },603,62,42,4);
        }
        public abstract void DisplayData();
        protected ComboBox Choice(int x,int y,int w)
        {
            return Ui.Place(Body,new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList,
                Font=new Font("Segoe UI",12) },x,y,w,34);
        }
        protected DataGridView Table(int top,int height,params string[] headers)
        {
            var g=Ui.Place(Body,new DataGridView {
                ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,
                AllowUserToResizeRows=false,AutoGenerateColumns=false,MultiSelect=false,
                RowHeadersVisible=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White,
                EnableHeadersVisualStyles=false,BorderStyle=BorderStyle.None,
                CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal,GridColor=Ui.Paper,
                ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight=34 },25,top,620,height);
            g.ColumnHeadersDefaultCellStyle.BackColor=Ui.Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            g.ColumnHeadersDefaultCellStyle.Alignment=g.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
            g.DefaultCellStyle.SelectionBackColor=Ui.Blue;
            g.AlternatingRowsDefaultCellStyle.BackColor=Ui.Paper;
            g.RowTemplate.Height=28;
            foreach(string header in headers)
                g.Columns.Add(new DataGridViewTextBoxColumn { HeaderText=header,SortMode=DataGridViewColumnSortMode.NotSortable });
            return g;
        }
    }
}
