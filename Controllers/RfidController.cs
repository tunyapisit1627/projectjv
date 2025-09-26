
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using projectjv.Models;
using Microsoft.AspNetCore.Authentication;
using System.Data;
using System.Net.Http;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using DocumentFormat.OpenXml.Drawing.Charts;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp;


// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
    public class RfidController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DotnetCoreDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly LineAlert _LineAlert = new LineAlert();
        private readonly HttpClient httpClient;
       
        public RfidController(ILogger<HomeController> logger, DotnetCoreDbContext context, IWebHostEnvironment env)
        {
            _logger = logger;
            _context = context;
            _env = env;
            httpClient = new HttpClient();
            //  OnGet();
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting IHostedService...");

            httpClient.GetAsync("<Endpoint URL>");

            return Task.CompletedTask;
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("StoppingIHostedService...");
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            httpClient?.Dispose();
        }
        List<level> Getlevel1(string s_code)
        {
            List<level> data = _context.level.Where(z => z.s_code == s_code).ToList();
            return data;
        }
        public List<room> Getlrrom1(string s_code, string levelId)
        {
            List<room> data = _context.room.Where(z => z.s_code == s_code && z.level_id == levelId).OrderBy(x => x.id).ToList();
            return data;
        }
        [SessionCheck]
        public IActionResult frmrfid()
        {
            ViewBag.levelData = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "name", "name");
            ViewBag.currentTypelevel = "";
            ViewBag.currentTyperoom = 0;
            return View();
        }
        [SessionCheck]
        public IActionResult frmCapture()
        {
            return View();
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> frmrfid(string level, int room)
        {
            ViewBag.levelData = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");

            var sqlstudents = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == level&&x.s_staus=="1").ToListAsync();
            if (level == null)
            {
                Notify("กรุณาเลือกสายชั้นก่อน", "ตรวจสอบ", notificationType: NotificationType.error);
                ViewBag.currentTypelevel = "";
                ViewBag.currentTyperoom = 0;
                return View();
            }
            else
            {
                ViewBag.currentTypelevel = level;
            }
            if (room == null || room == 0)
            {
                ViewBag.currentTyperoom = 0;
            }
            else
            {
                ViewBag.currentTyperoom = room;
                sqlstudents = sqlstudents.Where(x => x.room_id == room).ToList();
            }
            ViewBag.rfid = await _context.rfid.Where(x => x.ss_code == HttpContext.Session.GetString("s_code")).ToListAsync();
            return View(sqlstudents);
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> insertRfid(string s_code, string rfid)
        {
            string a = "0";
            if (rfid != null || rfid != "")
            {
                var sqlRfid = await _context.rfid.Where(x => x.idrfid == rfid).AsNoTracking().FirstOrDefaultAsync();
                var sqlRfidcode = await _context.rfid.Where(x => x.s_code == s_code).AsNoTracking().FirstOrDefaultAsync();
                var sqlstu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == s_code).AsNoTracking().FirstOrDefaultAsync();
                if (sqlstu != null)
                {
                    if (sqlstu.PhotoUrl == "" || sqlstu.PhotoUrl == null|| sqlstu.PhotoUrl!=s_code+".jpg")
                    {
                        await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == s_code)
                            .ExecuteUpdateAsync(x=>x.SetProperty(i=>i.PhotoUrl,s_code+".jpg"));
                    }
                }
                if (sqlRfid == null)
                {
                    if (sqlRfidcode == null)
                    {
                        var insertsql = new rfid();
                        insertsql.idrfid = rfid;
                        insertsql.ss_code = HttpContext.Session.GetString("s_code");
                        insertsql.s_code = s_code;
                        insertsql.s_staus = "1";
                        insertsql.lastupdate = DateTime.Now;

                        await _context.rfid.AddAsync(insertsql);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        if (rfid == null)
                        {
                            await _context.rfid.Where(x => x.id == sqlRfidcode.id).ExecuteDeleteAsync();
                        }
                        else
                        {
                            await _context.rfid.Where(x => x.s_code == s_code)
                           .ExecuteUpdateAsync(x => x.SetProperty(i => i.idrfid, rfid));
                        }
                       
                    }
                    
                }
                else
                {
                    a = "1";
                }
            }
            else
            {
                var sqlRfid = await _context.rfid.Where(x => x.s_code == s_code&&x.ss_code==HttpContext.Session.GetString("s_code")).AsNoTracking().FirstOrDefaultAsync();
                if (sqlRfid != null)
                {
                    await _context.rfid.Where(x => x.id == sqlRfid.id).ExecuteDeleteAsync();
                }
            }
            return Json(a);
        }

        [HttpPost]
        public IActionResult UploadImage([FromBody] uploadFileRfid imageData)
        {
            var filename = $"{imageData.s_code}.jpg";
            var filePath = Path.Combine(_env.WebRootPath+ "/Uploads/test", filename);
            using(var fs=new FileStream(filePath,FileMode.Create))
            {
               using(var bw =new BinaryWriter(fs))
                {
                    var data = Convert.FromBase64String(imageData.imageData.ToString().Split(',')[1]);
                    bw.Write(data);
                    bw.Close();
                }
                fs.Close();
            }
          
            var newHeight = 262;
            var newWidth = 300;
            using var image1 = SixLabors.ImageSharp.Image.Load(filePath);
            var ratio = (double)image1.Width / (double)image1.Height;
            
            image1.Mutate(x => x.Resize(newWidth, newHeight));
            image1.Save(System.IO.Path.Combine(_env.WebRootPath + "/Uploads/test", filename));
            return Json(new { success = true, imagePath = filePath });
        }
        [HttpPost]
        public IActionResult GetPartialViewCappic(string s_code)
        {
            var model = _context.student.Where(x => x.s_code == s_code&&x.studentcol==HttpContext.Session.GetString("s_code")).FirstOrDefault();
            return PartialView("_popupCappic", model);
        }
    }
}

