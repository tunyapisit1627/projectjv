using System;
using System.ComponentModel.DataAnnotations;

namespace projectjv.Models
{
	public class CharacterAssessment
	{
        [Key]
        public int AssessmentID { get; set; } // รหัสการประเมิน

        public string SchoolID { get; set; } // รหัสโรงเรียน
        public string AcademicYear { get; set; } // ปีการศึกษา
        public int Semester { get; set; } // เทอม

        public string SubjectID { get; set; } // รหัสวิชา
        public string StudentID { get; set; } // รหัสนักเรียน
        public string s_floor { get; set; }
        public int room_id { get; set; }
        public int TeacherID { get; set; } // รหัสครู

        [Range(0, 3)]
        public int LoveCountry { get; set; } // รักชาติ ศาสน์ กษัตริย์

        [Range(0, 3)]
        public int Honesty { get; set; } // ซื่อสัตย์สุจริต

        [Range(0, 3)]
        public int Discipline { get; set; } // มีวินัย

        [Range(0, 3)]
        public int Eagerness { get; set; } // ใฝ่เรียนรู้

        [Range(0, 3)]
        public int Sufficiency { get; set; } // อยู่อย่างพอเพียง

        [Range(0, 3)]
        public int Commitment { get; set; } // มุ่งมั่นในการทำงาน

        [Range(0, 3)]
        public int LoveThai { get; set; } // รักความเป็นไทย

        [Range(0, 3)]
        public int PublicSpirit { get; set; } // มีจิตสาธารณะ

        // ฟิลด์เก็บผลการแปลผล
        public string AssessmentResult { get; set; }
        public DateTime lastupdate { get; set; }

        // ฟังก์ชันในการคำนวณการแปลผล
        public string CalculateAssessmentResult()
        {
            // คำนวณค่าเฉลี่ยของการประเมินจาก 8 ข้อ
            var average = (LoveCountry + Honesty + Discipline + Eagerness + Sufficiency + Commitment + LoveThai + PublicSpirit) / 8.0;

            // การแปลผลตามค่าเฉลี่ย
            if (average >= 2.5)
                return "ดีมาก";
            else if (average >= 2.0)
                return "ดี";
            else if (average >= 1.0)
                return "พอใช้";
            else
                return "ต้องปรับปรุง";
        }
    }
    public class CriterionUpdateModel
    {
        public int StudentId { get; set; }
        public string Criterion { get; set; }
        public string Value { get; set; }
    }
}

