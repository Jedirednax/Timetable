using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using Microsoft.VisualBasic;

namespace VarsityCalender.Modles
{
    public class Week
    {
        public static List<Week> Weeks = new List<Week>();
        public static List<string> DaysOfWeek =  new List<string>{"Sunday","Monday","Tuesday","Wednesday","Thursday","Friday","Saterday" };

        public Day[] days { get; set; } = { new Day(), new Day(), new Day(), new Day(), new Day(), new Day(), new Day(), };
        public int WeekNumber { get; set; }
        public Week() { }

        public Week(int weekNumber)
        {
            WeekNumber = weekNumber;
        }

        public Day this[Day day]
        {

            get
            {
                try
                {
                    return days[DateAndTime.Weekday(day.date)];
                } 
                catch (Exception ex) 
                { 
                    return null; 
                }
            }
            set => days[DateAndTime.Weekday(day.date)] = day;
        }

        public Week this[Week week]
        {
            get
            {
                int t = DateAndTime.DatePart(DateInterval.WeekOfYear, week.days[0].date);
                return Weeks.Find(x => x.WeekNumber == t);
            }

            set => Weeks[week.WeekNumber] = week;
        }

        public static void weekPop()
        {
            int k = 0;
            DateTime ds = DateTime.Now.AddDays(-DateTime.Now.DayOfYear+1);

            for (int i = 0; i < 53; i++)
            {
                Week t = new Week(i);
                for(int j = 0; j < 7;j++)
                {

                    ds = ds.AddDays(k++);
                    t.days[j].date = ds;
                }
                Weeks.Add(t);
            }
            foreach (Day day in Day.FetchDays())
            {
                int y = DateAndTime.DatePart(DateInterval.WeekOfYear, day.date,FirstDayOfWeek.Sunday);
                Weeks.ElementAt(y)[day] = day;
            }
        }

        public override string? ToString()
        {
            string res = "";
            foreach (Day day in days)
            {
                if (day != null)
                {
                    res += day.ToString();
                }
                else
                {
                    res += "\n";
                }
            }
            return res;
        }
    }
}