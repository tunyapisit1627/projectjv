using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
    public class teacher
    {
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.None)]
        [Key]
        [Display(Name = "รหัสบัตรประชาชน")]
        public string t_Code { get; set; }
        public string s_code { get; set; }
        [Display(Name = "ฝ่าย/หมวด")]
        public string categoryId { get; set; }
        [Display(Name = "คำนำหน้า")]
        public int titleId { get; set; }
        [Display(Name = "ชื่อ")]
        public string fname { get; set; }
        [Display(Name = "นามสกุล")]
        public string lname { get; set; }

        public string user { get; set; }
        public string pass { get; set; }
        public string ?PhotoUrl { get; set; }

        [Required(ErrorMessage = "Please choose the Profile Photo")]
        [Display(Name = "Profile Photo")]
        [NotMapped]
        public IFormFile ProfilePhoto { get; set; }
        [Display(Name = "กลุ่มผู้ใช้งาน")]
        public string g_code { get; set; }
        public string status { get; set; }
        [Required(ErrorMessage = "Please choose the File Excel")]
        [Display(Name = "File Excel")]
        [NotMapped]
        public IFormFile FileExcel { get; set; }


        ///ดึงอีกตาราง
        ///
        //  public ICollection<category> categories { get; set; }
        //  public ICollection<title> titles { get; set; }
        [ForeignKey("titleId")]
        public virtual title title { get; set; }
        //[ForeignKey("categoryId")]
        //public virtual category? Category { get; set; }
        // [ForeignKey("t_Code")]
        //  public virtual Account Account { get; set; }
        public ICollection<Account> Account { get; set; }
        public ICollection<studentsfall> studentsfalls { get; set; }
        public ICollection<period> period { get; set; }


    }
}

