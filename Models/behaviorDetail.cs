using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace projectjv.Models
{
	public class behaviorDetail
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string year { get; set; }
        public int term { get; set; }
        public string ss_code { get; set; }
        public string s_code { get; set; }
        public string type { get; set; }
        public string tile { get; set; }
        public string detail { get; set; }
        public DateTime dateb { get; set; }
        public string status { get; set; }
        public DateTime lastupdate { get; set; }

    }
}

