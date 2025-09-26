using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public class Account
	{
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		[Key]
		public int id { get; set; }
		public string s_code { get; set; }
		public string idref { get; set; }
		public string Fullname { get; set; }
		public int g_Code { get; set; }
		public string username { get; set; }
		public string password { get; set; }
		public DateTime? lastupdate { get; set; }
		public string status { get; set; }
		[Display(Name = "ที่ปรึกษาชั้นมัธยมศึกษาปีที่")]
		public string s_floor { get; set; }
		[Display(Name = "ห้อง")]
		public int room_id { get; set; }
		[Display(Name = "File Excel")]
		[NotMapped]
		public IFormFile FileExcel { get; set; }
		public Account()
		{
			lastupdate = DateTime.Now;
		}
		[ForeignKey("g_Code")]
		public virtual groupuser Groupuser { get; set; }
		[ForeignKey("idref")]
		public virtual teacher teacher { get; set; }


        public ICollection<behavioradd> behavioradd { get; set; }
        public ICollection<course> course { get; set; }
        public ICollection<behavior> behavior { get; set; }
     //   public ICollection<checkname> checknames { get; set; }

    }
}

