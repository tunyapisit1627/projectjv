using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
namespace projectjv.Models
{
	public class DBuy
	{
		public DBuy()
		{
			lastupdate = DateTime.Now;
		}
		[Key]
		public int no { get; set; }
		public int b_id { get; set; }
		public string name { get; set; }
		public decimal price { get; set; }
		public int unit { get; set; }
		public decimal total { get; set; }

        public string status { get; set; }
        public DateTime lastupdate { get; set; }
		
    }
}

