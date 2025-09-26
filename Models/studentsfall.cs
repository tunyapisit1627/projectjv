using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class studentsfall
	{
		[Key]
		public int id { get; set; }
		public string ss_code { get; set; }
		public string s_code { get; set; }
        public string? year { get; set; }
        public int? term { get; set; }
        public string s_floor { get; set; }
        public int room_id { get; set; }
        public string c_code { get; set; }
		public string c_name { get; set; }
		public string u_code { get; set; }
		public decimal ?score { get; set; }
		public string ?grade { get; set; }
        public string? newgrade { get; set; }
        public string ?text { get; set; }
		public string ?status { get; set; }
		public int? u_update { get; set; }
		public DateTime lastupdate { get; set; }
        [NotMapped]
        public IFormFile FileExcel { get; set; }

        [ForeignKey("s_code")]
        public virtual student ?Student { get; set; }
        [ForeignKey("u_code")]
        public virtual teacher ?Teacher { get; set; }
    }
	public class gennamestudentsfall
	{
		public string s_code { get; set; }
		public string name { get; set; }
		public string mdg { get; set; }
	}
}

