using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace projectjv.Models
{
    public class AttributeEvaluation
    {
        [Key]
        public int EvaluationID { get; set; }
        [MaxLength(13)]
        public string StudentID { get; set; } = null!;
        public int GroupID { get; set; }
        public string? s_year { get; set; } // อ้างอิงปีการศึกษา
        public int? term { get; set; }     // อ้างอิงเทอม

        // คะแนนประเมินคุณลักษณะอันพึงประสงค์ 8 ข้อ
        // 1 = ต้องปรับปรุง, 2 = ดี, 3 = ดีเยี่ยม (ตามหลักสูตร)
        public int Attr1_รักชาติ { get; set; }
        public int Attr2_ซื่อสัตย์ { get; set; }
        public int Attr3_มีวินัย { get; set; }
        public int Attr4_ใฝ่เรียนรู้ { get; set; }
        public int Attr5_อยู่อย่างพอเพียง { get; set; }
        public int Attr6_มุ่งมั่นทำงาน { get; set; }
        public int Attr7_รักความเป็นไทย { get; set; }
        public int Attr8_มีจิตสาธารณะ { get; set; }

        // ผลสรุป (ฐานนิยม): 0, 1, 2, หรือ 3
        public string? FinalAttributeGrade { get; set; } // เก็บผลสรุป 3, 2, 1, 0 (ตามฐานนิยม)

        [ForeignKey("StudentID")]
        public student Student { get; set; }
        public Group Group { get; set; }
    }

    public class AttributeScore
    {
        public string StudentID { get; set; }
        public string StudentName { get; set; }

        // เปลี่ยนจาก Score เดียว เป็น 8 ช่องคะแนน
        // คะแนนเหล่านี้ควรมาจากตาราง AttributeEvaluation
        public int Attr1_รักชาติ { get; set; }
        public int Attr2_ซื่อสัตย์ { get; set; }
        public int Attr3_มีวินัย { get; set; }
        public int Attr4_ใฝ่เรียนรู้ { get; set; }
        public int Attr5_อยู่อย่างพอเพียง { get; set; }
        public int Attr6_มุ่งมั่นทำงาน { get; set; }
        public int Attr7_รักความเป็นไทย { get; set; }
        public int Attr8_มีจิตสาธารณะ { get; set; }
    }

    public class AttributeEvaluationViewModel
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public List<AttributeScore> Students { get; set; } = new List<AttributeScore>();
    }
}