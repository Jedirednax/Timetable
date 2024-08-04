namespace VarsityCalender.Modles
{
    public class Module
    {
        public static List<Module> modules = new List<Module>();
        public string ModuleCode { get; set; }
        public string ModuleName { get; set; }
        public string LectureName { get; set; }

        public Module(string moduleCode, string moduleName, string lectureName)
        {
            ModuleCode = moduleCode;
            ModuleName = moduleName;
            LectureName = lectureName;
        }

        public Module()
        {
        }

        public static Module FetchModule(string moduleName) => modules.Find(x => x.ModuleCode == moduleName);

        public static void tempPop()
        {
            modules.Add(new Module("APDS7311 ", "Application Development Security", "Molokomme,Itumeleng"));
            modules.Add(new Module("OPSC7312 ", "Open Source Coding Intermediate ", "Moses Olaifa       "));
            modules.Add(new Module("PROG7312 ", "Programming 3B                  ", "Francois Wessels   "));
            modules.Add(new Module("XBCAD7319", "Work Integrated Learning        ", "Khoza, Lucas       "));
        }

        public override string? ToString() => ModuleCode;
    }
}
