using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public class level
	{
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		[Key, Column(Order = 0)]
		public int id { get; set; }
		public string name { get; set; }
		public string level_id { get; set; }
		public string s_code { get; set; }
		public string Token { get; set; }
		public string ?botToken { get; set; }
		public string ?chatId { get; set; }
        //public virtual List<room> Rooms { get; set; }

        public virtual ICollection<room> rooms { get; set; }    
    }
}

