using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class MainActivity
	{
        public int Id { get; set; }
        public int ProjectId { get; set; } // เชื่อมโยงกับโครงการหลัก
        public string Name { get; set; } // ชื่อกิจกรรมหลัก
        public int? ResponsibleId { get; set; } // ผู้รับผิดชอบ
       
        public string ?s_code { get; set; }
        public string ?status { get; set; }
        public DateTime ?lastupdate { get; set; }
        public int ?u_code { get; set; }

        // กิจกรรมหลักสามารถมีได้หลายกิจกรรมย่อย
        public List<SubActivity> SubActivities { get; set; } = new List<SubActivity>();
        public Account ?Responsible { get; set; } // Navigation Property


        // นำทางไปยัง ProjectsSetting
        [ForeignKey("ProjectId")]
        public projectssetting Project { get; set; }
    }
    public class SubActivity
    {
        public int Id { get; set; }
        public int MainActivityId { get; set; } // เชื่อมโยงกับกิจกรรมหลัก
        public string Name { get; set; } // ชื่อกิจกรรมย่อย
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ?cdate { get; set; }
        public DateTime ?udate { get; set; }
        public int ?u_code { get; set; }
        public string ?status { get; set; }

        // ✅ ฟิลด์สำหรับเก็บยอดรวมงบประมาณ
        public decimal TotalBudgetAllocated { get; set; } = 0; // รวมงบที่ได้รับ
        public decimal TotalBudgetUsed { get; set; } = 0; // รวมงบที่ใช้ไปแล้ว

        // งบประมาณที่แยกประเภท
        public List<ActivityBudgetType> BudgetTypes { get; set; } = new List<ActivityBudgetType>();

        // เมธอดสำหรับแปลงสถานะเป็นข้อความที่อ่านง่าย
        public string GetStatusDescription()
        {
            switch (status)
            {
                case "0":
                    return "ไม่อนุมัติ";
                case "1":
                    return "รอดำเนินการ";
                case "2":
                    return "ขออนุมัติ";
                case "3":
                    return "อนุมัติ";
                case "4":
                    return "ดำเนินการเรียบร้อย";
                default:
                    return "สถานะไม่ทราบ";
            }
        }
    }
    // ประเภทของเงินงบประมาณ (Many-to-Many)
    public class ActivityBudgetType
    {
        public int Id { get; set; }
        public int SubActivityId { get; set; } // เชื่อมโยงกับกิจกรรมย่อย
        public BudgetType BudgetType { get; set; } // ประเภทของงบประมาณ
        public decimal Amount { get; set; } // จำนวนเงิน
        public decimal UsedAmount { get; set; } // จำนวนเงินที่ใช้ไป
        public decimal ?RemainingAmount => Amount - UsedAmount; // งบคงเหลือ (คำนวณอัตโนมัติ)
    }
    // ประเภทของเงินงบประมาณ
    public enum BudgetType
    {
        งบอุดหนุนรายหัว,
        กิจกรรมพัฒนาผู้เรียน,
        เงินรายได้สถานศึกษา,
        โครงการห้องเรียนพิเศษ
    }

    // ผู้รับผิดชอบ (Many-to-Many)
    public class ActivityResponsibility
    {
        public int Id { get; set; }
        public int ActivityId { get; set; }
        public string ActivityType { get; set; } // MainActivity หรือ SubActivity
        public string ResponsiblePerson { get; set; } // ชื่อผู้รับผิดชอบ
    }
}

