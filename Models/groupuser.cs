using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace projectjv.Models
{
    public class groupuser
    {
        [Key]
        public int g_Code { get; set; }
        [DisplayName("ชื่อกลุ่มผู้ใช้งาน")]
        public string g_Name { get; set; }
        public string s_Code { get; set; }
        public virtual ICollection<Account> Account{ get; set; }
    }
}

