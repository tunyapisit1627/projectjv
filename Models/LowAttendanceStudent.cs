using System;
using System.ComponentModel.DataAnnotations;

namespace projectjv.Models
{
	public class LowAttendanceStudent
	{
        [Key]
        public int? Id { get; set; } // Primary Key

        [Required]
        [MaxLength(50)]
        public string? SsCode { get; set; } // รหัสโรงเรียน

        [Required]
        [MaxLength(4)]
        public string? AcademicYear { get; set; } // ปีการศึกษา

        [Required]
        public int? Term { get; set; } // เทอม

        [Required]
        [MaxLength(50)]
        public string? StudentCode { get; set; } // รหัสนักเรียน

        [Required]
        [MaxLength(50)]
        public string? SubjectCode { get; set; } // รหัสวิชา
        [Required]
        [MaxLength(150)]
        public string? SubjectName { get; set; } // รหัสวิชา

        [MaxLength(50)]
        public string? TeacherCode { get; set; } // รหัสครูผู้สอน (Optional)

        [MaxLength(100)]
        public string? TeacherName { get; set; } // ชื่อครูผู้สอน (Optional)

        [Required]
        [MaxLength(50)]
        public string? Title { get; set; } // คำนำหน้าชื่อ เช่น นาย, นาง, นางสาว

        [Required]
        [MaxLength(100)]
        public string? FirstName { get; set; } // ชื่อนักเรียน

        [Required]
        [MaxLength(100)]
        public string? LastName { get; set; } // นามสกุลนักเรียน
        [Required]
        [MaxLength(10)]
        public string? s_floor { get; set; } // นามสกุลนักเรียน
        [Required]
        public int? room_id { get; set; } // จำนวนเวลาที่เช็ค



        [Required]
        public int? TotalCheckTime { get; set; } // จำนวนเวลาที่เช็ค

        [Required]
        public int? TotalAttended { get; set; } // จำนวนที่เข้าเรียน

        [Required]
        [Range(0, 100)]
        public double? AttendancePercent { get; set; } // คิดเป็น %
        [Required]
        [Range(0,245)]
        public string? note { get; set; }

        [MaxLength(50)]
        public string? Status { get; set; } // สถานะ เช่น "ไม่ผ่าน", "เตือน"
        public DateTime? lastupdate { get; set; }
    }
    public class SelectedStudentModel
    {
        public string StudentId { get; set; }
        public string SubjectCode { get; set; }
        public string TeacherCode { get; set; }
        public int TotalCheckTime { get; set; }
        public int TotalAttended { get; set; }
        public double AttendancePercent { get; set; }
    }
    public class CancelStudentModel
    {
        public string StudentId { get; set; }
        public string SubjectId { get; set; }
    }
}

