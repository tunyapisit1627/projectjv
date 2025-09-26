using System;
using System.ComponentModel.DataAnnotations;

namespace projectjv.Models
{
	public class Dcourse
	{   
        [Key]
        public int hid { get; set; }
        public int no { get; set; }
        public string name { get; set; }
        public string d_type { get; set; }
        public decimal score { get; set; }
        public string note { get; set; }      
        public string c_code { get; set; }
        public string s_code { get; set; }
        public string status { get; set; }
        public DateTime lastupdate { get; set; }
    }
}

