using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class Group
	{
        public int GroupID { get; set; }
        [Required(ErrorMessage = "กรุณากรอกชื่อกลุ่ม")]
        public string ?GroupName { get; set; }
        public string ?Description { get; set; }
        public string ?subject_id { get; set; }
        public string ?SubjectType { get; set; } 
        public string? Grade { get; set; }


        // ความสัมพันธ์
        public ICollection<StudentGroup>? StudentGroups { get; set; }
        public ICollection<Attendance>? Attendances { get; set; }
    }
    public class StudentGroup
    {
        public int StudentGroupID { get; set; }
        public string StudentID { get; set; }
        public int GroupID { get; set; }
        public DateTime JoinDate { get; set; }
        public string ss_code { get; set; }
        public string? s_year { get; set; }
        public int? term { get; set; }

        [ForeignKey("StudentID")]
        public student Student { get; set; }
        public Group Group { get; set; }
    }
    public class Attendance
    {
        public int AttendanceID { get; set; }
        public int GroupID { get; set; }
        public DateTime Date { get; set; }

        public Group Group { get; set; }
        public ICollection<AttendanceDetail> AttendanceDetails { get; set; }
    }

    public class AttendanceDetail
    {
        public int AttendanceDetailID { get; set; }
        public int AttendanceID { get; set; }
        public string StudentID { get; set; }
        public string Status { get; set; } // มา/ขาด/ลา

        public Attendance Attendance { get; set; }
        [ForeignKey("StudentID")]
        public student Student { get; set; }
    }
    public class StudentGrades
    {
        public int GradeID { get; set; }
        public string StudentID { get; set; }
        public int GroupID { get; set; }
        public string? Subject { get; set; }
        public int Score { get; set; }
        public string? Grade { get; set; }

        [ForeignKey("StudentID")]
        public student Student { get; set; }
        public Group Group { get; set; }
    }
}

