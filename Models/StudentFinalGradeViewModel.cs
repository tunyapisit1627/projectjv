using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projectjv.Models
{
    public class StudentFinalGradeViewModel
    {
        public string? StudentID { get; set; }
        public string? StudentName { get; set; }
        public string? level { get; set; }
        public int? room { get; set; }
        public string? SubjectName { get; set; }
        public int TotalScore { get; set; }
        public string? FinalGrade { get; set; }
    }
    public class EnterScoresViewModel
    {
        public int GroupID { get; set; }
        public string? GroupName { get; set; }
        public List<StudentScoreEntry> ?Students { get; set; }
    }

    public class StudentScoreEntry
    {
        public string ?StudentID { get; set; }
        public string ?StudentName { get; set; }
        public int? Score { get; set; } // Use nullable int to handle cases where a score has not been entered
    }
    public class AnalyticsDashboardViewModel
{
    public IEnumerable<StudentFinalGradeViewModel> ?AllStudentGrades { get; set; }
    public List<string> ?SubjectList { get; set; } // รายชื่อวิชาทั้งหมด
    public List<string> ?GradeList { get; set; } // รายชื่อเกรดทั้งหมด
}
}