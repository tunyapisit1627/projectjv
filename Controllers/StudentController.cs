using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using projectjv.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
    public class StudentController : BaseController
    {
        private readonly IWebHostEnvironment _environment;
        private readonly DotnetCoreDbContext _context;

        public StudentController(IWebHostEnvironment environment, DotnetCoreDbContext context)
        {
            _environment = environment;
            _context = context;
        }
        [HttpGet]
        public IActionResult UploadPhotos()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadPhotos(UploadStudentPhotosViewModel model)
        {
            if (model.Photos == null || model.Photos.Count == 0)
            {
                ModelState.AddModelError("", "กรุณาเลือกรูปอย่างน้อย 1 รูป");
                return View(model);
            }

            string basePath = Path.Combine(_environment.WebRootPath, $"Uploads/student/{HttpContext.Session.GetString("s_code")}/pic");

            if (!Directory.Exists(basePath))
                Directory.CreateDirectory(basePath);

            foreach (var photo in model.Photos)
            {
                var fileName = Path.GetFileName(photo.FileName);
                var studentCode = Path.GetFileNameWithoutExtension(fileName);
                var extension = Path.GetExtension(fileName);

                var student =  _context.student.FirstOrDefault(s => s.s_code == studentCode);

                if (student != null)
                {
                    var filePath = Path.Combine(basePath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }

                    student.PhotoUrl = $"/Uploads/student/{HttpContext.Session.GetString("s_code")}/pic/{fileName}";
                    _context.Update(student);
                }
            }

            await _context.SaveChangesAsync();
            ViewBag.Message = "อัปโหลดรูปภาพสำเร็จแล้ว";
            return View();
        }
    }
}

