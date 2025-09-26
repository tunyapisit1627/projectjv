using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
    public class typevehicle
    {
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        [Display(Name = "ชื่อประเภทยานพาหนะ")]
        public string name { get; set; }
        public string ss_code { get; set; }
        public string status { get; set; }
        public int? u_id { get; set; }
        public DateTime lastupdate { get; set; }

        public virtual ICollection<vehicle> Vehicles { get; set; }
    }
}

