using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
    public class vehicle
    {
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        [Display(Name = "รหัสนักเรียน")]
        public string s_code { get; set; }
        public string ss_code { get; set; }
        [Display(Name = "ปีการศึกษา")]
        public string year { get; set; }
        [Display(Name = "เทอม")]
        public int term { get; set; }
        [Display(Name = "ชั้นมัธยมศึกษาปีที่")]
        public string s_floor { get; set; }
        [Display(Name = "ห้อง")]
        public int room_id { get; set; }
        [Display(Name = "ประเภทการเดินทาง")]
        public int typevehicleid { get; set; }
        [Display(Name = "ทะเบียนรถ")]
        public string ?tabien { get; set; }
        [Display(Name = "รายละเอียด")]
        public string ?details { get; set; }
        [Display(Name = "รูปด้านหน้า")]
        public string ?PhotoUrl1 { get; set; }
        [Display(Name = "รูปด้านหลัง")]
        public string ?PhotoUrl2 { get; set; }

        [Required(ErrorMessage = "Please choose the Profile Photo")]
        [Display(Name = "รูปด้านหน้า")]
        [NotMapped]
        public IFormFile ProfilePhoto1 { get; set; }
        [Required(ErrorMessage = "Please choose the Profile Photo")]
        [Display(Name = "รูปด้านหลัง")]
        [NotMapped]
        public IFormFile ProfilePhoto2 { get; set; }


        //public string ss_code { get; set; }
        public string ?status { get; set; }
        public int u_id { get; set; }
        public DateTime lastupdate { get; set; }

        [ForeignKey("s_code")]
        public virtual student Student { get; set; }
        [ForeignKey("typevehicleid")]
        public virtual typevehicle Typevehicle { get; set; }


    }
}

