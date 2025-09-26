using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public class subdistricts
	{
		[Key]
		public int ?id { get; set; }
		public int ?code { get; set; }
		public string ?name_in_thai { get; set; }
		public string ?name_in_english { get; set; }
		public decimal ?latitude { get; set; }
		public decimal ?longitude { get; set; }
		public int ?district_id { get; set; }
		public int ?zip_code { get; set; }
        public virtual ICollection<visit> Visits { get; set; }
        public virtual ICollection<systemsetting> Systemsettings { get; set; }
      //  public virtual ICollection<student> Students { get; set; }
    }
}

