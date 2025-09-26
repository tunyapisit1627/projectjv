using System;
using DocumentFormat.OpenXml.Wordprocessing;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public class menusubregisterGroup
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key, Column(Order = 0)]
        public int id { get; set; }
        public int m_id { get; set; }
        public int s_id { get; set; }
        public int g_id { get; set; }
        public string s_code { get; set; }
        public string? status { get; set; }
        public DateTime? lastupdate { get; set; }
        [ForeignKey("m_id")]
        public virtual menumain Menumain { get; set; }
        [ForeignKey("s_id")]
        public virtual menusub Menusub { get; set; }
    }
}

