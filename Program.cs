using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;
using System.Collections.Generic;

namespace CurrencyConverter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var archive = new Archive(new JsonReader());
            while(true)
            {
                using(var login=new LoginForm())
                    if(login.ShowDialog()!=DialogResult.OK) return;
                using(var main=new MainForm(archive))
                {
                    Application.Run(main);
                    if(!main.LoggedOut) return;
                }
            }
        }
    }

    internal partial class LoginForm : Form
    {
        public LoginForm() { InitializeComponent(); }
        private void Login(object sender,EventArgs e)
        {
            if(user.Text=="Admin" && password.Text=="123") DialogResult=DialogResult.OK;
            else
            {
                password.Clear();
                error.Text="اسم المستخدم أو كلمة المرور غير صحيحة.";
                password.Focus();
            }
        }
    }

    internal partial class MainForm : Form
    {
        internal readonly Archive Rates;
        internal readonly Favorites Saved = new Favorites();
        internal bool LoggedOut { get; private set; }
        private Page current;
        public MainForm(Archive archive)
        {
            Rates=archive;
            InitializeComponent();
            Shown += delegate {
                if(Rates.Latest==null)
                {
                    try {
                        string folder=Path.Combine(Application.StartupPath,"Data");
                        if(Directory.Exists(folder)) LoadFiles(Directory.GetFiles(folder,"*.json"));
                    } catch(Exception) { MessageBox.Show("تعذرت قراءة مجلد البيانات."); }
                    if(Rates.Latest==null) MessageBox.Show("لا توجد أسعار. استورد ملفات JSON من شاشة الأسعار.");
                }
                Navigate(0);
            };
            FormClosed += delegate { Saved.Clear(); };
        }
        internal int LoadFiles(string[] paths)
        {
            var errors=new List<string>();
            foreach(string path in paths)
            {
                try { Rates.Import(path); }
                catch(InvalidDataException ex) { errors.Add(Path.GetFileName(path)+" • "+ex.Message); }
                catch(Exception) { errors.Add(Path.GetFileName(path)+" • تعذرت القراءة، تحقق من تنسيق JSON وصلاحية الملف."); }
            }
            if(errors.Count>0) MessageBox.Show(String.Join(Environment.NewLine,errors),"ملفات لم تُحمّل");
            return paths.Length-errors.Count;
        }
        internal void Navigate(int index,string from=null,string to=null)
        {
            if(current!=null) current.Dispose();
            switch(index)
            {
                case 1: current=new RatesPage(this); break;
                case 2: current=new ConvertPage(this,from,to); break;
                case 3: current=new FavoritesPage(this); break;
                case 4: current=new HistoryPage(this); break;
                default: current=new HomePage(this); break;
            }
            for(int i=0;i<links.Count;i++) links[i].BackColor=i==index?Ui.Blue:Ui.Navy;
            host.Controls.Add(current);
            current.Show();
            current.DisplayData();
        }
    }
}
