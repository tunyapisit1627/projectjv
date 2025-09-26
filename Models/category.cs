using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace projectjv.Models
{
    public class category
    {
        [Key]
        [DisplayName("#")]
        public int categoryId { get; set; }
        [Required(ErrorMessage = "Please enter the full name!")]
        [DisplayName("หมวด/ฝ่าย")]
        public string ?categoryName { get; set; }
        public string ?s_Code { get; set; }
       //  public ICollection<teacher> ?teachers { get; set; }
    }
}

