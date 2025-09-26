using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public class typebehavior
	{
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		[Key]
		public int id { get; set; }
		public string s_code { get; set; }
		[Display(Name = "ชื่อพฤติกรรม")]
		public string name { get; set; }
		[Range(1, int.MaxValue, ErrorMessage = "คะแนนความประพฤติ 1 ขึ้นไป")]
		public int score { get; set; }
		public string status { get; set; }
		public DateTime lastupdate { get; set; }
	}
}

