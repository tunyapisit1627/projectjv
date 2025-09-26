using System;
namespace projectjv.Models
{
	public class scantime
	{
		public int id { get; set; }
		public string ?scanid { get; set; }
		public string ? scan_date { get; set; }
		public string ? scan_time { get; set; }
		public string ? status { get; set; }
		public DateTime ? timestemp { get; set; }
		public string ? device_name { get; set; }
		public DateTime ? add_time { get; set; }
    }
}

