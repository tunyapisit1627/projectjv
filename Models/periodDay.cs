using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
	public class periodDay
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key, Column(Order = 0)]
        public int id { get; set; }
        public string s_code { get; set; }
        [Display(Name = "คาบ")]
        public string No { get; set; }
        [Display(Name = "เริ่มเวลา")]
        public string starttime { get; set; }
        [Display(Name = "ถึงเวลา")]
        public string endtime { get; set; }
        public DateTime lastupdate { get; set; }
    }
}

