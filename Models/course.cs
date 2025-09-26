using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace projectjv.Models
{
	public class course
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int id { get; set; }
        [Display(Name = "รหัสโรงเรียน")]
        public string s_code { get; set; }
        public string? year { get; set; }
        public int? term { get; set; }
        [Display(Name = "รหัสวิชา")]
        public string c_code { get; set; }
        [Display(Name = "ชื่อวิชา")]
        public string c_name { get; set; }
        [Display(Name = "ประเภทวิชา")]
        public string c_type { get; set; }
        [Display(Name = "ประเภทรายภาค/รายปี")]
        public string ?c_list { get; set; }
        [Display(Name = "จำนวนหน่วยกิต")]
        [Range(0, int.MaxValue, ErrorMessage = "เลขที่ต้องเป็นตัวเลขตั้งแต่ 0 ขึ้นไป")]
        public decimal credit { get; set; }
        [Column(TypeName = "TEXT")]
        public string ?explain { get; set; }
        public int u_id { get; set; }
        public int ?categoryId { get; set; }
        public string status { get; set; }
        public DateTime? lastupdate { get; set; }

        [ForeignKey("u_id")]
        public virtual Account account { get; set; }
        public virtual  ICollection<D_Course> D_Courses { get; set; }

      //  public virtual ICollection<student> Students { get; set; }

    }
    public class D_Course
    {
        [Key]
        public int h_id { get; set; }
        public int no { get; set; }
        public string name { get; set; }
        public decimal score { get; set; }
        public string s_code { get; set; }

        [ForeignKey("h_id")]
        public virtual course Course { get; set; }

    }
}

