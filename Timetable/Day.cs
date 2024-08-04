using Microsoft.VisualBasic;

namespace VarsityCalender.Modles
{
    public class Day
    {
        // List of Items on a day
        public List<ModuleSession> classes { get; set; } = new List<ModuleSession>();
        public List<Pas> due { get; set; } = new List<Pas>();

        // Main id of a day is date
        public DateTime date { get; set; }

        public Day() { }

        public Day(DateTime date)
        {
            this.date = date;
        }

        public static int weekOffSet() => DateAndTime.Weekday(DateTime.Now);
        public int weekDayNum() => DateAndTime.DatePart(DateInterval.WeekOfYear, date);

        public static List<Day> FetchDays()
        {
            List<Day> days = new List<Day>();
            foreach (ModuleSession ms in ModuleSession.FetchModules())
            {
                Day create = days.Find(itemDay => itemDay.date.Date == ms.SessionDateTime.Date.Date);
                if (create != null)
                {
                    create.classes.Add(ms);
                }
                else
                {
                    create = new Day(ms.SessionDateTime.Date);
                    create.classes.Add(ms);
                    days.Add(create);
                }
            }
            return days;
        }
        public override string? ToString()
        {
            return $"{date.ToShortDateString()}: {date.DayOfWeek}\n";

        }
    }
}

