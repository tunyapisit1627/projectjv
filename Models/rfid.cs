using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class rfid
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int id { get; set; }
        [Display(Name = "รหัสนักเรียน")]
        public string s_code { get; set; }
        [Display(Name = "รหัส RFID")]
        public string ?idrfid { get; set; }
        public string ss_code { get; set; }

        public string s_staus { get; set; }
        public DateTime? lastupdate { get; set; }

        [ForeignKey("s_code")]
        public virtual student Student { get; set; }
        [ForeignKey("ss_code")]
        public virtual systemsetting Systemsetting { get; set; }
    }
}

