using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class Dcouseregister
	{
        [Key]
        public int h_id { get; set; }
        public int no { get; set; }
        public string ss_code { get; set; }
        public string c_code { get; set; }
        public decimal Fullscore { get; set; }
        public decimal score { get; set; }
        public int u_id { get; set; }
        public string status { get; set; }
        public DateTime lastupdate { get; set; }
    }
}

