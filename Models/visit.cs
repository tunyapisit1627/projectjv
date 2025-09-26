using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
	public class visit
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
		[Display(Name = "รหัสนักเรียน")]
		public string s_code { get; set; }
		public string ss_code { get; set; }
        [Display(Name = "รหัสประจำตัวประชาชน")]
        public string Idcard { get; set; }
        [Display(Name = "ปีการศึกษา")]
        public string year { get; set; }
        [Display(Name = "เทอม")]
        public int ?term { get; set; }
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
        [Display(Name = "ชื่อเล่น")]
		public string ?nickname { get; set; }
		[Display(Name = "วัน/เดือน/ปีเกิด")]
		public string ?birthday { get; set; }
		[Display(Name = "เชื้อชาติ")]
		public string ?ethnicity { get; set; }
		[Display(Name = "สัญชาติ")]
		public string ?nationality { get; set; }
		[Display(Name = "ศาสนา")]
		public string ?religion { get; set; }
		[Display(Name = "หมู่เลือด")]
		public string ?blood { get; set; }
        [Display(Name = "เบอร์โทร")]
        public string ?s_tel { get; set; }
        [Display(Name = "ชื่อ-สกุล บิดา")]
		public string ?fathername { get; set; }
		[Display(Name = "เลขบัตรประชาชน")]
		[RegularExpression("([1-9][0-9]*)", ErrorMessage = "เลขบัตรประชาชนต้องเป็นตัวเลขเท่านั้น")]
		[StringLength(13, ErrorMessage = "เลขบัตรประชาชนต้องมี 13 ตัวเท่านั้น")]
		public string ?fatheridcard { get; set; }
		[Display(Name = "อาชีพ")]
		public string ?fatheroccupation { get; set; }
		[Display(Name = "รายได้")]
		[RegularExpression("([0-9][0-9]*)", ErrorMessage = "รายได้ต้องเป็นตัวเลขเท่านั้น")]
		public string ?fatherincome { get; set; }
		[Display(Name = "วุฒิการศึกษา")]
		public string ?fatherqualification { get; set; }
		[Display(Name = "ชื่อ-สกุล มารดา")]
		public string ?mothername { get; set; }
		[Display(Name = "เลขบัตรประชาชน")]
		[RegularExpression("([1-9][0-9]*)", ErrorMessage = "เลขบัตรประชาชนต้องเป็นตัวเลขเท่านั้น")]
		[StringLength(13, ErrorMessage = "เลขบัตรประชาชนต้องมี 13 ตัวเท่านั้น")]
		public string ?motheridcard { get; set; }
		[Display(Name = "อาชีพ")]
		public string ?motheroccupation { get; set; }
		[Display(Name = "รายได้")]
		[RegularExpression("([0-9][0-9]*)", ErrorMessage = "รายได้ต้องเป็นตัวเลขเท่านั้น")]
		public string ?motherincome { get; set; }
		[Display(Name = "วุฒิการศึกษา")]
		public string ?motherqualification { get; set; }


		public Boolean parentcheck { get; set; }
        [Display(Name = "ชื่อ-สกุล ผุ้ปกครอง")]
		public string ?parentname { get; set; }
		[Display(Name = "เลขที่บัตรประชาชน")]
		public string ?parentidcard { get; set; }
		[Display(Name = "เบอร์โทรศัพท์")]
		public string ?parenttel { get; set; }
		[Display(Name = "ความสัมพันธ์ของผู้ปกครองและนักเรียน")]
		public string ?parentrelationship { get; set; }
		[Display(Name = "อาชีพ")]
		public string ?parentoccupation { get; set; }
        public string ?parentoccupationtext { get; set; }
        [Display(Name = "วุฒิการศึกษา")]
		public string ?parentqualification { get; set; }
		[Display(Name = "สถานภาพของบิดา-มารดา")]
		public string ?parentalstatus { get; set; }
		[Display(Name = "สถานภาพของบิดา-มารดา อื่นๆ")]
		public string ?parentaltext { get; set; }
		[Display(Name = "บ้านเลขที่")]
		public string ?housenumber { get; set; }
		[Display(Name = "หมู่ที่")]
		public string ?Moo { get; set; }
		[Display(Name = "หมู่บ้าน")]
		public string ?village { get; set; }
		[Display(Name = "ถนน")]
		public string ?road { get; set; }
		[Display(Name = "ซอย")]
		public string ?alley { get; set; }
		[Display(Name = "จังหวัด")]
		public int s_province { get; set; }
		[Display(Name = "อำเภอ")]
		public int s_prefecture { get; set; }
		[Display(Name = "ตำบล")]
		public int s_district { get; set; }
		[Display(Name = "รหัสไปรษณีย์")]
		public string s_zipcode { get; set; }
        [Display(Name = "นักเรียนพักอาศัยอยู่กับ(ตอบเพียง 1 ข้อ)")]
        public string ?live { get; set; }
        [Display(Name = "นักเรียนพักอาศัยอยู่กับ(ตอบเพียง 1 ข้อ) อื่นๆ")]
        public string ?livetxt { get; set; }
        [Display(Name = "เลือกข้อมูลสุขภาพ")]
        public string ?health { get; set; }

        ///ส่วนที่2
        //	[Display(Name = "DecimalValueForExample", ResourceType = typeof(Properties.Resources))]
        [Display(Name = "บ้านพักอาศัยของ")]
        public string ?residenceof { get; set; }
        [Display(Name = "ลักษณะบ้าน")]
        public string ?housestyle { get; set; }
		public string ?housestyletxt { get; set; }
        [DisplayFormat(DataFormatString = "{0:0.###}", ApplyFormatInEditMode = true)]
		[Range(0d, (double)decimal.MaxValue, ErrorMessage = "ระยะทางต้องเป็นตัวเลขเท่านั้น")]
		[Required]
		[Display(Name = "ระยะทางระหว่างบ้านไปโรงเรียน(ไป/กลับ) ใส่เป็น กิโลเมตร")]
		public string ?distance { get; set; }
		[Range(0d, (double)decimal.MaxValue, ErrorMessage = "เวลาต้องเป็นตัวเลขเท่านั้น")]
		[Display(Name = "ใช้เวลาเดินทาง (ใส่เป็น ชั่วโมงต่อนาที)")]
		public string ?timedistance { get; set; }

        [Display(Name = "การเดินทางของนักเรียนไปโรงเรียน")]
		public string ?travelstyle { get; set; }
        public string ?travelstyletxt { get; set; }
        [Range(0d, (double)decimal.MaxValue, ErrorMessage = "ค่าเดินทางต้องเป็นตัวเลขเท่านั้น")]
		[Display(Name = "ค่าเดินทาง(ไป-กลับ)")]
		public string ?pricetypetravel { get; set; }






        [Display(Name = "สภาพแวดล้อมของบ้าน")]
		public string ?environment { get; set; }
        [Display(Name = "สมาชิกในครอบครัวนักเรียนสนิทสนมกับใครมากที่สุด")]
        public string ?intimate { get; set; }
        public string ?intimatetxt { get; set; }
        [Display(Name = "วิธีการที่ผู้ปกครองอบรมเลี้ยงดูนักเรียน")]
        public string ?nurture { get; set; }
        public string ?nurturetxt { get; set; }
        [Display(Name = "การสนับสนุนด้านการเรียน(สอนการบ้าน/ให้เรียนพิเศษ/จัดหาสื่อ เครื่องมือเพื่อการเรียนรู้)")]
        public string ?support { get; set; }
        public string ?supporttxt { get; set; }
        [Display(Name = "ทุนการศึกษาที่เคยได้รับ")]
        public string ?capital { get; set; }
        public string ?capitaltxt { get; set; }
        [DisplayFormat(DataFormatString = "{0:0.###}", ApplyFormatInEditMode = true)]
        [Range(0d, (double)decimal.MaxValue, ErrorMessage = "ระยะทางต้องเป็นตัวเลขเท่านั้น")]
        public string ?capitalprice { get; set; }

       // [Display(Name = "นักเรียนในปกครองของท่านมีความสามารถพิเศษด้านใด")]
       // public string talent { get; set; }




        ///ส่วนที่ 3
        ///
        [Display(Name = "ความรับผิดชอบงานที่บ้าน")]
		public string ?housework { get; set; }
		[Display(Name = "ความรับผิดชอบด้านการเรียน")]
		public string ?academic { get; set; }
		[Display(Name = "ความประทับใจของพ่อแม่")]
		public string ?impressed { get; set; }
		[Display(Name = "นักเรียนมีความสามารถพิเศษคือ")]
		public string ?talent { get; set; }
		public string ?talenttxt { get; set; }
        [Display(Name = "นักเรียนมีความสามารถพิเศษคือ")]
        public string? talent1 { get; set; }
        [Display(Name = "ต้องการให้โรงเรียนช่วยเหลือ")]
		public string ?help { get; set; }
		[Display(Name = "ผู้ให้ข้อมูล")]
	    public string ?informationname { get; set; }


        [Display(Name = "ลักษณะการดำเนินชีวิตและกิจกรรมเมื่อนักเรียนอยู่ที่บ้าน ในเวลาว่าง")]
        public string ?sparetime { get; set; }
        public string ?sparetimetxt { get; set; }



        /// <summary>
        /// //ส่วนที่ 4
        /// </summary>
        ///
        [Display(Name = "ชื่อ-สกุล นักเรียน")]
		public string ?mapname { get; set; }
		[Display(Name = "ชื่อเล่น")]
		public string ?mapnikename { get; set; }
		[Display(Name = "เบอร์โทร")]
		public string ?mapstutel { get; set; }
		[Display(Name = "ผู้ปกครอง")]
		public string ?mapparentname { get; set; }
		[Display(Name = "ชื่อเล่น")]
		public string ?mapparentnikename { get; set; }
		[Display(Name = "เบอร์โทร")]
		public string ?mapparenttel { get; set; }
		[Display(Name = "ความสัมพันธ์ของผู้ปกครองกับนักเรียน")]
		public string ?maprelationship { get; set; }
        [Display(Name = "ละติจูด ไม่ทราบใส่ -")]
        public string Lat { get; set; }
        [Display(Name = "ลองจิจูด ไม่ทราบใส่ -")]
        public string lLong { get; set; }



        /// <summary>
        /// รูปภาพ
        /// </summary>
        ///
        [Display(Name = "รูปนอกบ้าน")]
		public string PhotoUrl1 { get; set; }
		[Display(Name = "รูปในบ้าน")]
		public string PhotoUrl2{ get; set; }
        [Display(Name = "รูปอื่นๆ")]
        public string ?PhotoUrl3 { get; set; }

        [Required(ErrorMessage = "Please choose the Profile Photo")]
		[Display(Name = "รูปในบ้าน")]
		[NotMapped]
		public IFormFile ProfilePhoto1 { get; set; }
        [Required(ErrorMessage = "Please choose the Profile Photo")]
        [Display(Name = "รูปนอกบ้าน")]
        [NotMapped]
        public IFormFile ProfilePhoto2 { get; set; }
        [Required(ErrorMessage = "Please choose the Profile Photo")]
        [Display(Name = "รูปเพิ่มเติม")]
        [NotMapped]
        public IFormFile ProfilePhoto3 { get; set; }


        //public string ss_code { get; set; }
        public string status { get; set; }
		public int ?u_id { get; set; }
		public DateTime lastupdate { get; set; }

		[ForeignKey("s_code")]
		public virtual student Student { get; set; }
        [ForeignKey("s_province")]
        public virtual provinces Provinces { get; set; }
        [ForeignKey("s_district")]
        public virtual subdistricts Subdistricts { get; set; }
        [ForeignKey("s_prefecture")]
        public virtual districts Districts { get; set; }

    }
}

