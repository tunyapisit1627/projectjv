using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Emgu.CV.OCR;
using Microsoft.AspNetCore.Mvc;
using projectjv.Models;
using Syncfusion.EJ2.PdfViewer;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
   
    public class PdfViewerController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DotnetCoreDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly PdfRenderer _pdfRenderer;
        public PdfViewerController(ILogger<HomeController> logger, DotnetCoreDbContext context, IWebHostEnvironment env, PdfRenderer pdfViewer)
        {
            _logger = logger;
            _context = context;
            _env = env;
            _pdfRenderer = pdfViewer;
        }

        public ActionResult HandwrittenSignature()
        {
            ViewBag.data = Url.Content("~/Pdf/t1.pdf"); // ✅ ตรวจสอบให้แน่ใจว่าไฟล์อยู่ที่ wwwroot/Pdf/
            return View();
        }
        // [HttpPost("Load")] // ✅ รองรับเฉพาะ POST /PdfViewer/Load
       // [HttpPost("Load")] // ✅ ต้องเป็น POST
        public IActionResult Load()
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Pdf/t1.pdf");

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(new { message = "PDF file not found!" });
            }

            byte[] pdfBytes = System.IO.File.ReadAllBytes(filePath);
            string base64Pdf = Convert.ToBase64String(pdfBytes);

            var response = new Dictionary<string, string>
            {
                { "document", base64Pdf },
                { "fileName", "t1.pdf" }
            };

            return Ok(response); // ✅ ส่ง PDF เป็น JSON
        }
        [HttpPost]
        public IActionResult Unload([FromBody] Dictionary<string, string> jsonObject)
        {
            _pdfRenderer.ClearCache(jsonObject);
            return Content("{}", "application/json");
        }

        [HttpPost("Save")]
        public IActionResult Save([FromBody] Dictionary<string, string> jsonObject)
        {
            byte[] fileBytes = Convert.FromBase64String(jsonObject["data"]);
            string savedFilePath = Path.Combine(_env.WebRootPath, "pdf", "SignedDocument.pdf");

            System.IO.File.WriteAllBytes(savedFilePath, fileBytes);

            return Json(new { path = savedFilePath });
        }
    }
}

