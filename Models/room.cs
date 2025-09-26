using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public class room
	{
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		[Key]
		[Display(Name = "รหัสห้องเรียน")]
		public int id { get; set; }
		[Display(Name = "ชื่อห้องเรียน")]
		public string name { get; set; }
		[Display(Name = "สายชั้น")]
		public string level_id { get; set; }
        [Display(Name = "Token")]
        public string ?token { get; set; }
        [Display(Name = "botToken")]
        public string? botToken { get; set; }
        [Display(Name = "chatId")]
        public string? chatId { get; set; }
        public int levelid { get; set; }
		public DateTime lastupdate { get; set; }
		
		public string s_code { get; set; }


		//public ICollection<level> levels { get; set; }
		[ForeignKey("levelid")]
		public virtual level level { get; set; }

		public virtual ICollection<student> Students { get; set; }
	}
}

