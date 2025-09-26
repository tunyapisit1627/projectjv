using System;
using DocumentFormat.OpenXml.Wordprocessing;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class menusub
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key, Column(Order = 0)]
        public int id { get; set; }
        [Display(Name = "ชื่อเมนู")]
        public string ?name { get; set; }
        public string ?m_action { get; set; }
        public string ?m_controller { get; set; }
       
        public string ?l_class { get; set; }
        public string ?a_class { get; set; }
        public string ?i_class { get; set; }
        public string ?route { get; set; }
        public string ?status { get; set; }
       public DateTime ?lastupdate { get; set; }

       // public string s_code { get; set; }
        [Display(Name = "รหัสผู้ใช้่")]
      //  public int u_id { get; set; }
        public int m_id { get; set; }
        [ForeignKey("m_id")]
        public virtual menumain Menumain { get; set; }
        public ICollection<menusubregister> menusubregisters { get; set; }
    }
}

