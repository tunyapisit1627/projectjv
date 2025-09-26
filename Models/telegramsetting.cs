using System;
namespace projectjv.Models
{
	public class telegramsetting 
	{
        public int Id { get; set; }
        public string s_code { get; set; }
        public string BotToken { get; set; } = string.Empty;
        public string ChatId { get; set; } = string.Empty;
        public string ChatType { get; set; }  // "User" หรือ "Group"
        public string ? studentsId { get; set; }
        public string? status { get; set; }
    }
}

