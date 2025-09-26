using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
	public class checkname
	{
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		[Key, Column(Order = 0)]
		public int ?c_id { get; set; }
		//[Key, Column(Order = 2)]
		public string ?s_code { get; set; }
		//[Key, Column(Order = 1)]
		public string ?checkdate { get; set; }
		//[Key, Column(Order = 2)]
		public string ?period { get; set; }
		public string ?s_year { get; set; }
		public int ?term { get; set; }
		public DateTime ?checkdate1 { get; set; }
		public string ?c1 { get; set; }
		public string ?u_code { get; set; }
		public string ?ss_code { get; set; }
		[Display(Name = "ชั้นมัธยมศึกษาปีที่")]
		public string ?s_floor { get; set; }
		[Display(Name = "ห้อง")]
		public int ?room_id { get; set; }
		public string? c_code { get; set; }
		public string? status { get; set; }
		public DateTime ?lastupdate { get; set; }

		//public bool status { get; set; }
		//	public virtual ICollection<student> Students { get; set; }
		[ForeignKey("s_code")]
		public virtual student Student { get; set; }
       // [ForeignKey("u_code")]
        //public virtual Account Account { get; set; }
        //public IEnumerable<student> students { get; set; }
        public checkname()
        {
			//checkdate1= Convert.ToDateTime(checkdate, usDtfi);
			lastupdate = DateTime.Now;
		}
			
	}
}

