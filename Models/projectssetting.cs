using System;
using System.ComponentModel.DataAnnotations;

namespace projectjv.Models
{
	public class projectssetting
	{
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "กรุณากรอกรหัสโรงเรียน")]
        [StringLength(10, ErrorMessage = "รหัสโรงเรียนต้องไม่เกิน 10 ตัวอักษร")]
        [Display(Name = "รหัสโรงเรียน")]
        public string SchoolCode { get; set; }

        [Required(ErrorMessage = "กรุณากรอกปีงบประมาณ")]
        [Range(2568, 2600, ErrorMessage = "ปีงบประมาณต้องอยู่ระหว่าง 2568 - 2600")]
        [Display(Name = "ปีงบประมาณ")]
        public int FiscalYear { get; set; }

        [Required(ErrorMessage = "กรุณาเลือกวันที่เริ่มต้น")]
        [Display(Name = "วันที่เริ่มต้น")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "กรุณาเลือกวันที่สิ้นสุด")]
        [Display(Name = "วันที่สิ้นสุด")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อหัวหน้างานแผนงาน/เจ้าหน้าที่")]
        [Display(Name = "หัวหน้างานแผนงาน/เจ้าหน้าที่")]
        public string PlanningOfficer { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อหัวหน้าการเงิน")]
        [Display(Name = "หัวหน้าการเงิน")]
        public string FinanceHead { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อหัวหน้างานพัสดุโรงเรียน")]
        [Display(Name = "หัวหน้างานพัสดุโรงเรียน")]
        public string ProcurementHead { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อรองผู้อำนวยการโรงเรียน")]
        [Display(Name = "รองผู้อำนวยการโรงเรียน")]
        public string ViceDirector { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อผู้อำนวยการโรงเรียน")]
        [Display(Name = "ผู้อำนวยการโรงเรียน")]
        public string Director { get; set; }

        public string ?status { get; set; }


        public ICollection<MainActivity> MainActivities { get; set; } = new List<MainActivity>(); // นำทางไปยัง MainActivity
    }
}

