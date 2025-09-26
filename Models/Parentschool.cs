using System;
using DocumentFormat.OpenXml.Wordprocessing;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class Parentschool
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int ?id { get; set; }
        public string ?ss_code { get; set; }
        public int ?no { get; set; }
        [Display(Name = "เลือกตัวแทน")]
        [Required(ErrorMessage = "กรุณาเลือกตัวแทน")]
        public int ?n_id { get; set; }
        [Display(Name = "ตำแหน่ง")]
        [Required(ErrorMessage = "กรุณาเลือกตำแหน่ง")]
        public string  ?position { get; set; }

        public int ?u_id { get; set; }
        public string ?status { get; set; }
        public DateTime? lastupdate { get; set; }

        [ForeignKey("n_id")]
        public virtual network ?Network { get; set; }
    }
}

