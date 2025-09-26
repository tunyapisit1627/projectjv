using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class network
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
		public int Id { get; set; }
        [Display(Name = "ผู้ปกครองของ")]
        public string s_code { get; set; }
        public string ss_code { get; set; }
        [Display(Name = "ชั้นมัธยมศึกษาปีที่")]
        public string s_floor { get; set; }
        [Display(Name = "ห้อง")]
        public int room_id { get; set; }
        [Display(Name = "คำนำหน้าชื่อ")]
        public string titleId { get; set; }
        [Display(Name = "ชื่อ")]
        public string s_fname { get; set; }
        [Display(Name = "นามสกุล")]
        public string s_lname { get; set; }
        [Display(Name = "ที่อยู่")]
        public string s_address { get; set; }
        [Display(Name = "ตำบล")]
        public string s_district { get; set; }
        [Display(Name = "อำเภอ")]
        public string s_prefecture { get; set; }
        [Display(Name = "จังหวัด")]
        public string s_province { get; set; }
        [Display(Name = "รหัสไปรษณีย์")]
        public string s_zipcode { get; set; }
        [Display(Name = "เบอร์โทร")]
        public string s_tel { get; set; }
        [Display(Name = "สถานภาพ")]
        public string ?s_status { get; set; }
        [Display(Name = "วัน/เดือน/ปีเกิด")]
        public string birthday { get; set; }
        [Display(Name = "ศาสนา")]
        public string ?religion { get; set; }
        [Display(Name = "ปีการศึกษา")]
        public string ?year { get; set; }
        [Display(Name = "อายุ")]
        public string ?age { get; set; }

        //ที่ทำงาน
        [Display(Name = "อาชีพ")]
        public string occupation { get; set; }
        [Display(Name = "ที่อยู่ที่ทำงาน")]
        public string ws_address { get; set; }
        [Display(Name = "ตำบลที่ทำงาน")]
        public string ws_district { get; set; }
        [Display(Name = "อำเภอที่ทำงาน")]
        public string ws_prefecture { get; set; }
        [Display(Name = "จังหวัดที่ทำงาน")]
        public string ws_province { get; set; }
        [Display(Name = "รหัสไปรษณีย์ที่ทำงาน")]
        public string ws_zipcode { get; set; }

        public string? PhotoUrl { get; set; }
        [Required(ErrorMessage = "Please choose the Profile Photo")]
        [Display(Name = "Profile Photo")]
        [NotMapped]
        public IFormFile ProfilePhoto { get; set; }

        [Display(Name = "ตำแหน่ง")]
        [Required(ErrorMessage = "กรุณาเลือกตำแหน่ง")]
        public string ?position { get; set; }

        public int u_id { get; set; }
        public string status { get; set; }
        public DateTime lastupdate { get; set; }


        public ICollection<networkgroup> networkgroups { get; set; }
        public ICollection<Parentschool> parentschools { get; set; }

    }
}

