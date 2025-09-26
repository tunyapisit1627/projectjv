using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class Hcouseregister
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int id { get; set; }
        public string ss_code { get; set; }
        public string year { get; set; }
        public int term { get; set; }
        [Display(Name = "ชั้นมัธยมศึกษาปีที่")]
        public string s_floor { get; set; }
        [Display(Name = "ห้อง")]
        public int room_id { get; set; }
        public string c_code { get; set; }
        public string s_code { get; set; }
        public string Idcard { get; set; }
        public string classtype { get; set; }
        public string type { get; set; }
        public decimal unit { get; set; }
        public decimal score { get; set; }
        public string grade { get; set; }
        public int t_code { get; set; }
        public int u_id { get; set; }
        public string status { get; set; }
        public DateTime lastupdate { get; set; }
    }
}

