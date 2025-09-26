using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public class student
	{
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		[Key]
       // public int id { get; set; }
        [Display(Name = "รหัสนักเรียน")]
		public string s_code { get; set; }
		[Display(Name = "รหัสประจำตัวประชาชน")]
		public string Idcard { get; set; }
		[Display(Name = "ปีการศึกษา")]
		public string? year { get; set; }
        [Display(Name = "ชั้นมัธยมศึกษาปีที่")]
		public string? s_floor { get; set; }
		[Display(Name = "ห้อง")]
		public int? room_id { get; set; }
		[Display(Name = "เลขที่")]
		[Range(1,int.MaxValue,ErrorMessage ="เลขที่ต้องเป็นตัวเลขตั้งแต่ 1 ขึ้นไป")]
		public string ?s_number { get; set; }
		[Display(Name = "คำนำหน้าชื่อ")]
		public string titleId { get; set; }
		[Display(Name = "ชื่อ")]
		public string s_fname { get; set; }
		[Display(Name = "นามสกุล")]
		public string s_lname { get; set; }
		[Display(Name = "เพศ")]
		public string s_sex { get; set; }
		[Display(Name = "ที่อยู่")]
		public string s_address { get; set; }
		[Display(Name = "ตำบล")]
		public string ?s_district { get; set; }
		[Display(Name = "อำเภอ")]
		public string ?s_prefecture { get; set; }
		[Display(Name = "จังหวัด")]
		public string ?s_province { get; set; }
		[Display(Name = "รหัสไปรษณีย์")]
		public string s_zipcode { get; set; }
		[Display(Name = "เบอร์โทร")]
		public string ?s_tel { get; set; }
		[Display(Name = "ผู้ปกครอง")]
		public string ?s_parent { get; set; }
		[Display(Name = "เกี่ยวข้อง")]
		public string ?s_relevant { get; set; }
		[Display(Name = "เบอร์โทรผู้ปกครอง")]
		public string ?s_telparent { get; set; }
		
		public string ?s_staus { get; set; }
		public string ?studentcol { get; set; }
		public DateTime? s_lastupdate { get; set; }

		public string ?PhotoUrl { get; set; }

		[Required(ErrorMessage = "Please choose the Profile Photo")]
		[Display(Name = "Profile Photo")]
		[NotMapped]
		public IFormFile ProfilePhoto { get; set; }
		[Required(ErrorMessage = "Please choose the File Excel")]
		[Display(Name = "File Excel")]
		[NotMapped]
		public IFormFile FileExcel { get; set; }
		//[ForeignKey("titleId")]
		//public virtual title title { get; set; }

		public virtual ICollection<checkname> Checknames { get; set; }
		public virtual ICollection<visit> Visit { get; set; }
		public virtual ICollection<behavior> Behaviors { get; set; }
        public virtual ICollection<rfid> Rfids { get; set; }
		public virtual ICollection<studentsfall> ?Studentsfalls { get; set; }
		public virtual ICollection<StudentDeleteReason>? StudentDeleteReasons { get; set; }

		[ForeignKey("room_id")]
		public virtual room Room { get; set; }
        /*  [ForeignKey("s_provinces")]
          public virtual provinces Provinces { get; set; }
          [ForeignKey("s_district")]
          public virtual subdistricts Subdistricts { get; set; }
          [ForeignKey("s_prefecture")]
          public virtual districts Districts { get; set; }
        */
        //[ForeignKey("s_code")]
        //public virtual checkname checkname { get; set; }
    }
	public class studentsname
	{
		public string s_code { get; set; }
		public string s_name { get; set; }
	}
}

