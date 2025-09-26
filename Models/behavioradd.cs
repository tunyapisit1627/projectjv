using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
	public class behavioradd
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int id { get; set; }
        [Display(Name = "รหัสโรงเรียน")]
        public string ss_code { get; set; }
        [Display(Name = "รหัสนักเรียน")]
        public string s_code { get; set; }
        public string? s_year { get; set; }
        public int? term { get; set; }
        public DateTime? checkdate1 { get; set; }
        public string? checkdate { get; set; }
        [Display(Name = "ชั้นมัธยมศึกษาปีที่")]
        public string? s_floor { get; set; }
        [Display(Name = "ห้อง")]
        public int? room_id { get; set; }
        [Display(Name = "พฤติกรรมเรื่อง")]
        public string titlebehavior { get; set; }
        [Display(Name = "รายละเอียดพฤติกรรม")]
        public string? textbehavior { get; set; }
        public string? photourl { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "เลขที่ต้องเป็นตัวเลขตั้งแต่ 1 ขึ้นไป")]
        public decimal score { get; set; }
        public int u_id { get; set; }
        public string status { get; set; }
        public DateTime? lastupdate { get; set; }


        [ForeignKey("s_code")]
        public virtual student Student { get; set; }

       [ForeignKey("u_id")]
       public virtual Account account { get; set; }
    }
}

