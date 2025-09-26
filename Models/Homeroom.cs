using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public class Homeroom
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int id { get; set; }
        public string s_code { get; set; }
        public string? year { get; set; }
        public int? term { get; set; }
        public DateTime? checkdate1 { get; set; }
        public string? checkdate { get; set; }
        [Display(Name = "ชั้นมัธยมศึกษาปีที่")]
        public string? s_floor { get; set; }
        [Display(Name = "ห้อง")]
        public int? room_id { get; set; }
        [Display(Name = "รายละเอียด")]
        public string text { get; set; }

        public int u_id { get; set; }
        public string status { get; set; }
        public DateTime? lastupdate { get; set; }
    }
}

