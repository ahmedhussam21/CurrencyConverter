using System;
using System.IO;
using System.Linq;
using CurrencyConverter;

class Checks
{
    static int count;
    static void Check(bool ok,string name)
    {
        if(!ok) throw new Exception(name);
        Console.WriteLine("PASS "+name);
        count++;
    }
    static void Main()
    {
        var archive=new Archive(new JsonReader());
        foreach(var path in Directory.GetFiles("Data","*.json").OrderByDescending(s=>s)) archive.Import(path);
        var first=new DateTime(2026,12,1);
        var last=first.AddDays(4);
        Check(archive.Dates.Count()==5 && archive.Latest.Date==last,"chronology");
        Check(archive.Dates.All(d=>archive[d].Codes.Count()==11),"11 currencies");
        Check(archive[first]["ILS"]==3.2482m && archive[last]["ILS"]==3.2839m,"ILS rates");
        Check(Exchange.Convert(archive.Latest,"USD","ILS",100)==328.39m,"latest conversion");
        Check(Exchange.Convert(archive[first],"USD","ILS",100)==324.82m,"direct");
        Check(Math.Round(Exchange.Convert(archive[first],"ILS","USD",100),2)==30.79m,"inverse");
        Check(Math.Round(Exchange.Convert(archive[first],"ILS","JOD",1000),2)==218.27m,"cross");
        Check(Exchange.Convert(archive.Latest,"USD","ILS",0)==0,"zero");
        decimal n;
        Check(Exchange.Parse("١٢٫٥",out n) && n==12.5m,"Arabic decimals");
        Check(!Exchange.Parse("-100",out n) && !Exchange.Parse("abc",out n),"invalid amounts");
        var rows=archive.History(first,last,"ILS");
        Check(rows.Count==5 && rows.Max(d=>d["ILS"])==3.2904m && rows.Min(d=>d["ILS"])==3.2482m,"history");
        Console.WriteLine("Mean = "+rows.Average(d=>d["ILS"]));
        Check(!archive.Currencies.Contains("USD"),"USD excluded");
        Check(!archive.History(last.AddDays(1),last.AddDays(2),"ILS").Any(),"empty interval");
        bool rejected=false;
        try { archive.History(last,first,"ILS"); } catch(ArgumentException) { rejected=true; }
        Check(rejected,"reversed dates");
        var f=new Favorites();
        Check(f.Add("USD","ILS") && !f.Add("USD","ILS") && f.All.Count()==1,"duplicate pair");
        f.Remove(Tuple.Create("USD","ILS"));
        Check(!f.All.Any(),"remove");
        f.Add("ILS","USD"); f.Clear();
        Check(!f.All.Any(),"logout reset");
        var temp=Path.GetTempFileName();
        try
        {
            string json=File.ReadAllText(Path.Combine("Data","2026-12-05.json"));
            foreach(string bad in new[]{json.Replace("2026-12-05","2026-02-30"),json.Replace("3.2839","0"),
                json.Replace("1.0,","2.0,"),json.Replace("USD","EUR"),"{bad"})
            {
                File.WriteAllText(temp,bad);
                rejected=false;
                try { archive.Import(temp); } catch(Exception) { rejected=true; }
                Check(rejected && archive.Latest["ILS"]==3.2839m,"bad file rejected");
            }
            File.WriteAllText(temp,json.Replace("3.2839","3.5"));
            archive.Import(temp);
            Check(archive.Latest["ILS"]==3.5m && archive.Dates.Count()==5,"replace date");
            File.WriteAllText(temp,json.Replace("2026-12-05","2026-12-08"));
            archive.Import(temp);
            Check(archive.History(last,last.AddDays(3),"ILS").Count==2,"missing days");
        }
        finally { File.Delete(temp); }
        Console.WriteLine(count+" checks passed");
    }
}
