using System.IO;

namespace VarsityCalender.Modles
{
    public class Pas
    {
        public string SISQualificationCode { get; set; }
        public string ProgrammeCode { get; set; }
        public string ModuleCode { get; set; }
        public string ModuleName { get; set; }
        public string AssessmentName { get; set; }
        public string Semester { get; set; }
        public DateTime AssessmentDate { get; set; }
        public string AssessmentTime { get; set; }
        public string SafeAssignRequirement { get; set; }
        public string Formative { get; set; }

        public static List<Pas> PasList = new List<Pas>();

        public Pas() { }

        public Pas(string sISQualificationCode, string programmeCode, string moduleCode, string moduleName, string assessmentName, string semester, DateTime assessmentDate, string assessmentTime, string safeAssignRequirement, string formative)
        {
            SISQualificationCode = sISQualificationCode;
            ProgrammeCode = programmeCode;
            ModuleCode = moduleCode;
            ModuleName = moduleName;
            AssessmentName = assessmentName;
            Semester = semester;
            AssessmentDate = assessmentDate;
            AssessmentTime = assessmentTime;
            SafeAssignRequirement = safeAssignRequirement;
            Formative = formative;
        }

        public static List<Pas> Retrive()
        {
            List<Pas> assingments = new List<Pas>();
            DirectoryInfo dir = new DirectoryInfo("C:\\Users\\jedix\\Desktop\\ProgramAssessmentShedule.csv");

            StreamReader sr = new StreamReader(dir.FullName);
            using (sr)
            {
                while (!sr.EndOfStream)
                {
                    string[] line = sr.ReadLine().Split(",");
                    Pas pas = new Pas();
                    pas.SISQualificationCode = line[0];
                    pas.ProgrammeCode = line[1];
                    pas.ModuleCode = line[2];
                    pas.ModuleName = line[3];
                    pas.AssessmentName = line[4];
                    pas.Semester = line[5];
                    pas.AssessmentTime = line[7];
                    pas.SafeAssignRequirement = line[8];
                    pas.Formative = line[9];

                    try
                    {
                        pas.AssessmentDate = Convert.ToDateTime(line[6]);
                    }
                    catch
                    {
                        pas.AssessmentDate = DateTime.MinValue;
                    }
                    assingments.Add(pas);
                }
            }
            return assingments;
        }

        public override string? ToString()
        {
            string altEnd =$"{ModuleCode}\n" +
                $"{AssessmentName}\n";

            string fullEnd = $"{ProgrammeCode} {ModuleCode}\n" +
                $" {ModuleName} \n" +
                $"{AssessmentName} \n" +
                $"{AssessmentDate}:{AssessmentTime} ";
            return altEnd;
        }
    }
}