using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class approvesdqeq
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int id { get; set; }
        public string s_code { get; set; }
        [Display(Name = "ปีการศึกษา")]
        public string year { get; set; }
        [Display(Name = "เทอม")]
        public int? term { get; set; }
        [Display(Name = "ชั้นมัธยมศึกษาปีที่")]
        public string s_floor { get; set; }
        [Display(Name = "ห้อง")]
        public int room_id { get; set; }
        public int u_id { get; set; }
        public string ? details { get; set; }
        public string status { get; set; }
        public DateTime? lastupdate { get; set; }
    }
}

