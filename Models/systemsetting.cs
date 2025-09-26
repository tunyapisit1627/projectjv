using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public class systemsetting
	{
		[Key]
		[Display(Name = "รหัสโรงเรียน")]
		public string s_code { get; set; }
		[Display(Name = "ชื่อโรงเรียน")]
		public string s_name { get; set; }
		[Display(Name = "ที่อยู่โรงเรียน")]
		public string s_address { get; set; }
		[Display(Name = "ตำบล")]
		public int ?s_subdistricts { get; set; }
		[Display(Name = "อำเภอ")]
		public int ?s_districts { get; set; }
		[Display(Name = "จังหวัด")]
		public int ?s_provinces { get; set; }
		[Display(Name = "รหัสไปรษณีย์")]
		public string s_zipcode { get; set; }
		[Display(Name = "เบอร์โทร")]
		public string s_tel { get; set; }
		[Display(Name = "Email")]
		public string s_email { get; set; }
		[Display(Name = "ปีการศึกษาปัจจุบัน")]
		public string s_year { get; set; }
		[Display(Name = "เทอม")]
		public int term { get; set; }
		[Display(Name = "ชื่อตำแหน่งตัวอย่างเช่น : หัวหน้ากลุ่มงานบริหารกิจการนักเรียน")]
        public string ?titlename1 { get; set; }
        //[Display(Name = "รองผู้อำนวยการโรงเรียนกลุ่มงานบริหารงานทั่วไป")]
        public string name1 { get; set; }
        [Display(Name = "ชื่อตำแหน่งตัวอย่างเช่น : รองผู้อำนวยการโรงเรียนกลุ่มงานบริหารงานทั่วไป")]
        public string ?titlename2 { get; set; }
        //[Display(Name = "รองผู้อำนวยการโรงเรียนกลุ่มงานบริหารงานทั่วไป")]
		public string ?name2 { get; set; }

        [Display(Name = "ชื่อตำแหน่งตัวอย่างเช่น : รองผู้อำนวยการโรงเรียนกลุ่มงานบริหารงานวิชาการ")]
        public string? titlename3 { get; set; }
        //[Display(Name = "รองผู้อำนวยการโรงเรียนกลุ่มงานบริหารงานทั่วไป")]
        public string ?name3 { get; set; }

        [Display(Name = "ผู้อำนวยการโรงเรียน")]
		public string nameboss { get; set; }
		[Display(Name = "Token Line โรงเรียน")]
		public string Token { get; set; }
        [Display(Name = "botToken Telegram โรงเรียน")]
        public string ?botToken { get; set; }
        [Display(Name = "chatId LTelegramine โรงเรียน")]
        public string ?chatId { get; set; }
        [Display(Name = "แจ้งเตือน  หนีเรียน")]
        public string alertline { get; set; }
        [Display(Name = "รู้แบบการเรียงข้อมูล")]
        public int ?orderByNo { get; set; }
        [Display(Name = "สังกัด")]
        public string ?Affiliation { get; set; }
        [Display(Name = "สถานะแก้ไขห้องเรียน")]
        public string ?statusupdatefloor { get; set; }
        [Display(Name = "คะแนนพฤติกรรมที่เพิ่มได้สูงสุดในแต่ละวัน")]
        public int? MaxBehaviorScorePerDay { get; set; }
        public DateTime s_lastupdate { get; set; }
		public systemsetting()
        {
			s_lastupdate= DateTime.Now;
		}
		public string ?status { get; set; }
		public string PhotoUrl { get; set; }
		[Required(ErrorMessage = "Please choose the Profile Photo")]
		[Display(Name = "โลโก้โรงเรียน")]
		[NotMapped]
		public IFormFile ProfilePhoto { get; set; }



        [ForeignKey("s_provinces")]
        public virtual provinces Provinces { get; set; }
        [ForeignKey("s_subdistricts")]
        public virtual subdistricts Subdistricts { get; set; }
        [ForeignKey("s_districts")]
        public virtual districts Districts { get; set; }
      //  [ForeignKey("s_code")]
        //public virtual student Student { get; set; }


        public virtual ICollection<rfid> Rfids { get; set; }
		//public virtual ICollection<student> Students { get; set; }

        // public virtual ICollection<systemsetting> Systemsettings { get; set; }
    }
}

