using System;
using DocumentFormat.OpenXml.Wordprocessing;
using System.ComponentModel.DataAnnotations;

namespace projectjv.Models
{
	public class UploadStudentPhotosViewModel
	{
        [Display(Name = "เลือกรูปภาพนักเรียน")]
        public List<IFormFile> Photos { get; set; }
    }
}

