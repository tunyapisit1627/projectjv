using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
	public class period
	{
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		[Key, Column(Order = 0)]
		public int id { get; set; }
		public string year { get; set; }
		public int term { get; set; }
		public string s_floor { get; set; }
		public int room_id { get; set; }
		public string period_day { get; set; }
		public int period_id { get; set; }
		[Display(Name = "ประเภทคาบ")]
		public int type { get; set; }
		[Display(Name = "รหัสวิชา")]
		public string subject_id { get; set; }
		[Display(Name = "ชื่อวิชา")]
		public string subject_name { get; set; }
		public string teacher_code { get; set; }
		public string teacher_name { get; set; }
		public string s_code { get; set; }
		public DateTime lastupdate { get; set; }
		public period()
		{
			lastupdate = DateTime.Now;
		}
        [ForeignKey("teacher_code")]
        public virtual teacher? Teacher { get; set; }
    }
}

