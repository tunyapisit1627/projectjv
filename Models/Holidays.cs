using System;
using System.ComponentModel.DataAnnotations;

namespace projectjv.Models
{
	public class Holidays
    {
        [Key]
        public int HolidayId { get; set; } // Primary Key

        [Required]
        [StringLength(50)]
        public string SchoolCode { get; set; } // School Code
        public string? year { get; set; }
        public int? term { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime HolidayDate { get; set; } // Holiday Date

        [Required]
        [StringLength(255)]
        public string HolidayName { get; set; } // Holiday Name

        public string Description { get; set; } // Additional Description (Optional)
        public string checkname { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now; // Creation Timestamp

        [DataType(DataType.DateTime)]
        public DateTime UpdatedAt { get; set; } = DateTime.Now; // Update Timestamp
    }
    public class HolidayViewModel
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime HolidayDate { get; set; }

        [Required]
        public string HolidayName { get; set; }

        public string Description { get; set; }
        public string checkname { get; set; }
    }

}

