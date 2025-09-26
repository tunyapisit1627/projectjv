using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
	public class tutorial
	{
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		[Key, Column(Order = 0)]
		public int id { get; set; }
		public string period_id { get; set; }
		public string period_name { get; set; }
		public string ss_code { get; set; }
	}
}

