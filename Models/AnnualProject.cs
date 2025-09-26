using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class AnnualProject
	{
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "กรุณากรอกรหัสโครงการ")]
        [StringLength(20, ErrorMessage = "รหัสโครงการต้องไม่เกิน 20 ตัวอักษร")]
        public string Code { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อโครงการ")]
        public string Name { get; set; }

        [Required(ErrorMessage = "กรุณากรอกปีงบประมาณ")]
        [Range(2500, 2600, ErrorMessage = "ปีงบประมาณต้องอยู่ระหว่าง 2500 - 2600")]
        public int FiscalYear { get; set; }

        // ความสัมพันธ์กับ ProjectSetting
        public int ProjectSettingId { get; set; }
        [ForeignKey("ProjectSettingId")]
        public projectssetting ?ProjectSetting { get; set; }
    }
}

