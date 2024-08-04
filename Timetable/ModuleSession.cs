using System.IO;

namespace VarsityCalender.Modles
{
    public class ModuleSession
    {
        public Module module { get; set; }
        public string venu { get; set; }
        public DateTime SessionDateTime { get; set; }

        public ModuleSession(Module module, string venu, DateTime sessionTime)
        {
            this.module = module;
            this.venu = venu;
            this.SessionDateTime = sessionTime;
        }

        public ModuleSession()
        {
        }

        public static List<ModuleSession> FetchModules()
        {
            List<ModuleSession> lesson = new List<ModuleSession>();
            DirectoryInfo dir = new DirectoryInfo("C:\\Users\\jedix\\Desktop\\SemesterTimeTable.csv");

            StreamReader sr = new StreamReader(dir.FullName);
            List<string> m = new List<string>();

            foreach (Module y in Module.modules)
            {
                m.Add(y.ModuleCode);
            }

            using (sr)
            {
                while (!sr.EndOfStream)
                {
                    string[] line = sr.ReadLine().Split(",");

                    if (m.Contains(line[0]))
                    {
                        DateTime dat = Convert.ToDateTime(line[3]);
                        string y = line[2].Substring(0, 2);
                        int u = Convert.ToInt32(y);

                        //dat.Hour = u;
                        dat = dat.AddHours(u);
                        ModuleSession sess = new ModuleSession(
                        Module.FetchModule(line[0]),
                        line[1], dat);

                        lesson.Add(sess);
                    }
                }
            }
            return lesson;
        }
        public override string ToString() => $"{SessionDateTime.Hour}: {module.ToString()}:{venu}";
    }
}
