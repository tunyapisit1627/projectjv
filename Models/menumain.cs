using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
	public class menumain
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key, Column(Order = 0)]
        public int id { get; set; }
        [Display(Name = "ชื่อเมนูหลัก")]
        public string name { get; set; }
        public string u_class { get; set; }
        public string status { get; set; }
        public string s_code { get; set; }
        public ICollection<menusub> menusubs { get; set; }
        public ICollection<menumainregister> menumainregisters { get; set; }
    }
}

