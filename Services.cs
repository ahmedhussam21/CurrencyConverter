using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;

namespace CurrencyConverter
{
    [DataContract]
    internal sealed class RateFile
    {
        [DataMember(Name="date")] public string Date { get; set; }
        [DataMember(Name="base")] public string Base { get; set; }
        [DataMember(Name="rates")] public Dictionary<string, decimal> Rates { get; set; }
    }

    internal sealed class Day
    {
        public DateTime Date { get; private set; }
        private readonly Dictionary<string,decimal> rates;
        public IEnumerable<string> Codes { get { return rates.Keys; } }
        public decimal this[string code] { get { return rates[code]; } }
        public Day(RateFile file)
        {
            DateTime date;
            if (file == null || !DateTime.TryParseExact(file.Date,"yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                || date.Year < 1753 || date.Year > 9998)
                throw new InvalidDataException("تحققي من التاريخ وصيغة yyyy-MM-dd.");
            if (file.Base != "USD" || file.Rates == null ||
                !file.Rates.ContainsKey("USD") || file.Rates["USD"] != 1m)
                throw new InvalidDataException("العملة الأساسية يجب أن تكون USD بسعر 1.");
            if (file.Rates.Any(x => !Regex.IsMatch(x.Key, @"\A[A-Z]{3}\z") || x.Value <= 0))
                throw new InvalidDataException("يلزم رمز من ثلاثة أحرف إنجليزية كبيرة وسعر موجب لكل عملة.");
            Date = date;
            rates = new Dictionary<string, decimal>(file.Rates);
        }
    }

    internal interface IRateReader { Day Read(string path); }

    internal sealed class JsonReader : IRateReader
    {
        public Day Read(string path)
        {
            var settings = new DataContractJsonSerializerSettings { UseSimpleDictionaryFormat=true };
            var reader = new DataContractJsonSerializer(typeof(RateFile),settings);
            using (var stream = File.OpenRead(path))
                return new Day((RateFile)reader.ReadObject(stream));
        }
    }

    internal sealed class Archive
    {
        private readonly SortedList<DateTime,Day> days = new SortedList<DateTime,Day>();
        private readonly IRateReader reader;
        public Archive(IRateReader reader) { this.reader = reader; }
        public Day Latest { get { return days.Count == 0 ? null : days.Values.Last(); } }
        public IEnumerable<DateTime> Dates { get { return days.Keys; } }
        public IEnumerable<string> Currencies
        {
            get { return days.Values.SelectMany(d=>d.Codes).Distinct().Where(c=>c!="USD").OrderBy(c=>c); }
        }
        public Day this[DateTime date] { get { return days[date]; } }
        public void Import(string path)
        {
            // لا نستبدل اليوم السابق إلا بعد نجاح التحقق من كامل الملف.
            Day day = reader.Read(path);
            days[day.Date] = day;
        }
        public List<Day> History(DateTime start, DateTime end, string code)
        {
            if(start.Date>end.Date) throw new ArgumentException("تاريخ البداية بعد تاريخ النهاية.");
            return days.Values.Where(d=>d.Date>=start.Date && d.Date<=end.Date &&
                d.Codes.Contains(code)).ToList();
        }
    }

    internal static class Exchange
    {
        public static decimal Convert(Day day,string from,string to,decimal amount)
        {
            if(amount<0) throw new ArgumentOutOfRangeException("amount");
            return amount * (day[to] / day[from]);
        }
        public static bool Parse(string text,out decimal amount)
        {
            text = text.Trim().Replace('٫','.').Replace(',','.');
            for(int i=0;i<10;i++) text=text.Replace((char)('٠'+i),(char)('0'+i));
            return decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out amount);
        }
    }

    internal sealed class Favorites
    {
        private readonly List<Tuple<string,string>> pairs = new List<Tuple<string,string>>();
        public IEnumerable<Tuple<string,string>> All { get { return pairs.AsReadOnly(); } }
        public bool Add(string from,string to)
        {
            var pair = Tuple.Create(from,to);
            if(pairs.Contains(pair)) return false;
            pairs.Add(pair);
            return true;
        }
        public void Remove(Tuple<string,string> pair) { pairs.Remove(pair); }
        public void Clear() { pairs.Clear(); }
    }
}
