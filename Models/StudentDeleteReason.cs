using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class StudentDeleteReason
	{
        [Key]
        public int Id { get; set; }

        [Required]
        public string s_code { get; set; }

        [Required]
        public string SchoolId { get; set; } // รหัสโรงเรียน

        [Required]
        public int DeletedByUserId { get; set; } // รหัสผู้ลบข้อมูล

        [Required]
        [MaxLength]
        public string Reason { get; set; }

        [Required]
        public DateTime DeletedAt { get; set; }

        [ForeignKey("s_code")]
        public virtual student Student { get; set; }


    }
    public class DeletedStudentViewModel
    {
        public string StudentId { get; set; }
        public string title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Grade { get; set; }
        public int Classroom { get; set; }
        public string DeleteReason { get; set; }
        public DateTime DeletedAt { get; set; }
    }
}

