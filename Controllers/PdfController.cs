using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using projectjv.Models;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Globalization;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.AspNetCore.Authentication;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Drawing;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Syncfusion.Pdf.Tables;
using System.Data;
using Syncfusion.Pdf.Grid;
using PointF = Syncfusion.Drawing.PointF;
using RectangleF = Syncfusion.Drawing.RectangleF;
using Color = Syncfusion.Drawing.Color;
using SizeF = Syncfusion.Drawing.SizeF;
using SixLabors.ImageSharp.PixelFormats;
using System.Drawing;
using Syncfusion.Pdf.Parsing;
using DocumentFormat.OpenXml.Drawing;
using System.Runtime.ConstrainedExecution;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Spreadsheet;
using SixLabors.ImageSharp.Drawing;
using System.Reflection.Metadata;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DocumentFormat.OpenXml.Vml;
using System.Runtime.Intrinsics.Arm;
using DocumentFormat.OpenXml.Office2010.Word;
using System.IO;
using Syncfusion.Pdf.Parsing;
//using static OpenCvSharp.Stitcher;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Syncfusion.EJ2.Notifications;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
    public class PdfController : BaseController
    {
        DateTimeFormatInfo usDtfi = new CultureInfo("th-TH", false).DateTimeFormat;
        private readonly ILogger<HomeController> _logger;
        private readonly DotnetCoreDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly Dayof _Dayof = new Dayof();
        // private readonly IConfiguration _configuration;
        //    private readonly string genpdfkey = "Mgo+DSMBPh8sVXJxS0d+X1RPcEBDWHxLflFyVWJZdV5xflRPcDwsT3RfQFljTH9VdEdjWnxedHVRRA==";


        public PdfController(ILogger<HomeController> logger, DotnetCoreDbContext context, IWebHostEnvironment env)
        {
            _logger = logger;
            _context = context;
            _env = env;
            // _configuration = configuration;
        }
        //  string tenantsDbConnectionString = _configuration.GetValue<string>("Modules:Tenants:tenantsDb");
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult frmreportday()
        {

            ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            ViewBag.datepickerend = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> frmreportday(string datepickerstart, string datepickerend)
        {

            //   Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);

            if (datepickerstart == null)
            {
                //   ViewBag.CheckName = null;
                ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            }
            else
            {
                //   ViewBag.CheckName = checkItems;
                ViewBag.datetimesatrt = datepickerstart;
            }
            if (datepickerend == null)
            {
                //   ViewBag.CheckName = null;
                ViewBag.datepickerend = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            }
            else
            {
                //   ViewBag.CheckName = checkItems;
                ViewBag.datepickerend = datepickerend;
            }
            var result = Convert.ToDateTime(datepickerstart, usDtfi);
            var resultend = Convert.ToDateTime(datepickerend, usDtfi);

            System.DateTime sdate = Convert.ToDateTime(datepickerstart, usDtfi);
            System.DateTime edate = Convert.ToDateTime(datepickerend, usDtfi);

            var startDateTH = result.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var endDateTH = resultend.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            //Create a new PDF document
            PdfDocument document = new PdfDocument();
            //Set the standard font
            //  PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 20);
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            //Draw the text
            //Add a page to the document
            PdfPage page = document.Pages.Add();
            PdfPage page2 = document.Pages.Add();
            int w = 35;
            int yy = 0;

            //sหน้าแรก
            string pathpic1 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);


            int xx = 10;
            int xx1 = 240;

            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 240;
            int ww3 = 250;

            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            //Create PDF graphics for the page
            PdfGraphics graphics = page2.Graphics;
            PdfGraphics graphics1 = page.Graphics;


            graphics1.DrawImage(image1, new Syncfusion.Drawing.RectangleF(w, 0, 60, 60));
            //Draw the text
            graphics1.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(220, 8));
            graphics1.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(w, 65));
            graphics1.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics1.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics1.DrawString("วันที่ " + nowdate, tFont, PdfBrushes.Black, new PointF(240, 85));

            graphics1.DrawString("เรื่อง รายงานการมาโรงเรียนของนักเรียน", bFont, PdfBrushes.Black, new PointF(w, 105));
            graphics1.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));
            //graphics1.DrawString(todo.subject1, tFont, PdfBrushes.Black, new PointF(65, 105));
            graphics1.DrawString("เรียน ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(w, 135));
            graphics1.DrawString("สิ่งที่ส่งมาด้วย", bFont, PdfBrushes.Black, new PointF(w, 155));
            graphics1.DrawString("1.แบบสรุปรายงานการมาโรงเรียนรายวัน  จำนวน 1 ฉบับ ", tFont, PdfBrushes.Black, new PointF(w + 60, 155));
            graphics1.DrawString("ด้วย ฝ่ายกิจการนักเรียน ได้รับมอบหมายให้ดำเนินการตรวจสอบ เช็คชื่อ การขาด/ลา/มาสาย ", tFont, PdfBrushes.Black, new PointF(w + 60, 195));
            graphics1.DrawString("ในวันที่ " + startDateTH + " ประจำภาคเรียนที่ " + HttpContext.Session.GetInt32("term") + " ปีการศึกษา " + HttpContext.Session.GetString("year") + " ของนักเรียน " + HttpContext.Session.GetString("s_name") + " โดยได้รับ", tFont, PdfBrushes.Black, new PointF(w, 215));
            graphics1.DrawString("การร่วมมือจากครูที่ปรึกษาแต่ละระดับชั้น เป็นอย่างดี  ", tFont, PdfBrushes.Black, new PointF(w, 235));
            graphics1.DrawString("บัดนี้กลุ่มกิจการนักเรียนได้ดำเนินการ เป็นที่เรียบร้อยแล้ว ขอส่งรายงาน ดังกล่าวตามเอกสาร", tFont, PdfBrushes.Black, new PointF(w + 60, 255));
            graphics1.DrawString("ที่แนบดังนี้", tFont, PdfBrushes.Black, new PointF(w, 275));

            graphics1.DrawString("จึงเรียนมาเพื่อโปรดพิจารณา", tFont, PdfBrushes.Black, new PointF(w + 60, 315));

            //ลงชื่อ
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new RectangleF(xx1, 355, ww2, hh1), format1);
            graphics1.DrawString("(" + HttpContext.Session.GetString("Fullname") + ")", tFont, PdfBrushes.Black, new RectangleF(xx1, 375, ww2, hh1), format1);
            graphics1.DrawString("ผู้รายงาน", tFont, PdfBrushes.Black, new RectangleF(xx1, 395, ww2, hh1), format1);

            //ลงชื่อ
            var setting = _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).First();
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new RectangleF(xx1, 420, ww2, hh1), format1);
            graphics1.DrawString("(" + setting.name1 + ")", tFont, PdfBrushes.Black, new RectangleF(xx1, 440, ww2, hh1), format1);
            graphics1.DrawString(setting.titlename1, tFont, PdfBrushes.Black, new RectangleF(xx1, 460, ww2, hh1), format1);

            //ลงชื่อ
            graphics1.DrawString("ความเห็นรองผู้อำนวยการ", tFont, PdfBrushes.Black, new PointF(w, 475));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 495));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 515));
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new RectangleF(xx1, 535, ww2, hh1), format1);
            graphics1.DrawString("(" + setting.name2 + ")", tFont, PdfBrushes.Black, new RectangleF(xx1, 555, ww2, hh1), format1);
            graphics1.DrawString(setting.titlename2, tFont, PdfBrushes.Black, new RectangleF(xx1, 575, ww2, hh1), format1);

            //ลงชื่อ
            graphics1.DrawString("ความเห็นผู้อำนวยการ", tFont, PdfBrushes.Black, new PointF(w, 595));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 615));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 635));
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new RectangleF(xx1, 675, ww2, hh1), format1);
            graphics1.DrawString("(" + setting.nameboss + ")", tFont, PdfBrushes.Black, new RectangleF(xx1, 695, ww2, hh1), format1);
            graphics1.DrawString("ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new RectangleF(xx1, 715, ww2, hh1), format1);


            string pathpic = _env.WebRootPath + "/Uploads/logo/" + HttpContext.Session.GetString("logo");
            FileStream imageStream = new FileStream(pathpic, FileMode.Open, FileAccess.Read);
            PdfBitmap image = new PdfBitmap(imageStream);


            graphics.DrawImage(image, new Syncfusion.Drawing.RectangleF(230, 0, 55, 55));


            graphics.DrawString("รายงานการมาโรงเรียน", BFont, PdfBrushes.Black, new RectangleF(xx, 50, ww1, hh1), format1);
            graphics.DrawString(HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new RectangleF(xx, 70, ww1, hh1), format1);
            graphics.DrawString("วันที่ " + startDateTH, bFont, PdfBrushes.Black, new RectangleF(xx, 90, ww1, hh1), format1);
            // graphics.DrawString("ยินดีต้อนรับ", tFont, PdfBrushes.Black, new PointF(w, 110));


            ///ตาราง
            ///
            //Create a new PDF light table instance.
            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("สายชั้น");
            dataTable.Columns.Add("ทั้งหมด");
            dataTable.Columns.Add("มา");
            dataTable.Columns.Add("ขาด");
            dataTable.Columns.Add("ลา");
            dataTable.Columns.Add("สาย");
            dataTable.Columns.Add("หนี");
            dataTable.Columns.Add("กิจกรรม");
            dataTable.Columns.Add("%");


            double b1 = 0, b2 = 0, b3 = 0, b4 = 0, b5 = 0, b6 = 0, b7 = 0, bsum = 0;
            //Add rows to the DataTable.
            int data = await _context.checkname.CountAsync(x => x.checkdate1 == sdate && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
            if (data > 0)
            {
                var level = await _context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).OrderBy(x => x.id).ToListAsync();
                var roomAll = await _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
                var stuAll = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code")).ToListAsync();
                var checkAll = await _context.checkname.Where(x => x.checkdate == datepickerstart && x.ss_code == HttpContext.Session.GetString("s_code")).ToListAsync();
                foreach (var i in level)
                {
                    //if (i.level_id == "ม.1")
                    // {
                    var room = roomAll.Where(x => x.level_id == i.level_id && x.s_code == HttpContext.Session.GetString("s_code")).OrderBy(x => x.id).ToList();
                    foreach (var y in room)
                    {
                        string a1 = i.level_id + "/" + y.name;
                        int a2 = stuAll.Count(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == i.level_id && x.room_id == Convert.ToInt32(y.name));
                        //จำนวนเช็ค
                        // int z = _context.checkname.Count(x => x.period == "0" && x.c1 == "1" && x.s_floor == i.level_id && x.room_id == Convert.ToInt32(y.name) && x.ss_code == HttpContext.Session.GetString("s_code") && x.checkdate1 == sdate && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));

                        //มา
                        int z1 = checkAll.Count(x => x.period == "0" && x.c1 == "1" && x.s_floor == i.level_id && x.room_id == Convert.ToInt32(y.name) && x.ss_code == HttpContext.Session.GetString("s_code") && x.checkdate1 == sdate && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
                        //ขาด
                        int z2 = checkAll.Count(x => x.period == "0" && x.c1 == "2" && x.s_floor == i.level_id && x.room_id == Convert.ToInt32(y.name) && x.ss_code == HttpContext.Session.GetString("s_code") && x.checkdate1 == sdate && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
                        //ลา
                        int z3 = checkAll.Count(x => x.period == "0" && x.c1 == "3" && x.s_floor == i.level_id && x.room_id == Convert.ToInt32(y.name) && x.ss_code == HttpContext.Session.GetString("s_code") && x.checkdate1 == sdate && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
                        //มาสาย
                        int z4 = checkAll.Count(x => x.period == "0" && x.c1 == "4" && x.s_floor == i.level_id && x.room_id == Convert.ToInt32(y.name) && x.ss_code == HttpContext.Session.GetString("s_code") && x.checkdate1 == sdate && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
                        //หนี
                        int z5 = checkAll.Count(x => x.period == "0" && x.c1 == "5" && x.s_floor == i.level_id && x.room_id == Convert.ToInt32(y.name) && x.ss_code == HttpContext.Session.GetString("s_code") && x.checkdate1 == sdate && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
                        //กิจกรรม
                        int z6 = checkAll.Count(x => x.period == "0" && x.c1 == "6" && x.s_floor == i.level_id && x.room_id == Convert.ToInt32(y.name) && x.ss_code == HttpContext.Session.GetString("s_code") && x.checkdate1 == sdate && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
                        double sum = (Convert.ToDouble(z1 + z6) * 100) / a2;
                        dataTable.Rows.Add(new object[] { a1, a2, z1, z2, z3, z4, z5, z6, sum.ToString("#,###.00") });
                        b1 += a2;
                        b2 += z1;
                        b3 += z2;
                        b4 += z3;
                        b5 += z4;
                        b6 += z5;
                        b7 += z6;
                        yy += 15;
                    }

                    //  }

                }
            }
            else
            {
                Notify("ไม่พบข้อมูลวันที่ " + datepickerstart, notificationType: NotificationType.error);
                return View();
            }
            bsum = ((b2 + b7) * 100) / b1;
            dataTable.Rows.Add(new object[] { "รวม", b1, b2, b3, b4, b5, b6, b7, bsum.ToString("#,###.00") });

            //Assign data source.
            table.DataSource = dataTable;
            //Create PDF light table build style settings instance.
            PdfCellStyle headerStyle = new PdfCellStyle(tFont, PdfBrushes.Black, PdfPens.DarkBlue);
            headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(255, 64, 64));
            headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = tFont;
            defStyle.BackgroundBrush = PdfBrushes.White;
            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.HeaderStyle = headerStyle;
            //Show the header row
            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            //Set layout properties
            PdfLayoutFormat format = new PdfLayoutFormat();
            format.Layout = PdfLayoutType.Paginate;
            table.Style.DefaultStyle = defStyle;
            //Draw light table to the page of PDF document.
            table.Draw(page2, new PointF(10, 110));



            //Draw a table in the template graphics. 
            // graphics.DrawString("ลงชื่อ........................ผู้ตรวจสอบ ", BFont, PdfBrushes.Black, new PointF(10, yy));

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปรายงานการมาโรงเรียน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
            return View();
        }
        [HttpGet]
        public IActionResult frmreportday1()
        {

            ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            ViewBag.datepickerend = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> frmreportday1(string datepickerstart, string datepickerend)
        {

            //   Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);

            if (datepickerstart == null)
            {
                //   ViewBag.CheckName = null;
                ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            }
            else
            {
                //   ViewBag.CheckName = checkItems;
                ViewBag.datetimesatrt = datepickerstart;
            }
            if (datepickerend == null)
            {
                //   ViewBag.CheckName = null;
                ViewBag.datepickerend = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            }
            else
            {
                //   ViewBag.CheckName = checkItems;
                ViewBag.datepickerend = datepickerend;
            }
            var result = Convert.ToDateTime(datepickerstart, usDtfi);
            var resultend = Convert.ToDateTime(datepickerend, usDtfi);

            System.DateTime sdate = Convert.ToDateTime(datepickerstart, usDtfi);
            System.DateTime edate = Convert.ToDateTime(datepickerend, usDtfi);

            var ISOFormat = "s";
            var ThaiCulture = new CultureInfo("th-TH");
            //    var ConfirmDate = DateTime.ParseExact(result.ToString(), ISOFormat, CultureInfo.InvariantCulture);
            var startDateTH = result.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var endDateTH = resultend.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));




            //Create a new PDF document
            PdfDocument document = new PdfDocument();
            //Set the standard font
            //  PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 20);
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            //Draw the text
            //Add a page to the document
            PdfPage page = document.Pages.Add();
            PdfPage page2 = document.Pages.Add();
            int w = 35;
            int yy = 0;

            //sหน้าแรก
            string pathpic1 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);





            //Create PDF graphics for the page
            PdfGraphics graphics = page2.Graphics;
            PdfGraphics graphics1 = page.Graphics;


            graphics1.DrawImage(image1, new RectangleF(w, 0, 60, 60));
            //Draw the text
            graphics1.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics1.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
            graphics1.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics1.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics1.DrawString("วันที่ " + nowdate, tFont, PdfBrushes.Black, new PointF(240, 85));

            graphics1.DrawString("เรื่อง รายงานการสาย ขาด และหนีโรงเรียนของนักเรียน", bFont, PdfBrushes.Black, new PointF(w, 105));
            graphics1.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));
            //graphics1.DrawString(todo.subject1, tFont, PdfBrushes.Black, new PointF(65, 105));
            graphics1.DrawString("เรียน ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(w, 135));
            graphics1.DrawString("สิ่งที่ส่งมาด้วย", bFont, PdfBrushes.Black, new PointF(w, 155));
            graphics1.DrawString("1.รายงานการสายขาดและหนีโรงเรียน  จำนวน 1 ฉบับ ", tFont, PdfBrushes.Black, new PointF(w + 60, 155));
            graphics1.DrawString("ด้วย ฝ่ายกิจการนักเรียน ได้รับมอบหมายให้ดำเนินการตรวจสอบ เช็คชื่อ การขาด/ลา/มาสาย ", tFont, PdfBrushes.Black, new PointF(w + 60, 195));
            graphics1.DrawString("ตั้งแต่วันที่ " + startDateTH + " ถึงวันที่ " + endDateTH + " ประจำภาคเรียนที่ " + HttpContext.Session.GetInt32("term") + " ปีการศึกษา " + HttpContext.Session.GetString("year") + " ของนักเรียน ", tFont, PdfBrushes.Black, new PointF(w, 215));
            graphics1.DrawString(HttpContext.Session.GetString("s_name") + " โดยได้รับการร่วมมือจากครูที่ปรึกษาแต่ละระดับชั้น เป็นอย่างดี  ", tFont, PdfBrushes.Black, new PointF(w, 235));
            graphics1.DrawString("บัดนี้ฝ่ายกิจการนักเรียนได้ดำเนินการ เป็นที่เรียบร้อยแล้ว ขอส่งรายงาน ดังกล่าวตามเอกสาร", tFont, PdfBrushes.Black, new PointF(w + 60, 255));
            graphics1.DrawString("ที่แนบดังนี้", tFont, PdfBrushes.Black, new PointF(w, 275));

            graphics1.DrawString("จึงเรียนมาเพื่อโปรดพิจารณา", tFont, PdfBrushes.Black, new PointF(w + 60, 315));

            //ลงชื่อ
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new PointF(w + 260, 355));
            graphics1.DrawString("(" + HttpContext.Session.GetString("Fullname") + ")", tFont, PdfBrushes.Black, new PointF(w + 270, 375));
            graphics1.DrawString("ผู้รายงาน", tFont, PdfBrushes.Black, new PointF(w + 300, 395));

            //ลงชื่อ
            var setting = _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).First();
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new PointF(w + 260, 415));
            graphics1.DrawString("(" + setting.name1 + ")", tFont, PdfBrushes.Black, new PointF(w + 270, 435));
            graphics1.DrawString(setting.titlename1, tFont, PdfBrushes.Black, new PointF(w + 250, 455));

            //ลงชื่อ
            graphics1.DrawString("ความเห็นรองผู้อำนวยการ", tFont, PdfBrushes.Black, new PointF(w, 475));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 495));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 515));
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new PointF(w + 260, 535));
            graphics1.DrawString("(" + setting.name2 + ")", tFont, PdfBrushes.Black, new PointF(w + 270, 555));
            graphics1.DrawString(setting.titlename2, tFont, PdfBrushes.Black, new PointF(w + 250, 575));

            //ลงชื่อ
            graphics1.DrawString("ความเห็นผู้อำนวยการ", tFont, PdfBrushes.Black, new PointF(w, 595));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 615));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 635));
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new PointF(w + 260, 675));
            graphics1.DrawString("(" + setting.nameboss + ")", tFont, PdfBrushes.Black, new PointF(w + 270, 695));
            graphics1.DrawString("ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(w + 250, 715));


            string pathpic = _env.WebRootPath + "/Uploads/logo/" + HttpContext.Session.GetString("logo");
            FileStream imageStream = new FileStream(pathpic, FileMode.Open, FileAccess.Read);
            PdfBitmap image = new PdfBitmap(imageStream);


            graphics.DrawImage(image, new RectangleF(230, 0, 55, 55));


            graphics.DrawString("รายงานการขาดและหนีโรงเรียน", BFont, PdfBrushes.Black, new PointF(200, 50));
            graphics.DrawString(HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(220, 70));
            graphics.DrawString("ตั้งแต่วันที่  " + startDateTH + " ถึงวันที่ " + endDateTH, bFont, PdfBrushes.Black, new PointF(180, 90));
            // graphics.DrawString("ยินดีต้อนรับ", tFont, PdfBrushes.Black, new PointF(w, 110));


            ///ตาราง
            ///
            //Create a new PDF light table instance.
            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("รหัส");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("ชั้น");
            dataTable.Columns.Add("ขาด");
            dataTable.Columns.Add("หนี");
            dataTable.Columns.Add("สาย");


            double b1 = 0, b2 = 0;
            int c = 1;
            var level = await _context.checkname.Where(x => x.c1 == "2" || x.c1 == "4" || x.c1 == "5").Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.checkdate1 >= sdate && x.checkdate1 <= edate).GroupBy(x => x.s_code).Select(x => new { s_code = x.Key, Count = x.Count() > 1 }).Where(z => z.Count == true).ToListAsync();
            //Add rows to the DataTable.

            if (level.Count > 0)
            {
                var stuAll = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code")).ToListAsync();
                var checkAll = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.checkdate1 >= sdate && x.checkdate1 <= edate).ToListAsync();

                int p = 0;
                foreach (var i in level)
                {
                    try
                    {

                        if (i.Count == true)
                        {
                            var sql = stuAll.Where(x => x.s_code == i.s_code && x.studentcol == HttpContext.Session.GetString("s_code")).FirstOrDefault();
                            int c1 = 0, c2 = 0, c3 = 0; ;
                            // var title = _context.title.Where(x => x.titleId == Convert.ToInt32(name.titleId)).First();
                            string fullname = sql.titleId + "" + sql.s_fname + " " + sql.s_lname;
                            string room = sql.s_floor + "/" + sql.room_id;
                            c1 = checkAll.Count(x => x.period == "0" && x.c1 == "2" && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == sql.s_code && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
                            c2 = checkAll.Count(x => x.c1 == "5" && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == sql.s_code && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
                            c3 = checkAll.Count(x => x.period == "0" && x.c1 == "4" && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == sql.s_code && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
                            if (c1 > 0 || c2 > 0 || c3 > 0)
                            {
                                dataTable.Rows.Add(new object[] { c, i.s_code, fullname, room, c1, c2, c3 });
                                c += 1;
                            }
                        }


                    }
                    catch { }
                }
                p += 1;
            }
            else
            {
                Notify("ไม่พบข้อมูลวันที่ " + datepickerstart + " ถึงวันที่ " + datepickerend, notificationType: NotificationType.error);
                return View();
            }
            // bsum = ((b2 + b7) * 100) / b1;
            // dataTable.Rows.Add(new object[] { "รวม", b1, b2, b3, b4, b5, b6, b7, bsum.ToString("#,###.00") });
            float[] colWidthsaccing4 = { 100, 100, 500, 100, 100, 100 };


            //Assign data source.
            table.DataSource = dataTable;

            //Create PDF light table build style settings instance.
            PdfCellStyle headerStyle = new PdfCellStyle(tFont, PdfBrushes.Black, PdfPens.DarkBlue);
            headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(255, 64, 64));
            headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            PdfStringFormat format2 = new PdfStringFormat();

            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;

            //Set the line Alignment
            format2.LineAlignment = PdfVerticalAlignment.Middle;

            //Set right to left is true

            table.Columns[2].Width = 200;
            table.Columns[2].StringFormat = format2;
            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = tFont;
            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.HeaderStyle = headerStyle;
            //Show the header row
            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            //Set layout properties
            PdfLayoutFormat format = new PdfLayoutFormat();
            format.Layout = PdfLayoutType.Paginate;
            table.Style.DefaultStyle = defStyle;
            //Draw light table to the page of PDF document.
            table.Draw(page2, new PointF(10, 110));



            //Draw a table in the template graphics. 
            // graphics.DrawString("ลงชื่อ........................ผู้ตรวจสอบ ", BFont, PdfBrushes.Black, new PointF(10, yy));

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปรายงานขาดหนี.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
            return View();
        }
        [HttpGet]
        public IActionResult CreateDocument()
        {
            //Create an instance of PdfDocument.

            return View();
        }
        private void DrawFooter(PdfPage page, PdfGrid pdfGrid, List<float> sumOfCells)
        {
            //Create a PDF template.
            PdfTemplate template = new PdfTemplate(page.GetClientSize().Width, 80);

            //Create a table in the footer. 
            PdfGrid footerGrid = new PdfGrid();

            //Get a DataTable.
            DataTable dataTable = CreateFooterDataTable(sumOfCells);

            //Assign a data source.
            footerGrid.DataSource = dataTable;

            //Assign a column with the same existing grid width. 
            footerGrid.Columns[0].Width = pdfGrid.Columns[0].Width + pdfGrid.Columns[1].Width;

            ////Create a grid style to apply to pad for the entire grid. 
            PdfGridStyle gridStyle = new PdfGridStyle();
            gridStyle.CellPadding = new PdfPaddings(3, 3, 3, 3);

            //Apply the style to the grid. 
            footerGrid.Style = gridStyle;

            //Call the BeginCellLayout event handler to apply the style and string format. 
            footerGrid.BeginCellLayout += FooterGrid_BeginCellLayout; ;

            //Draw a table in the template graphics. 
            footerGrid.Draw(template.Graphics, new RectangleF(0, 0, page.GetClientSize().Width, 80));

            //Draw the template on the page graphics of the document.
            page.Graphics.DrawPdfTemplate(template, new PointF(0, page.GetClientSize().Height - 80), new SizeF(page.GetClientSize().Width, 80));

        }
        private void FooterGrid_BeginCellLayout(object sender, PdfGridBeginCellLayoutEventArgs args)
        {
            //Hide the header in the table. 
            if (args.IsHeaderRow)
            {
                args.Skip = true;
            }

            //Create a PDF grid 
            PdfGrid grid = sender as PdfGrid;

            //If it is not a header row, then apply the cell style and string format. 
            if (!args.IsHeaderRow)
            {
                //create and customize the string formats.
                grid.Rows[args.RowIndex].Cells[args.CellIndex].StringFormat = new PdfStringFormat(PdfTextAlignment.Right);

                if (args.CellIndex != grid.Rows[0].Cells.Count - 1)
                {
                    //Set transparent to the respective borders.
                    grid.Rows[0].Cells[args.CellIndex].Style.Borders.Bottom = PdfPens.Transparent;
                    grid.Rows[0].Cells[args.CellIndex].Style.Borders.Right = PdfPens.Transparent;

                    grid.Rows[1].Cells[args.CellIndex].Style.Borders.Top = PdfPens.Transparent;
                    grid.Rows[1].Cells[args.CellIndex].Style.Borders.Right = PdfPens.Transparent;
                }
                else
                {
                    grid.Rows[0].Cells[args.CellIndex].Style.Borders.Bottom = PdfPens.Transparent;
                    grid.Rows[1].Cells[args.CellIndex].Style.Borders.Top = PdfPens.Transparent;
                }
            }
        }
        public DataTable CreateFooterDataTable(List<float> sumOfCells)
        {
            //Create a DataTable.
            DataTable dataTable = new DataTable();

            //Add columns to the DataTable.
            for (int i = 0; i < 9; i++)
            {
                dataTable.Columns.Add();
            }

            //Add rows to the DataTable.
            dataTable.Rows.Add(new object[] { "Hanari Carne", "189081.19", "10949.75", "45880.24", "50306.60", "312013.78", "189739.24", "133186.24", "10911.70" });
            dataTable.Rows.Add(new object[] { "Sum of cells", sumOfCells[0], sumOfCells[1], sumOfCells[2], sumOfCells[3], sumOfCells[4], sumOfCells[5], sumOfCells[6], sumOfCells[7] });

            return dataTable;
        }

        public async Task<IActionResult> frmreportinvite(string s_code, string totol)
        {
            var data = _context.student.Where(x => x.s_code == s_code && x.studentcol == HttpContext.Session.GetString("s_code")).First();
            //  Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            //Create a new PDF document
            PdfDocument document = new PdfDocument();
            //Set the standard font
            //  PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 20);
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            //Draw the text
            //Add a page to the document
            PdfPage page = document.Pages.Add();
            PdfPage page2 = document.Pages.Add();
            int w = 35;
            int yy = 0;

            //sหน้าแรก
            string pathpic1 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);


            var setting = _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).First();


            //Create PDF graphics for the page
            PdfGraphics graphics = page2.Graphics;
            PdfGraphics graphics1 = page.Graphics;


            graphics1.DrawImage(image1, new RectangleF(w, 0, 60, 60));
            //Draw the text
            graphics1.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics1.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
            graphics1.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics1.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics1.DrawString("วันที่ " + nowdate, tFont, PdfBrushes.Black, new PointF(240, 85));

            graphics1.DrawString("เรื่อง ขอเชิญผู้ปกครอง", bFont, PdfBrushes.Black, new PointF(w, 105));
            graphics1.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));
            //graphics1.DrawString(todo.subject1, tFont, PdfBrushes.Black, new PointF(65, 105));
            graphics1.DrawString("เรียน ผู้ปกครองของ " + data.titleId + "" + data.s_fname + " " + data.s_lname, bFont, PdfBrushes.Black, new PointF(w, 135));
            graphics1.DrawString("สิ่งที่ส่งมาด้วย", bFont, PdfBrushes.Black, new PointF(w, 155));
            graphics1.DrawString("1.แบบสรุปรายงานพฤติกรรมนักเรียน  จำนวน 1 ฉบับ ", tFont, PdfBrushes.Black, new PointF(w + 60, 155));
            graphics1.DrawString("ด้วย กลุ่มกิจการนักเรียน " + HttpContext.Session.GetString("s_name") + " ได้ดูแลและตรวจสอบ การมา/ขาด/ลา/มาสาย/หนี", tFont, PdfBrushes.Black, new PointF(w + 60, 195));
            graphics1.DrawString("และพฤติกรรมนักเรียน " + "ประจำภาคเรียนที่ " + HttpContext.Session.GetInt32("term") + " ปีการศึกษา " + HttpContext.Session.GetString("year") + " ของนักเรียน " + HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(w, 215));
            graphics1.DrawString("พบว่า " + data.titleId + "" + data.s_fname + " " + data.s_lname + " นักเรียนในความปกครองของท่าน มีปัญหาด้านพฤติกรรม ซึ่งโดนตัดคะแนนไป", tFont, PdfBrushes.Black, new PointF(w, 235));
            graphics1.DrawString(totol + " คะแนน เกินเกณฑ์ที่โรงเรียนกำหนด กลุ่มกิจการนักเรียน " + HttpContext.Session.GetString("s_name") + " จึงขอเชิญท่าน", tFont, PdfBrushes.Black, new PointF(w, 255));
            graphics1.DrawString("มาปรึกษาหารือเพื่อดูแลแก้ไขพฤติกรรมของนักเรียน ที่ฝ่ายกิจการนักเรียน " + HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(w, 275));
            graphics1.DrawString(" ในวันที่.........เดือน.............................พ.ศ.256.....เวลา...........", tFont, PdfBrushes.Black, new PointF(w, 295));
            graphics1.DrawString("จึงขอความร่วมมือให้ผู้ปกครองมาที่กลุ่มกิจการ ฯ ในวันและเวลาดังกล่าว ตามที่โรงเรียนแจ้ง", tFont, PdfBrushes.Black, new PointF(w + 60, 315));
            graphics1.DrawString("ในหนังสือนี้", tFont, PdfBrushes.Black, new PointF(w, 335));


            graphics1.DrawString("จึงเรียนมาเพื่อทราบ", tFont, PdfBrushes.Black, new PointF(w + 60, 355));


            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new PointF(w + 220, 400));
            graphics1.DrawString("(" + setting.name2 + ")", tFont, PdfBrushes.Black, new PointF(w + 240, 420));
            graphics1.DrawString(setting.titlename2, tFont, PdfBrushes.Black, new PointF(w + 220, 440));

            graphics1.DrawString("......................................................................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(0, 455));

            graphics1.DrawString("ข้าพเจ้า.......................................ผู้ปกครองของ " + data.titleId + "" + data.s_fname + " " + data.s_lname + " นักเรียนชั้น " + data.s_floor + "/" + data.room_id, tFont, PdfBrushes.Black, new PointF(w + 60, 475));
            graphics1.DrawString("ได้รับหนังสือจากทาง" + HttpContext.Session.GetString("s_name") + " ไว้เรียบร้อยแล้ว ", tFont, PdfBrushes.Black, new PointF(w, 495));
            //graphics1.DrawString("(.........) ยินดีมาพบ", tFont, PdfBrushes.Black, new PointF(w , 495));
            // graphics1.DrawString("(.........) ไม่ยินดีมาพบเพราะ.......................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 515));
            graphics1.DrawString("ลงชื่อ......................................ผู้ปกครอง", tFont, PdfBrushes.Black, new PointF(w + 220, 545));
            graphics1.DrawString("(...............................................)", tFont, PdfBrushes.Black, new PointF(w + 220, 565));



            graphics1.DrawString("ผู้รับผิดชอบการแจ้ง", bFont, PdfBrushes.Black, new PointF(w, 600));
            graphics1.DrawString("ลงชื่อ.............................ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w, 620));
            graphics1.DrawString("(..................................)", tFont, PdfBrushes.Black, new PointF(w + 20, 640));
            graphics1.DrawString("ลงชื่อ.............................หัวหน้าระดับ", tFont, PdfBrushes.Black, new PointF(w, 660));
            graphics1.DrawString("(..................................)", tFont, PdfBrushes.Black, new PointF(w + 20, 680));


            /////sหน้าสอง
            ///
            graphics.DrawString("รายงานพฤติกรรม", BFont, PdfBrushes.Black, new PointF(200, 0));
            graphics.DrawString(HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(210, 20));
            graphics.DrawString("ของ " + data.titleId + "" + data.s_fname + " " + data.s_lname, bFont, PdfBrushes.Black, new PointF(200, 40));
            ///ตาราง
            ///
            //Create a new PDF light table instance.
            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("ชั้น");
            dataTable.Columns.Add("ห้อง");
            dataTable.Columns.Add("วันที่");
            dataTable.Columns.Add("คาบ");
            dataTable.Columns.Add("รายละเอียด");
            dataTable.Columns.Add("คะแนน");

            var datab = await _context.behavior.Where(x => x.s_code == s_code && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            int a = 1;
            foreach (var item in datab)
            {
                var result = Convert.ToDateTime(item.checkdate, usDtfi);
                var startDateTH = result.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
                string pp = "";
                if (item.period == "0")
                {
                    pp = "คาบเข้าแถว";
                }
                else
                {
                    pp = item.period;
                }
                dataTable.Rows.Add(new object[] { a, item.s_floor, item.room_id, startDateTH, pp, item.textbehavior, item.score });
                a += 1;
            }


            //Assign data source.
            table.DataSource = dataTable;

            //Create PDF light table build style settings instance.
            PdfCellStyle headerStyle = new PdfCellStyle(tFont, PdfBrushes.Black, PdfPens.DarkBlue);
            headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(255, 64, 64));
            headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            PdfStringFormat format2 = new PdfStringFormat();

            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;

            //Set the line Alignment
            format2.LineAlignment = PdfVerticalAlignment.Middle;

            //Set right to left is true
            table.Columns[0].Width = 30;
            table.Columns[3].Width = 100;
            table.Columns[4].Width = 80;
            table.Columns[5].Width = 200;
            table.Columns[6].Width = 50;
            table.Columns[5].StringFormat = format2;
            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = tFont;
            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.HeaderStyle = headerStyle;
            //Show the header row
            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            //Set layout properties
            PdfLayoutFormat format = new PdfLayoutFormat();
            format.Layout = PdfLayoutType.Paginate;
            table.Style.DefaultStyle = defStyle;
            //Draw light table to the page of PDF document.
            table.Draw(page2, new PointF(10, 60));

            ///จบหน้าสอง



            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปรายงานการมาโรงเรียน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
            // return View();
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
        [HttpGet]
        public IActionResult frmreporcheckname12()
        {

            ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            ViewBag.datepickerend = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
            ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> frmreporcheckname12(string datepickerstart, string datepickerend, string s_floor, int room_id, int cb1)
        {
            if (datepickerstart == null)
            {
                //   ViewBag.CheckName = null;
                ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            }
            else
            {
                //   ViewBag.CheckName = checkItems;
                ViewBag.datetimesatrt = datepickerstart;
            }
            if (datepickerend == null)
            {
                //   ViewBag.CheckName = null;
                ViewBag.datepickerend = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            }
            else
            {
                //   ViewBag.CheckName = checkItems;
                ViewBag.datepickerend = datepickerend;
            }

            if (s_floor == null)
            {
                ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
                ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
                Notify("กรุณาใส่สายชั้นที่ต้องการปริ้นก่อน", notificationType: NotificationType.warning);
                return View();
            }
            var result = Convert.ToDateTime(datepickerstart, usDtfi);
            var resultend = Convert.ToDateTime(datepickerend, usDtfi);

            System.DateTime sdate = Convert.ToDateTime(datepickerstart, usDtfi);
            System.DateTime edate = Convert.ToDateTime(datepickerend, usDtfi);
            var data = await _context.student.Where(x => x.s_floor == s_floor && x.studentcol == HttpContext.Session.GetString("s_code")).ToListAsync();
            var checkAll = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.checkdate1 >= sdate && x.checkdate1 <= edate && x.s_floor == s_floor).ToListAsync();
            var sqlacc = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToListAsync();
            var sqlHomeroom = await _context.homeroom.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.checkdate1 >= sdate && x.checkdate1 <= edate).ToListAsync();
            // Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            //Create a new PDF document
            PdfDocument document = new PdfDocument();
            //Set the standard font
            //  PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 20);
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            //Draw the text
            //Add a page to the document
            PdfPage page = document.Pages.Add();
            // PdfPage page2 = document.Pages.Add();
            int w = 35;
            int yy = 0;

            //sหน้าแรก
            string pathpic1 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);
            var setting = _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).First();


            //Create PDF graphics for the page
            //PdfGraphics graphics = page2.Graphics;
            PdfGraphics graphics1 = page.Graphics;
            graphics1.DrawImage(image1, new RectangleF(w, 0, 60, 60));
            graphics1.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics1.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
            graphics1.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics1.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics1.DrawString("วันที่ " + nowdate, tFont, PdfBrushes.Black, new PointF(240, 85));

            graphics1.DrawString("เรื่อง รายงานการมาเรียน ขาด ลา มาสาย  และหนีโรงเรียนของนักเรียน", bFont, PdfBrushes.Black, new PointF(w, 105));
            graphics1.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));
            //graphics1.DrawString(todo.subject1, tFont, PdfBrushes.Black, new PointF(65, 105));
            graphics1.DrawString("เรียน ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(w, 135));
            graphics1.DrawString("สิ่งที่ส่งมาด้วย", bFont, PdfBrushes.Black, new PointF(w, 155));
            graphics1.DrawString("1.รายงานการมาเรียน ขาด ลา มาสายและหนีโรงเรียน  จำนวน 1 ฉบับ ", tFont, PdfBrushes.Black, new PointF(w + 60, 155));
            graphics1.DrawString("ด้วย กลุ่มกิจการนักเรียน ได้รับมอบหมายให้ดำเนินการตรวจสอบ เช็คชื่อ  การมา/ขาด/ลา/มาสาย ", tFont, PdfBrushes.Black, new PointF(w + 60, 195));
            graphics1.DrawString("ตั้งแต่วันที่ " + datepickerstart + " ถึงวันที่ " + datepickerend + " ประจำภาคเรียนที่ " + HttpContext.Session.GetInt32("term") + " ปีการศึกษา " + HttpContext.Session.GetString("year") + " ของนักเรียนสายชั้น " + s_floor, tFont, PdfBrushes.Black, new PointF(w, 215));
            graphics1.DrawString(HttpContext.Session.GetString("s_name") + " โดยได้รับการร่วมมือจากครูที่ปรึกษาแต่ละระดับชั้น เป็นอย่างดี  ", tFont, PdfBrushes.Black, new PointF(w, 235));
            graphics1.DrawString("บัดนี้กลุ่มกิจการนักเรียนได้ดำเนินการ เป็นที่เรียบร้อยแล้ว ขอส่งรายงาน ดังกล่าวตามเอกสาร", tFont, PdfBrushes.Black, new PointF(w + 60, 255));
            graphics1.DrawString("ที่แนบดังนี้", tFont, PdfBrushes.Black, new PointF(w, 275));

            graphics1.DrawString("จึงเรียนมาเพื่อโปรดพิจารณา", tFont, PdfBrushes.Black, new PointF(w + 60, 315));

            //ลงชื่อ
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new PointF(w + 260, 355));
            graphics1.DrawString("(                               )", tFont, PdfBrushes.Black, new PointF(w + 270, 375));
            graphics1.DrawString("หัวหน้าระดับ", tFont, PdfBrushes.Black, new PointF(w + 300, 395));

            //ลงชื่อ
            // var setting = _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).First();
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new PointF(w + 260, 415));
            graphics1.DrawString("(" + setting.name1 + ")", tFont, PdfBrushes.Black, new PointF(w + 270, 435));
            graphics1.DrawString(setting.titlename1, tFont, PdfBrushes.Black, new PointF(w + 250, 455));

            //ลงชื่อ
            graphics1.DrawString("ความเห็นรองผู้อำนวยการ", tFont, PdfBrushes.Black, new PointF(w, 475));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 495));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 515));
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new PointF(w + 260, 535));
            graphics1.DrawString("(" + setting.name2 + ")", tFont, PdfBrushes.Black, new PointF(w + 270, 555));
            graphics1.DrawString(setting.titlename2, tFont, PdfBrushes.Black, new PointF(w + 250, 575));

            //ลงชื่อ
            graphics1.DrawString("ความเห็นผู้อำนวยการ", tFont, PdfBrushes.Black, new PointF(w, 595));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 615));
            graphics1.DrawString("...........................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 635));
            graphics1.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new PointF(w + 260, 675));
            graphics1.DrawString("(" + setting.nameboss + ")", tFont, PdfBrushes.Black, new PointF(w + 290, 695));
            graphics1.DrawString("ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(w + 270, 715));


            /////sหน้าสอง
            ///
            // graphics.DrawString("รายงานสรุปการเช็คชื่อ", BFont, PdfBrushes.Black, new PointF(200, 0));
            // graphics.DrawString(HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(210, 20));
            //  graphics.DrawString("ของ " + data.titleId + "" + data.s_fname + " " + data.s_lname, bFont, PdfBrushes.Black, new PointF(200, 40));
            ///ตาราง
            ///

            /*// dataTable.Columns.Add("1");
            // dataTable.Columns.Add("2");
            // dataTable.Columns.Add("3");
            // dataTable.Columns.Add("4");
             dataTable.Columns.Add("5");
             dataTable.Columns.Add("6");
             dataTable.Columns.Add("7");
             dataTable.Columns.Add("8");
             dataTable.Columns.Add("9");


             dataTable.Rows.Add(new object[] { "1","1234","ะำหะ", "1", "2", "3", "4","5","6","7","8","9","33" });


             //Assign data source.
             table.DataSource = dataTable;

             
             //Draw light table to the page of PDF document.
             table.Draw(page2, new PointF(10, 60));

            
             */
            PdfSection section = document.Sections.Add();
            //PdfPage page3 = section.Pages.Add();
            // PdfGraphics graphics10 = page3.Graphics;
            int toto = _context.room.Count(x => x.level_id == s_floor && x.s_code == HttpContext.Session.GetString("s_code"));


            DateTime StartDate = sdate;
            DateTime EndDate = edate;
            int DayInterval = 1;

            List<DateTime> dateList = new List<DateTime>();
            while (StartDate <= EndDate)
            {
                for (int j = 1; j <= toto; j++)
                {
                    PdfPage page20 = section.Pages.Add();
                    PdfGraphics graphics20 = page20.Graphics;

                    graphics20.DrawString("รายงานสรุปการเช็คชื่อ", BFont, PdfBrushes.Black, new PointF(200, 0));
                    graphics20.DrawString("วันที่ " + StartDate.ToString("dd/MM/yyyy", new CultureInfo("th-TH")), bFont, PdfBrushes.Black, new PointF(210, 20));
                    graphics20.DrawString("สายชั้น " + s_floor + "/" + j.ToString(), bFont, PdfBrushes.Black, new PointF(230, 40));
                    //Create a new PDF light table instance.
                    //Create a new PDF light table instance.
                    PdfLightTable table = new PdfLightTable();
                    //Create a DataTable.
                    DataTable dataTable = new DataTable();
                    //Add columns to the DataTable
                    dataTable.Columns.Add("ลำดับ");
                    dataTable.Columns.Add("รหัส");
                    dataTable.Columns.Add("ชื่อ-สกุล");
                    dataTable.Columns.Add("เข้าแถว");
                    dataTable.Columns.Add("1");
                    dataTable.Columns.Add("2");
                    dataTable.Columns.Add("3");
                    dataTable.Columns.Add("4");
                    dataTable.Columns.Add("5");
                    dataTable.Columns.Add("6");
                    dataTable.Columns.Add("7");
                    dataTable.Columns.Add("8");
                    dataTable.Columns.Add("9");
                    int no = 1;
                    var datastu = data.Where(x => x.room_id == j).OrderBy(x => x.s_code).ToList();
                    foreach (var s in datastu)
                    {
                        string a0 = "", a1 = "", a2 = "", a3 = "", a4 = "", a5 = "", a6 = "", a7 = "", a8 = "", a9 = "";
                        var ck0 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "0" && x.s_code == s.s_code).FirstOrDefault();
                        if (ck0 != null)
                        {
                            a0 = _Dayof.gentypecheckname(ck0.c1);
                        }
                        else
                        {
                            a0 = "ไม่ได้เช็ค";
                        }
                        var ck1 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "1" && x.s_code == s.s_code).FirstOrDefault();
                        if (ck1 != null)
                        {
                            a1 = _Dayof.gentypecheckname(ck1.c1);
                        }
                        else
                        {
                            a1 = "ไม่ได้เช็ค";
                        }
                        var ck2 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "2" && x.s_code == s.s_code).FirstOrDefault();
                        if (ck2 != null)
                        {
                            a2 = _Dayof.gentypecheckname(ck2.c1);
                        }
                        else
                        {
                            a2 = "ไม่ได้เช็ค";
                        }
                        var ck3 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "3" && x.s_code == s.s_code).FirstOrDefault();
                        if (ck3 != null)
                        {
                            a3 = _Dayof.gentypecheckname(ck3.c1);
                        }
                        else
                        {
                            a3 = "ไม่ได้เช็ค";
                        }
                        var ck6 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "6" && x.s_code == s.s_code).FirstOrDefault();
                        if (ck6 != null)
                        {
                            a6 = _Dayof.gentypecheckname(ck6.c1);
                        }
                        else
                        {
                            a6 = "ไม่ได้เช็ค";
                        }
                        var ck7 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "7" && x.s_code == s.s_code).FirstOrDefault();
                        if (ck7 != null)
                        {
                            a7 = _Dayof.gentypecheckname(ck7.c1);
                        }
                        else
                        {
                            a7 = "ไม่ได้เช็ค";
                        }
                        var ck8 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "8" && x.s_code == s.s_code).FirstOrDefault();
                        if (ck8 != null)
                        {
                            a8 = _Dayof.gentypecheckname(ck8.c1);
                        }
                        else
                        {
                            a8 = "ไม่ได้เช็ค";
                        }
                        var ck9 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "9" && x.s_code == s.s_code).FirstOrDefault();
                        if (ck9 != null)
                        {
                            a9 = _Dayof.gentypecheckname(ck9.c1);
                        }
                        else
                        {
                            a9 = "ไม่ได้เช็ค";
                        }
                        if (s.s_floor == "ม.1" || s.s_floor == "ม.2" || s.s_floor == "ม.3")
                        {
                            a4 = "พัก";
                            var ck5 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "5" && x.s_code == s.s_code).FirstOrDefault();
                            if (ck5 != null)
                            {
                                a5 = _Dayof.gentypecheckname(ck5.c1);
                            }
                            else
                            {
                                a5 = "ไม่ได้เช็ค";
                            }
                        }
                        else
                        {
                            var ck4 = checkAll.Where(x => x.s_floor == s.s_floor && x.room_id == s.room_id && x.checkdate1 == StartDate && x.period == "4" && x.s_code == s.s_code).FirstOrDefault();
                            if (ck4 != null)
                            {
                                a4 = _Dayof.gentypecheckname(ck4.c1);
                            }
                            else
                            {
                                a4 = "ไม่ได้เช็ค";
                            }
                            a5 = "พัก";
                        }



                        string name = s.titleId + "" + s.s_fname + " " + s.s_lname;
                        dataTable.Rows.Add(new object[] { no, s.s_code, name, a0, a1, a2, a3, a4, a5, a6, a7, a8, a9 });
                        no += 1;
                    }

                    table.DataSource = dataTable;
                    //Create PDF light table build style settings instance.
                    PdfCellStyle headerStyle = new PdfCellStyle(tFont, PdfBrushes.Black, PdfPens.DarkBlue);
                    headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(255, 64, 64));
                    headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
                    PdfStringFormat format2 = new PdfStringFormat();

                    //Set the text Alignment
                    format2.Alignment = PdfTextAlignment.Left;

                    //Set the line Alignment
                    format2.LineAlignment = PdfVerticalAlignment.Middle;
                    int x = 30;
                    //Set right to left is true
                    table.Columns[0].Width = 30;
                    table.Columns[1].Width = 30;
                    table.Columns[2].Width = 120;
                    table.Columns[3].Width = 40;
                    table.Columns[4].Width = x;
                    table.Columns[5].Width = x;
                    table.Columns[6].Width = x;
                    table.Columns[7].Width = x;
                    table.Columns[8].Width = x;
                    table.Columns[9].Width = x;
                    table.Columns[10].Width = x;
                    table.Columns[11].Width = x;
                    table.Columns[12].Width = x;

                    table.Columns[2].StringFormat = format2;
                    PdfCellStyle defStyle = new PdfCellStyle();
                    defStyle.Font = ttFont;
                    defStyle.BackgroundBrush = PdfBrushes.White;

                    // defStyle.BorderPen = borderPen;
                    defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

                    table.Style.HeaderStyle = headerStyle;
                    //Show the header row
                    table.Style.ShowHeader = true;

                    //Repeate header in all the pages
                    table.Style.RepeatHeader = true;
                    //Set header data from column caption
                    table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                    //Set layout properties
                    PdfLayoutFormat format = new PdfLayoutFormat();
                    format.Layout = PdfLayoutType.Paginate;
                    table.Style.DefaultStyle = defStyle;
                    table.Draw(page20, new PointF(10, 60));

                    ///ลงชื่อที่ปรึกษา
                    ///
                    var acc = sqlacc.Where(x => x.s_floor == s_floor && x.room_id == j).ToList();
                    if (acc.Count > 0)
                    {
                        graphics20.DrawString("ลงชื่อ......................................ที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w, 700));
                        graphics20.DrawString("(" + acc[0].Fullname + ")", tFont, PdfBrushes.Black, new PointF(w + 20, 720));
                    }
                    if (acc.Count > 1)
                    {
                        graphics20.DrawString("ลงชื่อ......................................ที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 300, 700));
                        graphics20.DrawString("(" + acc[1].Fullname + ")", tFont, PdfBrushes.Black, new PointF(w + 320, 720));
                    }

                    if (cb1 == 1)
                    {
                        PdfPage page21 = section.Pages.Add();
                        PdfGraphics graphics21 = page21.Graphics;
                        graphics21.DrawString("รายงานโฮมรูม", BFont, PdfBrushes.Black, new PointF(200, 0));
                        graphics21.DrawString("วันที่ " + StartDate.ToString("dd/MM/yyyy", new CultureInfo("th-TH")), bFont, PdfBrushes.Black, new PointF(210, 20));
                        graphics21.DrawString("สายชั้น " + s_floor + "/" + j.ToString(), bFont, PdfBrushes.Black, new PointF(210, 40));
                        var Homeroomdata = sqlHomeroom.Where(x => x.s_floor == s_floor && x.room_id == j && x.checkdate1 == StartDate).FirstOrDefault();
                        string text = "";
                        if (Homeroomdata != null)
                        {
                            text = "          " + Homeroomdata.text;
                        }
                        else
                        {
                            text = "ไม่ได้บันทึกข้อมูลโฮมรูม";
                        }
                        //Create a text element with the text and font

                        PdfTextElement textElement = new PdfTextElement(text, tFont);

                        //Draw the text in the first column

                        textElement.Draw(page21, new RectangleF(0, 60, page.GetClientSize().Width, page.GetClientSize().Height));

                        // textElement = new PdfTextElement(text, new PdfStandardFont(PdfFontFamily.TimesRoman, 14));

                        //Draw the text in the second column

                        //  textElement.Draw(page21, new RectangleF(page21.GetClientSize().Width / 2, 0, page21.GetClientSize().Width / 2, page21.GetClientSize().Height));
                    }



                }
                StartDate = StartDate.AddDays(DayInterval);
                dateList.Add(StartDate);
            }




            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปรายงานการมาโรงเรียน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
            // return View();

        }
        [SessionCheck]
        [HttpGet]
        public IActionResult behaviorprint()
        {
            ViewBag.levelData = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "name", "name");
            ViewBag.currentTypelevel = "";
            ViewBag.currentTyperoom = 0;
            ViewBag.status = "0";
            return View();
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> behaviorprint(string level, int room, decimal txttotal)
        {
            ViewBag.levelData = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
            ///ดึงข้อมูล
            var sqldatastu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == level).ToListAsync();
            var sqldatabehavior = await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            //var sqllevel = await _context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")&&x.level_id==level).ToListAsync();
            var sqlroom = await _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.level_id == level).ToListAsync();
            var behavioradds = await _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            if (level == null)
            {
                ViewBag.currentTypelevel = "";
                ViewBag.currentTyperoom = 0;
            }
            else
            {
                ViewBag.currentTypelevel = level;
                ViewBag.currentTyperoom = room;

            }

            if (room == null || room == 0)
            {
                //ViewBag.currentTypelevel = "";
                ViewBag.currentTyperoom = 0;
            }
            else
            {
                // ViewBag.currentTypelevel = level;
                ViewBag.currentTyperoom = room;
                sqldatastu = sqldatastu.Where(x => x.room_id == room).ToList();
                sqldatabehavior = sqldatabehavior.Where(x => x.room_id == room).ToList();
                behavioradds = behavioradds.Where(x => x.room_id == room).ToList();
            }
            decimal total;
            if (txttotal != null)
            {
                try
                {
                    total = Convert.ToDecimal(txttotal);
                    ViewBag.total = total;
                }
                catch
                {
                    Notify("คะแนนไม่ถูกต้องกรุณาตรวจสอบ", "ตรวจสอบ", notificationType: NotificationType.error);
                    // goto exit;
                    ViewBag.total = txttotal;
                    return View();
                }
            }


            if (level == null)
            {
                Notify("กรุณาเลือกสายชั้นที่ต้องการปริ้นก่อน", "ตรวจสอบ", notificationType: NotificationType.error);
                // goto exit;
                return View();
            }
            ViewBag.sum = txttotal;
            ViewBag.behavior = sqldatabehavior;
            ViewBag.behavioradd = behavioradds;
            ViewBag.room = sqlroom;
            ViewBag.status = "";

            return View(sqldatastu);
        }
        [SessionCheck]
        public async Task<IActionResult> behaviorprint_1(string level, int room, decimal txttotal)
        {
            //  Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            ViewBag.levelData = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");

            if (level == null)
            {
                ViewBag.currentTypelevel = "";
                ViewBag.currentTyperoom = 0;
            }
            else
            {
                ViewBag.currentTypelevel = level;
                ViewBag.currentTyperoom = room;

            }
            if (room == null || room == 0)
            {
                //ViewBag.currentTypelevel = "";
                ViewBag.currentTyperoom = 0;
            }
            else
            {
                // ViewBag.currentTypelevel = level;
                ViewBag.currentTyperoom = room;
            }
            decimal total;
            if (txttotal != null)
            {
                try
                {
                    total = Convert.ToDecimal(txttotal);
                    ViewBag.total = total;
                }
                catch
                {
                    Notify("คะแนนไม่ถูกต้องกรุณาตรวจสอบ", "ตรวจสอบ", notificationType: NotificationType.error);
                    // goto exit;
                    ViewBag.total = txttotal;
                    //  return View();
                }
            }


            if (level == null)
            {
                Notify("กรุณาเลือกสายชั้นที่ต้องการปริ้นก่อน", "ตรวจสอบ", notificationType: NotificationType.error);
                // goto exit;
                //  return View();
            }


            ///ดึงข้อมูล
            var sqldatastu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == level).ToListAsync();
            var sqldatabehavior = await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).Include(x => x.Student).Include(x => x.Account).ToListAsync();
            //var sqllevel = await _context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")&&x.level_id==level).ToListAsync();
            var sqlroom = await _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.level_id == level).OrderBy(x => x.id).ToListAsync();
            var sqlbehavioradds = await _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();

            /////สร้าง pdf
            ///
            //sหน้าแรก
            string pathpic1 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);
            var setting = _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).First();

            //Create a new PDF document
            PdfDocument document = new PdfDocument();
            //Set the standard font
            //  PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 20);
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            //Draw the text
            //Add a page to the document
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;

            int w = 35;
            int yy = 0;

            int xx = 10;

            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 200;
            int ww3 = 250;
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            PdfStringFormat format3 = new PdfStringFormat();
            format3.Alignment = PdfTextAlignment.Left;

            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));

            PdfSection section = document.Sections.Add();
            if (room == null || room == 0)
            {

            }
            else
            {
                sqlroom.Where(x => x.name == room.ToString()).ToList();
            }
            ////บันทึกข้อความหน้าแรก
            ///
            graphics.DrawImage(image1, new RectangleF(w, 0, 60, 60));
            //Draw the text
            graphics.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
            graphics.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics.DrawString("วันที่ " + nowdate, tFont, PdfBrushes.Black, new PointF(240, 85));
            int x1 = 105;
            graphics.DrawString("เรื่อง รายงานพฤติกรรมนักเรียนระดับชั้น " + level, bFont, PdfBrushes.Black, new RectangleF(w, x1, ww1, hh1), format3);
            graphics.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, x1 += 10));
            graphics.DrawString("เรียน ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new RectangleF(w, x1 += 20, ww1, hh1), format3);


            string gname = "กลุ่มบริหารงานทั่วไป";
            string jname = "งานกิจการนักเรียน";

            string text = "        เนื่องด้วย " + gname + " " + jname + "   ได้ดำเนินการติดตามพฤติกรรมนักเรียนผ่าน ระบบดูแลช่วยเหลือนักเรียน "
                + HttpContext.Session.GetString("s_name") + " ซึ่งตามแนวการปฏิบัติของนักเรียนที่ถูกตัดคะแนนรวมแล้วถึง " + txttotal + " คะแนน"
                + " ทางโรงเรียนจะดำเนินการแจ้งให้นักเรียนและผู้ปกครองทราบเป็นลายลักษณ์อักษร ซึ่งขณะนี้ระบบดูแลช่วยเหลือนักเรียนได้สรุปรายงานพฤติกรรมนักเรียนที่ถูกตัดคะแนนรวมสำหรับนักเรียน ที่มีคะแนนมากกว่า " + txttotal + " คะแนน เรียบร้อยแล้ว ทาง" + gname + " " + jname + " จึงขอรายงานรายชื่อพร้อมใบเชิญผู้ปกครองตามที่แนบ"

                ;

            //Create a text element with the text and font
            PdfTextElement textElement = new PdfTextElement(text, tFont);

            textElement.Draw(page, new RectangleF(w, x1 += 20, page.GetClientSize().Width - 50, page.GetClientSize().Height));

            graphics.DrawString("จึงเรียนมาเพื่อทราบ", tFont, PdfBrushes.Black, new PointF(w + 60, 280));


            graphics.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new RectangleF(100, 330, ww1, hh1), format1);
            graphics.DrawString("(" + HttpContext.Session.GetString("f_name") + ")", tFont, PdfBrushes.Black, new RectangleF(100, 350, ww1, hh1), format1);
            graphics.DrawString("ผู้รายงาน", tFont, PdfBrushes.Black, new RectangleF(100, 370, ww1, hh1), format1);



            foreach (var i in sqlroom)
            {
                var sqlsumb = sqldatabehavior.Where(x => x.room_id == Convert.ToInt32(i.name)).OrderBy(x => x.s_code).ToList();
                bool st1 = false;

                if (sqlsumb.Count > 0)
                {
                    var sqlbb = sqlsumb.GroupBy(x => x.s_code).Select(x => new { s_code = x.Key, Count = x.Count() > 1 }).ToList();
                    foreach (var y1 in sqlbb)
                    {
                        var sqlb = sqlsumb.Where(x => x.s_code == y1.s_code).FirstOrDefault();
                        var sumb = sqlsumb.Where(x => x.s_code == y1.s_code).Sum(x => x.score);
                        var sumc = sqlbehavioradds.Where(x => x.s_code == y1.s_code).Sum(x => x.score);
                        var sumAll = sumb - sumc;
                        if (sumAll >= Convert.ToDecimal(txttotal))
                        {
                            st1 = true;
                            goto exit1;
                        }
                    }
                exit1:;
                    if (st1 == true)
                    {
                        PdfPage page20 = section.Pages.Add();
                        PdfGraphics graphics20 = page20.Graphics;

                        graphics20.DrawString("สรุปคะแนนพฤติกรรมนักเรียน", BFont, PdfBrushes.Black, new RectangleF(xx, 0, ww1, hh1), format1);
                        graphics20.DrawString("ที่มีคะแนนเกิน " + txttotal + " คะแนน", bFont, PdfBrushes.Black, new RectangleF(xx, 20, ww1, hh1), format1);
                        graphics20.DrawString("สายชั้น " + i.level_id + "/" + i.name.ToString(), bFont, PdfBrushes.Black, new RectangleF(xx, 40, ww1, hh1), format1);
                        //Create a new PDF light table instance.
                        //Create a new PDF light table instance.
                        PdfLightTable table = new PdfLightTable();
                        //Create a DataTable.
                        DataTable dataTable = new DataTable();
                        //Add columns to the DataTable
                        dataTable.Columns.Add("ลำดับ");
                        dataTable.Columns.Add("รหัส");
                        dataTable.Columns.Add("ชื่อ-สกุล");
                        dataTable.Columns.Add("คะแนน");
                        dataTable.Columns.Add("หมายเหตุ");




                        table.DataSource = dataTable;
                        //Create PDF light table build style settings instance.
                        PdfCellStyle headerStyle = new PdfCellStyle(tFont, PdfBrushes.Black, PdfPens.DarkBlue);
                        headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(255, 64, 64));
                        headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
                        PdfStringFormat format2 = new PdfStringFormat();

                        //Set the text Alignment
                        format2.Alignment = PdfTextAlignment.Left;

                        //Set the line Alignment
                        format2.LineAlignment = PdfVerticalAlignment.Middle;
                        int x = 30;
                        //Set right to left is true
                        table.Columns[0].Width = 30;
                        table.Columns[1].Width = 30;
                        table.Columns[2].Width = 120;
                        table.Columns[3].Width = 40;
                        table.Columns[4].Width = 270;
                        /* table.Columns[5].Width = x;
                         table.Columns[6].Width = x;
                         table.Columns[7].Width = x;
                         table.Columns[8].Width = x;
                         table.Columns[9].Width = x;
      */



                        int no = 1;
                        foreach (var y in sqlbb)
                        {
                            var sqlb = sqlsumb.Where(x => x.s_code == y.s_code).FirstOrDefault();
                            var sumb = sqlsumb.Where(x => x.s_code == y.s_code).Sum(x => x.score);
                            var sumc = sqlbehavioradds.Where(x => x.s_code == y.s_code).Sum(x => x.score);
                            var sumAll = sumb - sumc;
                            if (sumAll >= Convert.ToDecimal(txttotal))
                            {

                                string name = sqlb.Student.titleId + "" + sqlb.Student.s_fname + " " + sqlb.Student.s_lname;
                                dataTable.Rows.Add(new object[] { no, y.s_code, name, sumAll });
                                no += 1;
                            }

                        }
                        table.DataSource = dataTable;
                        table.Columns[2].StringFormat = format2;
                        PdfCellStyle defStyle = new PdfCellStyle();
                        defStyle.Font = ttFont;
                        defStyle.BackgroundBrush = PdfBrushes.White;

                        // defStyle.BorderPen = borderPen;
                        defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

                        table.Style.HeaderStyle = headerStyle;
                        //Show the header row
                        table.Style.ShowHeader = true;

                        //Repeate header in all the pages
                        table.Style.RepeatHeader = true;
                        //Set header data from column caption
                        table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                        //Set layout properties
                        PdfLayoutFormat format = new PdfLayoutFormat();
                        format.Layout = PdfLayoutType.Paginate;
                        table.Style.DefaultStyle = defStyle;
                        table.Draw(page20, new PointF(10, 60));


                        /////หน้ารายละเอียดความผิด
                        ///
                        int no1 = 1;
                        foreach (var y in sqlbb)
                        {
                            var sqlb = sqlsumb.Where(x => x.s_code == y.s_code).FirstOrDefault();
                            var sumb = sqlsumb.Where(x => x.s_code == y.s_code).Sum(x => x.score);
                            var sumc = sqlbehavioradds.Where(x => x.s_code == y.s_code).Sum(x => x.score);
                            var sumAll = sumb - sumc;
                            if (sumAll >= Convert.ToDecimal(txttotal))
                            {

                                ////////ใบเชิญผู้ปกครอง
                                ///

                                PdfPage page13 = section.Pages.Add();
                                PdfGraphics graphics13 = page13.Graphics;



                                graphics13.DrawImage(image1, new RectangleF(w, 0, 60, 60));
                                //Draw the text
                                graphics13.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
                                graphics13.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
                                graphics13.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
                                graphics13.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
                                graphics13.DrawString("วันที่ " + nowdate, tFont, PdfBrushes.Black, new PointF(240, 85));

                                graphics13.DrawString("เรื่อง ขอเชิญผู้ปกครอง", bFont, PdfBrushes.Black, new PointF(w, 105));
                                graphics13.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));
                                //graphics1.DrawString(todo.subject1, tFont, PdfBrushes.Black, new PointF(65, 105));
                                graphics13.DrawString("เรียน ผู้ปกครองของ " + sqlb.Student.titleId + "" + sqlb.Student.s_fname + " " + sqlb.Student.s_lname, bFont, PdfBrushes.Black, new PointF(w, 135));
                                graphics13.DrawString("สิ่งที่ส่งมาด้วย", bFont, PdfBrushes.Black, new PointF(w, 155));
                                graphics13.DrawString("1.แบบสรุปรายงานพฤติกรรมนักเรียน  จำนวน 1 ฉบับ ", tFont, PdfBrushes.Black, new PointF(w + 60, 155));
                                graphics13.DrawString("ด้วย กลุ่มกิจการนักเรียน " + HttpContext.Session.GetString("s_name") + " ได้ดูแลและตรวจสอบ การมา/ขาด/ลา/มาสาย/หนี", tFont, PdfBrushes.Black, new PointF(w + 60, 195));
                                graphics13.DrawString("และพฤติกรรมนักเรียน " + "ประจำภาคเรียนที่ " + HttpContext.Session.GetInt32("term") + " ปีการศึกษา " + HttpContext.Session.GetString("year") + " ของนักเรียน " + HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(w, 215));
                                graphics13.DrawString("พบว่า " + sqlb.Student.titleId + "" + sqlb.Student.s_fname + " " + sqlb.Student.s_lname + " นักเรียนในความปกครองของท่าน มีปัญหาด้านพฤติกรรม ซึ่งโดนตัดคะแนนไป", tFont, PdfBrushes.Black, new PointF(w, 235));
                                graphics13.DrawString(sumAll + " คะแนน เกินเกณฑ์ที่โรงเรียนกำหนด กลุ่มกิจการนักเรียน " + HttpContext.Session.GetString("s_name") + " จึงขอเชิญท่าน", tFont, PdfBrushes.Black, new PointF(w, 255));
                                graphics13.DrawString("มาปรึกษาหารือเพื่อดูแลแก้ไขพฤติกรรมของนักเรียน ที่ฝ่ายกิจการนักเรียน " + HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(w, 275));
                                graphics13.DrawString("ในวันที่.........เดือน.............................พ.ศ.256.....เวลา...........", tFont, PdfBrushes.Black, new PointF(w, 295));
                                graphics13.DrawString("จึงขอความร่วมมือให้ผู้ปกครองมาที่กลุ่มกิจการ ฯ ในวันและเวลาดังกล่าว ตามที่โรงเรียนแจ้ง", tFont, PdfBrushes.Black, new PointF(w + 60, 315));
                                graphics13.DrawString("ในหนังสือนี้", tFont, PdfBrushes.Black, new PointF(w, 335));


                                graphics13.DrawString("จึงเรียนมาเพื่อทราบ", tFont, PdfBrushes.Black, new PointF(w + 60, 355));


                                graphics13.DrawString("ลงชื่อ......................................", tFont, PdfBrushes.Black, new RectangleF(100, 400, ww1, hh1), format1);
                                graphics13.DrawString("(" + setting.name2 + ")", tFont, PdfBrushes.Black, new RectangleF(100, 420, ww1, hh1), format1);
                                graphics13.DrawString(setting.titlename2, tFont, PdfBrushes.Black, new RectangleF(100, 440, ww1, hh1), format1);

                                graphics13.DrawString("......................................................................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(0, 455));

                                graphics13.DrawString("ข้าพเจ้า.......................................ผู้ปกครองของ " + sqlb.Student.titleId + "" + sqlb.Student.s_fname + " " + sqlb.Student.s_lname + " นักเรียนชั้น " + sqlb.Student.s_floor + "/" + sqlb.Student.room_id, tFont, PdfBrushes.Black, new PointF(w + 60, 475));
                                graphics13.DrawString("ได้รับหนังสือจากทาง" + HttpContext.Session.GetString("s_name") + " ไว้เรียบร้อยแล้ว ", tFont, PdfBrushes.Black, new PointF(w, 495));
                                //graphics1.DrawString("(.........) ยินดีมาพบ", tFont, PdfBrushes.Black, new PointF(w , 495));
                                // graphics1.DrawString("(.........) ไม่ยินดีมาพบเพราะ.......................................................................................................................................", tFont, PdfBrushes.Black, new PointF(w, 515));
                                graphics13.DrawString("ลงชื่อ......................................ผู้ปกครอง", tFont, PdfBrushes.Black, new PointF(w + 220, 545));
                                graphics13.DrawString("(...............................................)", tFont, PdfBrushes.Black, new PointF(w + 220, 565));



                                graphics13.DrawString("ผู้รับผิดชอบการแจ้ง", bFont, PdfBrushes.Black, new PointF(w, 600));
                                graphics13.DrawString("ลงชื่อ......................................ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w, 620));
                                graphics13.DrawString("(...............................................)", tFont, PdfBrushes.Black, new PointF(w + 20, 640));
                                graphics13.DrawString("ลงชื่อ......................................หัวหน้าระดับ", tFont, PdfBrushes.Black, new PointF(w, 660));
                                graphics13.DrawString("(...............................................)", tFont, PdfBrushes.Black, new PointF(w + 20, 680));




                                ///////จบ

                                PdfPage page14 = section.Pages.Add();
                                PdfGraphics graphics14 = page14.Graphics;
                                graphics14.DrawString("สรุปคะแนนพฤติกรรม", BFont, PdfBrushes.Black, new RectangleF(xx, 0, ww1, hh1), format1);
                                graphics14.DrawString(sqlb.Student.titleId + "" + sqlb.Student.s_fname + " " + sqlb.Student.s_lname, bFont, PdfBrushes.Black, new RectangleF(xx, 20, ww1, hh1), format1);
                                graphics14.DrawString("สายชั้น " + i.level_id + "/" + i.name.ToString(), bFont, PdfBrushes.Black, new RectangleF(xx, 40, ww1, hh1), format1);


                                PdfLightTable table1 = new PdfLightTable();
                                //Create a DataTable.
                                DataTable dataTable1 = new DataTable();
                                //Add columns to the DataTable
                                dataTable1.Columns.Add("ลำดับ");
                                dataTable1.Columns.Add("พฤติกรรม");
                                dataTable1.Columns.Add("วันที่");
                                dataTable1.Columns.Add("คะแนน");
                                dataTable1.Columns.Add("ครูที่ตัดคะแนน");




                                table1.DataSource = dataTable1;


                                table1.Columns[0].Width = 30;
                                table1.Columns[1].Width = 250;
                                table1.Columns[2].Width = 50;
                                table1.Columns[3].Width = 50;
                                table1.Columns[4].Width = 100;




                                //  var sqlbb = sqlsumb.GroupBy(x => x.s_code).Select(x => new { s_code = x.Key, Count = x.Count() > 1 }).ToList();
                                int no11 = 1;
                                var bbsql = sqlsumb.Where(x => x.s_code == y.s_code).ToArray();
                                foreach (var xy in bbsql)
                                {

                                    string name = sqlb.Student.titleId + "" + sqlb.Student.s_fname + " " + sqlb.Student.s_lname;
                                    dataTable1.Rows.Add(new object[] { no11, xy.textbehavior, xy.checkdate, xy.score, xy.Account.Fullname });
                                    no11 += 1;


                                }
                                table1.DataSource = dataTable1;
                                table1.Columns[1].StringFormat = format2;


                                table1.Style.HeaderStyle = headerStyle;
                                //Show the header row
                                table1.Style.ShowHeader = true;

                                //Repeate header in all the pages
                                table1.Style.RepeatHeader = true;
                                //Set header data from column caption
                                table1.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                                //Set layout properties

                                table1.Style.DefaultStyle = defStyle;
                                table1.Draw(page14, new PointF(10, 60));


                            }
                        }
                    }
                }
            }

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปรายงานพฤติกรรม-" + level + ".pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
            // string t = "a";

            // return View();
        }
        [SessionCheck]
        public async Task<IActionResult> behaviorprint_add()
        {
            return View();
        }

        public async Task<IActionResult> getPdfstudet(string s_code)
        {
            //Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Italic);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);

            // PdfPage page1 = document.Pages.Add();
            PdfPage page2 = document.Pages.Add();
            PdfGraphics graphics = page2.Graphics;



            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            int xx = 10;

            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 200;
            int ww3 = 250;
            graphics.DrawString("สรุปรายชื่อนักเรียนที่ไม่สแกนบัตรหรือไม่มาโรงเรียน", BFont, PdfBrushes.Black, new RectangleF(xx, 0, ww1, hh1), format1);





            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("รหัส");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("ชั้น");
            var datastu = await _context.student.Where(x => x.studentcol == s_code && x.s_staus == "1").ToListAsync();
            var data = await _context.checkname.Where(x => x.checkdate == datethai && x.period == "0" && x.c1 == "2" && x.ss_code == s_code).ToListAsync();
            data = data.OrderBy(x => x.s_floor).ToList();
            // data= data.OrderBy(x => x.room_id).ToList();
            if (data != null)
            {
                int a = 1;
                foreach (var i in data)
                {
                    var stu = datastu.Where(x => x.s_code == i.s_code).FirstOrDefault();
                    string name = stu.titleId + "" + stu.s_fname + " " + stu.s_lname;
                    string classroom = i.s_floor + "/" + i.room_id.ToString();
                    dataTable.Rows.Add(new object[] { a, i.s_code, name, classroom });
                    a += 1;
                }
            }



            table.DataSource = dataTable;

            table.Columns[0].Width = 30;
            table.Columns[1].Width = 50;
            table.Columns[2].Width = 300;
            table.Columns[3].Width = 50;

            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = ttFont;
            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.DefaultStyle = defStyle;

            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            PdfStringFormat format2 = new PdfStringFormat();

            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;

            //Set the line Alignment
            format2.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[2].StringFormat = format2;



            table.Draw(page2, new PointF(10, 40));

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปรายชื่อนักเรียนที่ไม่สแกนบัตรหรือไม่มาโรงเรียน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;

            //  return namepdf;
        }
        public async Task<IActionResult> getPrintCard(string s_code)
        {
            // Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";


            var urlname = HttpContext.Session.GetString("s_code") + ".pdf";

            var pathCard = _env.WebRootPath + "/Uploads/card/" + urlname;
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 14, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont1 = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont3 = new PdfTrueTypeFont(fontStream, 10, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont2 = new PdfTrueTypeFont(fontStream, 8, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Italic);
            PdfTrueTypeFont tFont1 = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Regular);
            PdfTrueTypeFont tFont2 = new PdfTrueTypeFont(fontStream, 8, PdfFontStyle.Regular);
            PdfTrueTypeFont tFont3 = new PdfTrueTypeFont(fontStream, 7, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);



            var sql = await _context.student.Where(x => x.s_code == s_code && x.studentcol == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();


            ///รูปนักเรียน
            string pathpic = _env.WebRootPath + "/Uploads/student/" + HttpContext.Session.GetString("s_code") + "/pic/" + s_code + ".jpg";
            FileStream imageStream = new FileStream(pathpic, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream);

            FileStream docStream = new FileStream(pathCard, FileMode.Open, FileAccess.Read);
            PdfLoadedDocument loadedDocument = new PdfLoadedDocument(docStream);
            PdfPageBase page = loadedDocument.Pages[0];
            PdfGraphics graphics = page.Graphics;

            //ลงรูป

            if (image1.Width == image1.Height)
            {
                graphics.DrawImage(image1, new RectangleF(5, 33, 77, 78));
            }
            else
            {
                if (HttpContext.Session.GetString("s_code") == "30022001")
                {
                    graphics.DrawImage(image1, new RectangleF(5, 33, 77, 78));
                }
                else
                {
                    graphics.DrawImage(image1, new RectangleF(18, 49, 66, 82));
                }

            }



            //ชื่อ-สกุล
            // graphics.DrawString(sql.titleId+sql.s_fname+" "+sql.s_lname, bFont, PdfBrushes.DarkSlateBlue, new PointF(87, 63));
            graphics.DrawString(sql.titleId + sql.s_fname + " " + sql.s_lname, bFont, PdfBrushes.MidnightBlue, new PointF(87, 66));

            //รหัสบัตรประชายน
            graphics.DrawString("เลขประจำตัวประชาชน : " + sql.Idcard, bFont3, PdfBrushes.MidnightBlue, new PointF(87, 82));
            //เลขประจำตัวนักเรียน
            graphics.DrawString("รหัสประจำตัวนักเรียน : " + sql.s_code, bFont3, PdfBrushes.MidnightBlue, new PointF(87, 90));


            //เลขประจำตัวนักเรียน
            if (sql.s_floor == "ม.1" || sql.s_floor == "ม.2" || sql.s_floor == "ม.3")
            {
                graphics.DrawString("ระดับชั้น : มัธยมศึกษาตอนต้น", bFont3, PdfBrushes.MidnightBlue, new PointF(87, 99));
            }
            else
            {
                graphics.DrawString("ระดับชั้น : มัธยมศึกษาตอนปลาย", bFont3, PdfBrushes.MidnightBlue, new PointF(87, 99));
            }

            graphics.DrawString("วันที่ออกบัตร : 16 พฤษภาคม 2567", bFont2, PdfBrushes.MidnightBlue, new PointF(87, 116));
            graphics.DrawString("บัตรหมดอายุ : 31 มีนาคม 2570", bFont2, PdfBrushes.MidnightBlue, new PointF(87, 123));

            document.Append(loadedDocument);

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;



            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = s_code + "-บัตรนักเรียน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        [SessionCheck]
        public async Task<IActionResult> frmprintcradAll(string level, int room)
        {
            ViewBag.levelData = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");

            var sqlstudents = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == level).OrderBy(x => x.s_code).ToListAsync();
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

            // Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";

            var urlname = HttpContext.Session.GetString("s_code") + ".pdf";


            var pathCard = _env.WebRootPath + "/Uploads/card/" + urlname;
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 14, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont1 = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont3 = new PdfTrueTypeFont(fontStream, 10, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont2 = new PdfTrueTypeFont(fontStream, 8, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Italic);
            PdfTrueTypeFont tFont1 = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Regular);
            PdfTrueTypeFont tFont2 = new PdfTrueTypeFont(fontStream, 8, PdfFontStyle.Regular);
            PdfTrueTypeFont tFont3 = new PdfTrueTypeFont(fontStream, 7, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);

            foreach (var dr in sqlstudents)
            {
                string pathpic = "";
                FileStream docStream = new FileStream(pathCard, FileMode.Open, FileAccess.Read);
                PdfLoadedDocument loadedDocument = new PdfLoadedDocument(docStream);
                PdfPageBase page = loadedDocument.Pages[0];
                PdfGraphics graphics = page.Graphics;
                ///รูปนักเรียน
                ///
                try
                {
                    pathpic = _env.WebRootPath + "/Uploads/student/" + HttpContext.Session.GetString("s_code") + "/pic/" + dr.s_code + ".jpg";
                    FileStream imageStream = new FileStream(pathpic, FileMode.Open, FileAccess.Read);
                    PdfBitmap image1 = new PdfBitmap(imageStream);
                    if (image1.Width == image1.Height)
                    {
                        graphics.DrawImage(image1, new RectangleF(5, 33, 77, 78));
                    }
                    else
                    {
                        if (HttpContext.Session.GetString("s_code") == "30022001")
                        {
                            graphics.DrawImage(image1, new RectangleF(5, 33, 77, 78));
                        }
                        else
                        {
                            graphics.DrawImage(image1, new RectangleF(18, 49, 66, 82));
                        }
                    }

                }
                catch
                {
                    pathpic = _env.WebRootPath + "/Uploads/card/No_image_available.svg.png";
                    FileStream imageStream = new FileStream(pathpic, FileMode.Open, FileAccess.Read);
                    PdfBitmap image1 = new PdfBitmap(imageStream);
                    graphics.DrawImage(image1, new RectangleF(5, 33, 77, 78));
                }

                //ชื่อ-สกุล
                // graphics.DrawString(sql.titleId+sql.s_fname+" "+sql.s_lname, bFont, PdfBrushes.DarkSlateBlue, new PointF(87, 63));
                graphics.DrawString(dr.titleId + dr.s_fname + " " + dr.s_lname, bFont, PdfBrushes.MidnightBlue, new PointF(87, 66));

                //รหัสบัตรประชายน
                graphics.DrawString("เลขประจำตัวประชาชน : " + dr.Idcard, bFont3, PdfBrushes.MidnightBlue, new PointF(87, 82));
                //เลขประจำตัวนักเรียน
                graphics.DrawString("รหัสประจำตัวนักเรียน : " + dr.s_code, bFont3, PdfBrushes.MidnightBlue, new PointF(87, 90));


                //เลขประจำตัวนักเรียน
                if (dr.s_floor == "ม.1" || dr.s_floor == "ม.2" || dr.s_floor == "ม.3")
                {
                    graphics.DrawString("ระดับชั้น : มัธยมศึกษาตอนต้น", bFont3, PdfBrushes.MidnightBlue, new PointF(87, 99));
                }
                else
                {
                    graphics.DrawString("ระดับชั้น : มัธยมศึกษาตอนปลาย", bFont3, PdfBrushes.MidnightBlue, new PointF(87, 99));
                }

                graphics.DrawString("วันที่ออกบัตร : 16 พฤษภาคม 2567", bFont2, PdfBrushes.MidnightBlue, new PointF(87, 116));
                graphics.DrawString("บัตรหมดอายุ : 31 มีนาคม 2570", bFont2, PdfBrushes.MidnightBlue, new PointF(87, 123));

                document.Append(loadedDocument);
            }




            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = level + "-" + room + "-บัตรนักเรียนทั้งหมด.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        [SessionCheck]
        public async Task<IActionResult> getPrintvisitstatus(string level, int room)
        {
            var sqldata = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.room_id == room).ToListAsync();
            var sqlvisit = await _context.visit.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == level && x.room_id == room).ToListAsync();
            PdfDocument document = new PdfDocument();

            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            var sqlacc = await _context.account.Where(x => x.s_floor == level && x.room_id == room && x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToListAsync();
            //Draw the text
            //Add a page to the document
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 300;
            int ww3 = 250;
            graphics.DrawString("สรุปการเยี่ยมบ้าน สายชั้น " + level + "/" + room, tFont, PdfBrushes.Black, new RectangleF(100, 0, ww2, hh1), format1);
            string nameacc = "";
            int z = 0;
            foreach (var acc in sqlacc)
            {
                if (z > 0)
                {
                    nameacc += " และ ";
                }
                nameacc += acc.Fullname;
                z += 1;
            }
            var coutstu = sqldata.Count();
            var countvisit = sqlvisit.Count();
            var sumvisit = (countvisit * 100) / coutstu;
            graphics.DrawString("ครูที่ปรึกษา " + nameacc, tFont, PdfBrushes.Black, new RectangleF(100, 17, ww2, hh1), format1);
            graphics.DrawString("จำนวนนักเรียนทั้งหมด " + coutstu + " คน กรอกข้อมูลแล้ว " + countvisit + " คน คิดเป็น " + sumvisit + "%", tFont, PdfBrushes.Black, new RectangleF(100, 34, ww2, hh1), format1);
            //   graphics.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(70, 30, ww2, hh1), format1);


            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("รหัส");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("สถานะ");


            if (sqldata != null)
            {
                int a = 1;
                foreach (var i in sqldata)
                {
                    var datavisit = sqlvisit.Count(x => x.s_code == i.s_code);
                    string status = "";
                    if (datavisit > 0)
                    {
                        status = "เยี่ยมแล้ว";
                    }
                    else
                    {
                        status = "ยังไม่ได้เยี่ยม";
                    }
                    string name = i.titleId + "" + i.s_fname + " " + i.s_lname;
                    string classroom = i.s_floor + "/" + i.room_id.ToString();
                    dataTable.Rows.Add(new object[] { a, i.s_code, name, status });
                    a += 1;
                }
            }





            table.DataSource = dataTable;

            table.Columns[0].Width = 30;
            table.Columns[1].Width = 50;
            table.Columns[2].Width = 300;
            table.Columns[3].Width = 50;

            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = ttFont;
            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.DefaultStyle = defStyle;

            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            PdfStringFormat format2 = new PdfStringFormat();

            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;

            //Set the line Alignment
            format2.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[2].StringFormat = format2;



            table.Draw(page, new PointF(10, 51));

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = level + "-" + room + "-สถานะการเยี่ยมบ้าน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        [SessionCheck]
        public async Task<IActionResult> getPrintcountcouse(string level, int room, decimal txttotal)
        {
            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));

            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();
            string pathpic1 = _env.WebRootPath + "/Uploads/logo/" + sqldatasetting.PhotoUrl;
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 300;
            int ww3 = 250;
            graphics.DrawString("สรุปรายชื่อนักเรียนที่มีเวลาเรียนไม่ถึง " + txttotal + "%", tFont, PdfBrushes.Black, new RectangleF(100, 0, ww2, hh1), format1);
            graphics.DrawString("ข้อมูล ณ วันที่  " + nowdate, tFont, PdfBrushes.Black, new RectangleF(100, 15, ww2, hh1), format1);


            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("รหัส");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("ชั้น");
            dataTable.Columns.Add("ห้อง");
            dataTable.Columns.Add("รหัสวิชา");
            dataTable.Columns.Add("ชื่อวิชา");
            dataTable.Columns.Add("ครูผู้สอน");
            dataTable.Columns.Add("จำนวนที่เช็ค");
            dataTable.Columns.Add("เข้าเรียน");
            dataTable.Columns.Add("%");


            var dataroom = await _context.room.Where(x => x.level_id == level && x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
            var dataperiod = await _context.period.Where(x => x.s_floor == level && x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
            var datastudents = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.s_staus == "1").ToListAsync();
            var datacheckaname = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == level && x.period != "0" && x.c1 != "1").ToListAsync();
            if (room != 0)
            {
                dataroom = dataroom.Where(x => x.name == room.ToString()).ToList();
                dataperiod = dataperiod.Where(x => x.room_id == room).ToList();
                datastudents = datastudents.Where(x => x.room_id == room).ToList();
                datacheckaname = datacheckaname.Where(x => x.room_id == room).ToList();
            }

            int i = 1;
            foreach (var dr in dataroom)
            {
                var sqlp = dataperiod.Where(x => x.room_id == Convert.ToInt32(dr.name)).GroupBy(n => new { n.subject_id, n.subject_name, n.teacher_name, n.s_floor, n.room_id }).Select(x => new { subject_id = x.Key.subject_id, subject_name = x.Key.subject_name, teacher_name = x.Key.teacher_name, s_floor = x.Key.s_floor, room_id = x.Key.room_id, Count = x.Count() > 1 }).ToList();
                foreach (var dp in sqlp)
                {
                    var datacheckname = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == level && x.room_id == dp.room_id && x.c_code == dp.subject_id)
                        .GroupBy(s => new { s.s_code })
                        .Select(x => new { s_code = x.Key.s_code, ccount = x.AsQueryable().Count(), c1 = x.AsQueryable().Count(x => x.c1 == "1"), c2 = x.AsQueryable().Count(x => x.c1 == "2" || x.c1 == "3" || x.c1 == "5" || x.c1 == "7") })
                        .ToListAsync();

                    foreach (var dt in datacheckname)
                    {
                        var total = dt.ccount;
                        var c1 = (dt.c1 * 100) / total;
                        var c2 = (dt.c2 * 100) / total;
                        if (c1 < txttotal)
                        {
                            var datastu = datastudents.Where(x => x.s_code == dt.s_code && x.s_staus == "1").FirstOrDefault();
                            var name = datastu.titleId + "" + datastu.s_fname + " " + datastu.s_lname;
                            dataTable.Rows.Add(new object[] { i, datastu.s_code, name, datastu.s_floor, datastu.room_id, dp.subject_id, dp.subject_name, dp.teacher_name, total, dt.c1, c1.ToString() + "%" });
                            PdfPage page2 = document.Pages.Add();
                            PdfGraphics graphics2 = page2.Graphics;
                            graphics2.DrawImage(image1, new RectangleF(0, 0, 40, 50));
                            graphics2.DrawString("แบบแจ้งรายชื่อนักเรียนมีเวลาเรียนไม่ครบ", tFont, PdfBrushes.Black, new RectangleF(100, 0, ww2, hh1), format1);

                            i += 1;
                        }
                    }
                }
            }
            table.DataSource = dataTable;
            table.Columns[0].Width = 20;
            table.Columns[1].Width = 30;
            table.Columns[2].Width = 90;
            table.Columns[3].Width = 20;
            table.Columns[4].Width = 20;
            table.Columns[5].Width = 30;
            table.Columns[6].Width = 100;
            table.Columns[7].Width = 100;
            table.Columns[8].Width = 40;
            table.Columns[9].Width = 30;
            table.Columns[9].Width = 30;
            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = ttFont;
            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.DefaultStyle = defStyle;

            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            PdfStringFormat format2 = new PdfStringFormat();

            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;

            //Set the line Alignment
            format2.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[2].StringFormat = format2;
            table.Columns[6].StringFormat = format2;
            table.Columns[7].StringFormat = format2;
            table.Draw(page, new PointF(10, 51));


            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "รายชื่อนักเรียนที่มีเวลาเรียน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        [SessionCheck]
        public async Task<IActionResult> printstudentsfall(int id)
        {
            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Subdistricts).Include(x => x.Provinces).Include(x => x.Districts).FirstOrDefaultAsync();
            string pathpic1 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            PdfStringFormat format2 = new PdfStringFormat();
            format2.Alignment = PdfTextAlignment.Left;
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 300;
            int ww3 = 250;
            int w = 35;

            var sqldata = await _context.studentsfall.Where(x => x.id == id).Include(x => x.Teacher).Include(x => x.Teacher).Include(x => x.Teacher.title).Include(x => x.Student).FirstOrDefaultAsync();
            int x = 0;
            graphics.DrawImage(image1, new RectangleF(w, 0, 60, 60));
            graphics.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
            graphics.DrawString(HttpContext.Session.GetString("s_name") ?? "", tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics.DrawString("วันที่ " + nowdate, tFont, PdfBrushes.Black, new PointF(240, 85));

            graphics.DrawString("เรื่อง ส่งผลการแกไข้ผลการเรียน " + sqldata?.grade, tFont, PdfBrushes.Black, new PointF(w, 105));
            graphics.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));
            //graphics1.DrawString(todo.subject1, tFont, PdfBrushes.Black, new PointF(65, 105));
            graphics.DrawString("เรียน ผู้อำนวย " + sqldatasetting?.s_name, bFont, PdfBrushes.Black, new PointF(w, 135));
            ////เนื้อเรื่อง
            ///
            int hh = 165;
            string str = "       ด้วยข้าพเจ้า " + sqldata?.Teacher?.title.titleName + "" + sqldata?.Teacher?.fname +
                " " + sqldata?.Teacher?.lname + " ได้รับมอบหมายให้จัดการเรียนการสอนในรายวิชา " + sqldata?.c_name +
                " รหัส " + sqldata?.c_code + " ภาคเรียนที่ " + sqldata?.term + " ปีการศึกษา " + sqldata?.year +
                " ข้าพเจ้าขอแก้ไขผลการเรียนของ " + sqldata?.Student?.titleId + "" + sqldata?.Student?.s_fname + " "
                + sqldata?.Student?.s_lname + " รหัสประจำตัว " + sqldata?.s_code + " ชั้น "
                + sqldata?.s_floor + "/" + sqldata?.room_id + " ได้มาติดต่อขอแก้ไข บัดนี้ ครูผู้สอนได้ดำเนินการแก้ไขผลการเรียนให้นักเรียนเรียบร้อยแล้ว ข้าพเจ้าจึงขอแก้ไขผลการเรียน" +
                "เดิม " + sqldata?.grade + " เป็น " + sqldata?.newgrade + "\r\n"
                + "   จึงเรียนมาเพื่อพิจารณาอนุมัติ";

            graphics.DrawString(str, tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format2);
            //ลงชื่อ
            int hr = 330;
            graphics.DrawString("ลงชื่อ......................................ครูผู้สอน", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            graphics.DrawString("(" + HttpContext.Session.GetString("f_name") + ")", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);

            graphics.DrawString("ลงชื่อ......................................หัวหน้ากลุ่มสาระ", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(..........................................)", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);

            graphics.DrawString("ลงชื่อ......................................เจ้าหน้าที่วัดผล", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(..........................................)", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);


            graphics.DrawString("ลงชื่อ................................", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(" + sqldatasetting?.name3 + ")", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            graphics.DrawString(sqldatasetting?.titlename3, tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);

            string pathpic3 = _env.WebRootPath + "/img/eri.png";
            FileStream imageStream3 = new FileStream(pathpic3, FileMode.Open, FileAccess.Read);
            PdfBitmap image3 = new PdfBitmap(imageStream3);
            graphics.DrawImage(image3, new RectangleF(60, hr += 30, 15, 15));
            graphics.DrawImage(image3, new RectangleF(120, hr, 15, 15));
            graphics.DrawString("อนุมัติ", tFont, PdfBrushes.Black, new PointF(80, hr - 2));
            graphics.DrawString("ไม่อนุมัติ เนื่องจาก..........................................................................................................", tFont, PdfBrushes.Black, new PointF(140, hr - 2));

            graphics.DrawString("ลงชื่อ................................", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(" + sqldatasetting.nameboss + ")", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            graphics.DrawString("ผู้อำนวยการ" + sqldatasetting.s_name, tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);







            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "แบบแจ้งผลการแก้ไขผลการเรียน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }



        ////ปริ้นเอกสารการเช็คชื่อ
        ///
        [SessionCheck]
        public async Task<IActionResult> printcheckname(string c_code)
        {

            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Subdistricts).Include(x => x.Provinces).Include(x => x.Districts).FirstOrDefaultAsync();
            string pathpic1 = _env.WebRootPath + "/img/logo.png";
            string pathp1 = _env.WebRootPath + "/img/p1.png";
            string pathp2 = _env.WebRootPath + "/img/p2.png";
            string pathp3 = _env.WebRootPath + "/img/p3.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);


            FileStream imageStream2 = new FileStream(pathp1, FileMode.Open, FileAccess.Read);
            PdfBitmap imagep1 = new PdfBitmap(imageStream2);
            FileStream imageStream3 = new FileStream(pathp2, FileMode.Open, FileAccess.Read);
            PdfBitmap imagep2 = new PdfBitmap(imageStream3);
            FileStream imageStream4 = new FileStream(pathp3, FileMode.Open, FileAccess.Read);
            PdfBitmap imagep3 = new PdfBitmap(imageStream4);


            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            PdfTrueTypeFont tttFont = new PdfTrueTypeFont(fontStream, 14, PdfFontStyle.Regular);
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            PdfStringFormat format2 = new PdfStringFormat();
            format2.Alignment = PdfTextAlignment.Left;
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 300;
            int ww3 = 250;
            int w = 5;
            int hh = 100;


            ////หน้าแรก
            ///
            int stusum = 40;

            graphics.DrawImage(image1, new RectangleF(w + 220, 0, 57, 80));
            graphics.DrawString("แบบบันทึกผลการเรียนประจำรายวิชา", BFont, PdfBrushes.Black, new PointF(160, 80));
            graphics.DrawString("โรงเรียน", tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format1);
            graphics.DrawString("อำเภอ " + " จังหวัด", tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format1);
            graphics.DrawString("ชั้น " + " ห้อง" + " ภาคเรียน" + " ปีการศึกษา", tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format1);
            graphics.DrawString("รายวิชา" + " รหัสวิชา", tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format1);
            graphics.DrawString("หน่วยกิต" + " เวลา" + " ชั่วโมง/สัปดาห์", tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format1);
            graphics.DrawString("ครูผู้สอน", tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format1);
            graphics.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format1);

            graphics.DrawString("สรุปผลการประเมิน", bFont, PdfBrushes.Black, new PointF(w, hh += 40));


            graphics.DrawImage(imagep1, new RectangleF(w, hh += 20, 476, 97));

            graphics.DrawImage(imagep2, new RectangleF(0, hh += 100, 260, 110));
            graphics.DrawImage(imagep3, new RectangleF(w + 252, hh, 260, 90));


            graphics.DrawString(stusum.ToString(), tFont, PdfBrushes.Black, new PointF(35, hh - 50));
            int x1_1 = 95;
            // int x1_2 = 105;
            int g0, g1, g1_5, g2, g2_5, g3, g3_5, g4, gr = 0;
            g4 = 10;
            g3_5 = 5;
            g3 = 5;
            g2_5 = 5;
            g2 = 5;
            g1_5 = 2;
            g1 = 3;
            g0 = 2;
            gr = 5;

            graphics.DrawString(g4.ToString(), tFont, PdfBrushes.Black, new PointF(x1_1, hh - 50));//4
            graphics.DrawString(((g4 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(x1_1 - 5, hh - 30));
            graphics.DrawString(g3_5.ToString(), tFont, PdfBrushes.Black, new PointF(x1_1 += 25, hh - 50));//3.5
            graphics.DrawString(((g3_5 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(x1_1 - 2, hh - 30));
            graphics.DrawString(g3.ToString(), tFont, PdfBrushes.Black, new PointF(x1_1 += 35, hh - 50));//3
            graphics.DrawString(((g3 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(x1_1 - 10, hh - 30));
            graphics.DrawString(g2_5.ToString(), tFont, PdfBrushes.Black, new PointF(x1_1 += 25, hh - 50));//2.5
            graphics.DrawString(((g2_5 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(x1_1 - 4, hh - 30));
            graphics.DrawString(g2.ToString(), tFont, PdfBrushes.Black, new PointF(x1_1 += 30, hh - 50));//2
            graphics.DrawString(((g2 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(x1_1 - 4, hh - 30));
            graphics.DrawString(g1_5.ToString(), tFont, PdfBrushes.Black, new PointF(x1_1 += 25, hh - 50));//1.5
            graphics.DrawString(((g1_5 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(x1_1, hh - 30));
            graphics.DrawString(g1.ToString(), tFont, PdfBrushes.Black, new PointF(x1_1 += 30, hh - 50));//1
            graphics.DrawString(((g1 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(x1_1 - 2, hh - 30));
            graphics.DrawString(g0.ToString(), tFont, PdfBrushes.Black, new PointF(x1_1 += 30, hh - 50));//0
            graphics.DrawString(((g0 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(x1_1 - 4, hh - 30));
            graphics.DrawString(gr.ToString(), tFont, PdfBrushes.Black, new PointF(x1_1 += 25, hh - 50));//ร
            graphics.DrawString(((gr * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(x1_1 - 8, hh - 30));
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1 += 28, hh - 50));//มส
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1, hh - 30));//มส
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1 += 28, hh - 50));//มก
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1, hh - 30));//มก
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1 += 28, hh - 50));//ผ
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1, hh - 30));//ผ
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1 += 28, hh - 50));//มผ
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1, hh - 30));//มผ
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1 += 28, hh - 50));//อื่นๆ
            graphics.DrawString("-", tFont, PdfBrushes.Black, new PointF(x1_1, hh - 30));//อื่นๆ


            ////
            ///

            //อ่านเขียนวิเคราะห์
            int ak1, ak2, ak3, ak0;
            ak1 = 20;
            ak2 = 10;
            ak3 = 10;
            ak0 = 0;
            graphics.DrawString(stusum.ToString(), tFont, PdfBrushes.Black, new PointF(25, hh + 65));
            graphics.DrawString(ak3.ToString(), tFont, PdfBrushes.Black, new PointF(75, hh + 65));
            graphics.DrawString(((ak3 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(70, hh + 87));
            graphics.DrawString(ak2.ToString(), tFont, PdfBrushes.Black, new PointF(135, hh + 65));
            graphics.DrawString(((ak2 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(130, hh + 87));
            graphics.DrawString(ak1.ToString(), tFont, PdfBrushes.Black, new PointF(175, hh + 65));
            graphics.DrawString(((ak1 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(170, hh + 87));
            graphics.DrawString(ak0.ToString(), tFont, PdfBrushes.Black, new PointF(225, hh + 65));
            graphics.DrawString(((ak0 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(220, hh + 87));

            ////คุณลักษณ์อันพึงประสงค์
            ///
            int knl0, knl1, knl2, knl3;
            knl3 = 15;
            knl2 = 10;
            knl1 = 15;
            knl0 = 0;
            graphics.DrawString(stusum.ToString(), tFont, PdfBrushes.Black, new PointF(280, hh + 45));
            graphics.DrawString(knl3.ToString(), tFont, PdfBrushes.Black, new PointF(335, hh + 45));
            graphics.DrawString(((knl3 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(330, hh + 67));
            graphics.DrawString(knl2.ToString(), tFont, PdfBrushes.Black, new PointF(390, hh + 45));
            graphics.DrawString(((knl2 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(385, hh + 67));
            graphics.DrawString(knl1.ToString(), tFont, PdfBrushes.Black, new PointF(430, hh + 45));
            graphics.DrawString(((knl1 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(425, hh + 67));
            graphics.DrawString(knl0.ToString(), tFont, PdfBrushes.Black, new PointF(480, hh + 45));
            graphics.DrawString(((knl0 * 100) / stusum).ToString("0.00"), tttFont, PdfBrushes.Black, new PointF(475, hh + 67));

            graphics.DrawString("การอนุมัติผลการเรียน", bFont, PdfBrushes.Black, new PointF(w, hh + 110));


            int hr = 520;

            graphics.DrawString("ลงชื่อ................................ครูผู้สอน", tFont, PdfBrushes.Black, new RectangleF(5, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(" + HttpContext.Session.GetString("Fullname") + ")", tFont, PdfBrushes.Black, new RectangleF(5, hr += 20, ww1, hh1), format1);


            graphics.DrawString("ลงชื่อ................................", tFont, PdfBrushes.Black, new RectangleF(5, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(......................................................)", tFont, PdfBrushes.Black, new RectangleF(5, hr += 20, ww1, hh1), format1);
            graphics.DrawString("หัวหน้ากลุ่มสาระ................................................................", tFont, PdfBrushes.Black, new RectangleF(5, hr += 20, ww1, hh1), format1);

            graphics.DrawString("ลงชื่อ................................หัวหน้างานวัดผลประเมินผล", tFont, PdfBrushes.Black, new RectangleF(5, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(......................................................)", tFont, PdfBrushes.Black, new RectangleF(5, hr += 20, ww1, hh1), format1);

            graphics.DrawString("เรียนเสนอเพื่อพิจารณาอนุมัติ", bFont, PdfBrushes.Black, new PointF(w, hr += 20));
            graphics.DrawString("ลงชื่อ................................", tFont, PdfBrushes.Black, new RectangleF(5, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(" + sqldatasetting?.nameboss + ")", tFont, PdfBrushes.Black, new RectangleF(5, hr += 20, ww1, hh1), format1);
            graphics.DrawString("ผู้อำนวยการ" + sqldatasetting.s_name, tFont, PdfBrushes.Black, new RectangleF(5, hr += 20, ww1, hh1), format1);
            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปการเช็คชื่อ.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        [SessionCheck]
        public async Task<IActionResult> printdownloadbehavior(string s_code)
        {

            var datal = await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == s_code && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            var datab = await _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == s_code && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            var dataacc = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code != 5).ToListAsync();
            var datastu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == s_code).FirstOrDefaultAsync();
            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Subdistricts).Include(x => x.Provinces).Include(x => x.Districts).FirstOrDefaultAsync();
            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            string pathpic1 = "";
            try
            {
                pathpic1 = _env.WebRootPath + "/Uploads/student/" + HttpContext.Session.GetString("s_code") + "/pic/" + datastu.PhotoUrl;
            }
            catch
            {
                pathpic1 = _env.WebRootPath + "/Uploads/studentpic/no-image-icon-4.png";
            }
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            PdfTrueTypeFont tttFont = new PdfTrueTypeFont(fontStream, 14, PdfFontStyle.Regular);
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            PdfStringFormat format2 = new PdfStringFormat();
            format2.Alignment = PdfTextAlignment.Left;
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 300;
            int ww3 = 250;
            int w = 5;
            int hh = 0;

            string name = "รหัส " + datastu?.s_code + " ชื่อ " + datastu?.titleId + "" + datastu?.s_fname + " " + datastu?.s_lname + " สายชั้น " + datastu?.s_floor + " ห้อง " + datastu?.room_id;
            var sum = datal.Sum(x => x.score) - datab.Sum(x => x.score);
            graphics.DrawImage(image1, new RectangleF(0, 0, 80, 80));
            graphics.DrawString("แบบสรุปคะแนนพฤติกรรม", BFont, PdfBrushes.Black, new PointF(180, 0));
            graphics.DrawString(name, tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format1);
            graphics.DrawString(sqldatasetting?.s_name, tFont, PdfBrushes.Black, new RectangleF(w, hh += 15, ww2 + 200, hh1), format1);
            graphics.DrawString("คะแนนที่ถูกหัก " + datal.Sum(x => x.score) + " คะแนน", tFont, PdfBrushes.Black, new RectangleF(w, hh += 15, ww2 + 200, hh1), format1);
            graphics.DrawString("คะแนนที่บวก " + datab.Sum(x => x.score) + " คะแนน", tFont, PdfBrushes.Black, new RectangleF(w, hh += 15, ww2 + 200, hh1), format1);
            graphics.DrawString("คะแนนรวม -" + sum + " คะแนน", tFont, PdfBrushes.Black, new RectangleF(w, hh += 15, ww2 + 200, hh1), format1);
            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("วันที่");
            dataTable.Columns.Add("คาบ");
            dataTable.Columns.Add("รายละเอียด");
            dataTable.Columns.Add("คะแนนที่หัก");
            dataTable.Columns.Add("ผู้ที่หัก");
            int i = 1;
            foreach (var b in datal)
            {
                string accname = "ไม่พบข้อมูล";
                try
                {
                    var acc = dataacc.Where(x => x.id == b.u_id).FirstOrDefault();

                    if (acc != null)
                    {
                        accname = acc.Fullname;
                    }
                }
                catch
                {
                    accname = "ไม่พบข้อมูล";
                }


                dataTable.Rows.Add(new object[] { i, b.checkdate, b.period, b.textbehavior, b.score, accname });
                i += 1;
            }
            table.DataSource = dataTable;
            table.Columns[0].Width = 20;
            table.Columns[1].Width = 50;
            table.Columns[2].Width = 20;
            table.Columns[3].Width = 270;
            table.Columns[4].Width = 50;
            table.Columns[5].Width = 90;

            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = ttFont;
            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.DefaultStyle = defStyle;

            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;


            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;

            //Set the line Alignment
            format2.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[3].StringFormat = format2;
            table.Columns[5].StringFormat = format2;


            table.Draw(page, new PointF(10, hh + 40));


            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปคะแนนพฤติกรรม" + datastu.titleId + "" + datastu.s_fname + " " + datastu.s_lname + ".pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        [SessionCheck]
        public async Task<IActionResult> printExample(string subject_id, string t_code)
        {
            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Subdistricts).Include(x => x.Provinces).Include(x => x.Districts).FirstOrDefaultAsync();
            string pathpic1 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            PdfStringFormat format2 = new PdfStringFormat();
            format2.Alignment = PdfTextAlignment.Left;
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 300;
            int ww3 = 250;
            int w = 35;

            var sqldata = await _context.period.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.subject_id == subject_id && x.teacher_code == t_code).ToListAsync();
            var sqlacc = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.idref == t_code).FirstOrDefaultAsync();
            // int x = 0;
            graphics.DrawImage(image1, new RectangleF(w, 0, 60, 60));
            graphics.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
            graphics.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics.DrawString("วันที่ " + nowdate, tFont, PdfBrushes.Black, new PointF(240, 85));

            graphics.DrawString("เรื่อง รายงานพฤติกรรมการขาดเรียนของนักเรียน ", tFont, PdfBrushes.Black, new PointF(w, 105));
            graphics.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));
            //graphics1.DrawString(todo.subject1, tFont, PdfBrushes.Black, new PointF(65, 105));
            graphics.DrawString("เรียน ผู้อำนวย " + sqldatasetting.s_name, bFont, PdfBrushes.Black, new PointF(w, 135));
            ////เนื้อเรื่อง
            ///
            int hh = 155;
            string str = "       ด้วยข้าพเจ้า " + sqlacc.Fullname + " ได้รับมอบหมายให้จัดการเรียนการสอนในรายวิชา " + sqldata[0].subject_name +
                " รหัส " + sqldata[0].subject_id + " ภาคเรียนที่ " + sqldata[0].term + " ปีการศึกษา " + sqldata[0].year +
                " ซึ่งมีนักเรียนขาดเรียนติดต่อกันหลายคาบอาจส่งผลให้นักเรียนมีปัญหาเวลาเรียนไม่ครบ 80% และหมดสิทธิ์สอบ\r\nปลายภาค " +
                " เพื่อเป็นการป้องกันการเกิดปัญหาดังกล่าว ข้าพเจ้าจึงขอรายงานพฤติกรรมการขาดเรียนของนักเรียน\r\nเพื่อหาแนวทางแก้ไข " +
                " ตามเอกสารที่แนบ"
                + "   \r\n      จึงเรียนมาเพื่อโปรดทราบและพิจารณาดำเนินการต่อ";

            graphics.DrawString(str, tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, page.GetClientSize().Width - 10, page.GetClientSize().Height), format2);
            //ลงชื่อ
            int hr = 330;
            graphics.DrawString("ลงชื่อ......................................ครูผู้สอน", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            graphics.DrawString("(" + HttpContext.Session.GetString("f_name") + ")", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);

            graphics.DrawString("ลงชื่อ......................................หัวหน้ากลุ่มสาระ", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(..........................................)", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);

            graphics.DrawString("ลงชื่อ......................................เจ้าหน้าที่วัดผล", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(..........................................)", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);


            graphics.DrawString("ลงชื่อ................................", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(" + sqldatasetting.name3 + ")", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            graphics.DrawString(sqldatasetting.titlename3, tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);

            string pathpic3 = _env.WebRootPath + "/img/eri.png";
            FileStream imageStream3 = new FileStream(pathpic3, FileMode.Open, FileAccess.Read);
            PdfBitmap image3 = new PdfBitmap(imageStream3);
            graphics.DrawImage(image3, new RectangleF(60, hr += 30, 15, 15));
            graphics.DrawImage(image3, new RectangleF(120, hr, 15, 15));
            graphics.DrawString("อนุมัติ", tFont, PdfBrushes.Black, new PointF(80, hr - 2));
            graphics.DrawString("ไม่อนุมัติ เนื่องจาก..........................................................................................................", tFont, PdfBrushes.Black, new PointF(140, hr - 2));

            graphics.DrawString("ลงชื่อ................................", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(" + sqldatasetting.nameboss + ")", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            graphics.DrawString("ผู้อำนวยการ" + sqldatasetting.s_name, tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);



            ////หน้าสอง
            ///
            PdfPage page1 = document.Pages.Add();
            PdfGraphics graphics1 = page1.Graphics;



            graphics1.DrawString("สรุปรายชื่อนักเรียนที่มีเวลาเรียนไม่ถึง 80% ", tFont, PdfBrushes.Black, new RectangleF(100, 0, ww2, hh1), format1);
            graphics1.DrawString("รหัสวิชา " + sqldata[0].subject_id + " ชื่อวิชา " + sqldata[0].subject_name + " ชื่อผู้สอน " + sqlacc.Fullname, tFont, PdfBrushes.Black, new RectangleF(100, 15, ww2, hh1), format1);

            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("รหัส");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("ชั้น");
            dataTable.Columns.Add("เวลาเรียนจริง");
            dataTable.Columns.Add("ขาด");
            dataTable.Columns.Add("คิดเป็น%");
            dataTable.Columns.Add("หมายเหตุ");

            int a = 1;

            var sqlP = sqldata.GroupBy(x => new { x.subject_id, x.s_floor, x.room_id })
                .Select(x => new { subject_id = x.Key.subject_id, s_floor = x.Key.s_floor, room_id = x.Key.room_id, ccount = x.AsQueryable().Count() > 1 });

            foreach (var dr in sqlP)
            {
                //var dataC = sqldata.Where(x => x.subject_id == dr.subject_id).FirstOrDefault();
                var sqlcheck = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == dr.s_floor && x.room_id == dr.room_id && x.c_code == dr.subject_id && x.u_code == sqlacc.id.ToString()).ToListAsync();
                var sqlstu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == dr.s_floor && x.room_id == dr.room_id).ToListAsync();

                foreach (var ds in sqlstu)
                {
                    if (ds.s_staus == "1")
                    {
                        var sumtotal = sqlcheck.Count(x => x.s_code == ds.s_code);
                        var sumk = sqlcheck.Count(x => x.s_code == ds.s_code && x.c1 == "2");//ขาด
                        var sumn = sqlcheck.Count(x => x.s_code == ds.s_code && x.c1 == "5");//หนี
                        var sumkn = sumk + sumn;
                        var total = ((sumtotal - sumkn) * 100) / sumtotal;
                        if (total < 80)
                        {
                            dataTable.Rows.Add(new object[] { a, ds.s_code, ds.titleId + "" + ds.s_fname + " " + ds.s_lname, ds.s_floor + "/" + ds.room_id, sumtotal, (sumk + sumn), total, "" });
                            a += 1;
                        }
                    }
                }
            }



            table.DataSource = dataTable;
            table.Columns[0].Width = 20;
            table.Columns[1].Width = 40;
            table.Columns[2].Width = 160;
            table.Columns[3].Width = 30;
            table.Columns[4].Width = 50;
            table.Columns[5].Width = 30;
            table.Columns[6].Width = 50;
            table.Columns[7].Width = 70;

            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = ttFont;
            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.DefaultStyle = defStyle;

            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            PdfStringFormat format22 = new PdfStringFormat();

            //Set the text Alignment
            format22.Alignment = PdfTextAlignment.Left;

            //Set the line Alignment
            format22.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[2].StringFormat = format22;
            // table.Columns[6].StringFormat = format22;

            table.Draw(page1, new PointF(10, 51));



            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "แบบแจ้งรายงานพฤติกรรมการขาดเรียนของนักเรียน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        [SessionCheck]
        public async Task<IActionResult> printsummarize(string subject_id, string subject_name, string s_floor, int room_id, int t_code)
        {
            PdfDocument document = new PdfDocument();
            document.PageSettings.Size = PdfPageSize.A4;
            // document.DefaultPageSettings.Landscape = true;
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Subdistricts).Include(x => x.Provinces).Include(x => x.Districts).FirstOrDefaultAsync();
            string pathpic1 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 6, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont4 = new PdfTrueTypeFont(fontStream, 4, PdfFontStyle.Regular);

            PdfTrueTypeFont ttFont12 = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont20 = new PdfTrueTypeFont(fontStream, 10, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont40 = new PdfTrueTypeFont(fontStream, 8, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont60 = new PdfTrueTypeFont(fontStream, 6, PdfFontStyle.Regular);

            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            PdfStringFormat format2 = new PdfStringFormat();
            format2.Alignment = PdfTextAlignment.Left;
            PdfPage page = document.Pages.Add();
            page.Section.PageSettings.Orientation = PdfPageOrientation.Landscape;


            PdfGraphics graphics = page.Graphics;
            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 700;
            int ww3 = 250;
            int w = 35;


            var sqldata = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == s_floor && x.room_id == room_id && x.u_code == t_code.ToString() && x.c_code == subject_id).OrderBy(x => x.checkdate1).ToListAsync();
            var datasql = sqldata.GroupBy(n => new { n.checkdate, n.period }).Select(x => new { checkdate = x.Key.checkdate, period = x.Key.period, Count = x.Count() > 1 }).ToList();
            var sqlacc = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.id == t_code).FirstOrDefaultAsync();
            var query = _context.student
    .Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1");

            if (s_floor == "กิจกรรม")
            {
                // Use an inline query to filter in the database
                query = query.Where(x => _context.studentgroup.Any(g => g.StudentID == x.s_code && g.GroupID == room_id));
            }
            else
            {
                query = query.Where(x => x.s_floor == s_floor && x.room_id == room_id);
            }

            // Execute the query and get the final list only once
            var sqlstudents = await query.ToListAsync();

            var sqlcouse = await _context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.c_code == subject_id).FirstOrDefaultAsync();
            if (sqlcouse == null)
            {
                sqlcouse = new Models.course();
                sqlcouse.credit = 0.5m;
            }
            int totalcouse = (int)(sqlcouse.credit * 40);
            int x = 0;


            graphics.DrawString("สรุปการเช็คเวลาเรียน", tFont, PdfBrushes.Black, new RectangleF(0, 0, page.Size.Width, hh1), format1);
            graphics.DrawString("รหัสวิชา " + subject_id + " ชื่อวิชา " + subject_name + "ชั้น " + s_floor + "/" + room_id + " ชื่อผู้สอน " + sqlacc.Fullname, tFont, PdfBrushes.Black, new RectangleF(0, 15, page.Size.Width, hh1), format1);


            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("รหัส");
            dataTable.Columns.Add("ชื่อ-สกุล");
            // dataTable.Columns.Add("ชั้น");
            // ตั้งค่า PdfLightTable
            table.Style.CellPadding = 0.1f;
            table.Style.BorderPen = new PdfPen(PdfBrushes.Black, 0.1f); // ความหนา 2 หน่วย
            table.Style.ShowHeader = true;
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;


            foreach (var item in datasql)
            {
                if (item.checkdate != null)
                {
                    string verticalText = $"{item.checkdate} ({item.period})";
                    dataTable.Columns.Add(verticalText);
                }
            }
            dataTable.Columns.Add("เวลาจริง");
            dataTable.Columns.Add("เวลาเรียน");
            dataTable.Columns.Add("%");
            /*for (int i = 1; i <= 60; i++)
            {
                dataTable.Columns.Add(i.ToString());
            }*/


            int a = 1;

            foreach (var dr in sqlstudents)
            {

                var name = $"{dr.titleId}{dr.s_fname} {dr.s_lname}";
                var classroom = $"{dr.s_floor}/{dr.room_id}";

                dataTable.Rows.Add(new object[] {
                    a,
                    dr.s_code,
                    name

                });

                int ckeckincouse = 0;
                var row = dataTable.Rows.Cast<DataRow>().FirstOrDefault(r => r["รหัส"].ToString() == dr.s_code);
                //var rowtotal = dataTable.Rows.Cast<DataRow>().FirstOrDefault(r => r["เวลาจริง"].ToString() == "เวลาจริง");
                row["เวลาจริง"] = totalcouse;
                if (row != null)
                {
                    foreach (var item in datasql)
                    {
                        if (item.checkdate != null)
                        {
                            string verticalText = $"{item.checkdate} ({item.period})";

                            // ตรวจสอบว่าคอลัมน์มีอยู่ใน DataTable
                            if (dataTable.Columns.Contains(verticalText))
                            {
                                // ค้นหาข้อมูลการมาโรงเรียนของนักเรียนคนปัจจุบัน
                                var checknames = sqldata.FirstOrDefault(x => x.s_code == dr.s_code && x.checkdate == item.checkdate);

                                if (checknames != null)
                                {
                                    // กำหนดค่าตามสถานะ
                                    switch (checknames.c1)
                                    {
                                        case "1":
                                            row[verticalText] = "ม"; // มา
                                            ckeckincouse += 1;
                                            break;
                                        case "2":
                                            row[verticalText] = "ข"; // ขาด
                                            break;
                                        case "3":
                                            row[verticalText] = "ล"; // ลา
                                                                     // ckeckincouse += 1;
                                            break;
                                        case "4":
                                            row[verticalText] = "ส"; // สาย
                                            ckeckincouse += 1;
                                            break;
                                        case "5":
                                            row[verticalText] = "น"; // หนีเรียน
                                            break;
                                        case "6":
                                            row[verticalText] = "ก"; // กิจกรรม
                                            ckeckincouse += 1;
                                            break;
                                        case "7":
                                            row[verticalText] = "ป"; // ไปแข่งขัน
                                            break;
                                        case "8":
                                            row[verticalText] = "ย"; // ยกเว้น
                                            ckeckincouse += 1;
                                            break;
                                        case "9":
                                            row[verticalText] = "ส"; // สอบ
                                            ckeckincouse += 1;
                                            break;
                                        default:
                                            row[verticalText] = "-"; // ไม่ทราบสถานะ
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
                row["เวลาเรียน"] = ckeckincouse;

                ///
                decimal pz = 0;
                if (totalcouse != 0)
                {
                    pz = (ckeckincouse * 100m) / totalcouse;
                }
                row["%"] = pz;
                a += 1;
            }



            table.DataSource = dataTable;


            // Iterate through the columns and apply vertical text rotation


            table.Columns[0].Width = 20;
            table.Columns[1].Width = 25;
            table.Columns[2].Width = 120;
            //table.Columns[3].Width = 25;


            PdfCellStyle defStyle = new PdfCellStyle();
            /*   if (totalcouse < 21)
               {
                   defStyle.Font = ttFont20;
               }else if (totalcouse < 41)
               {
                   defStyle.Font = ttFont40;
               }
               else if (totalcouse < 81)
               {
                   defStyle.Font = ttFont60;
               }*/
            if (totalcouse < 80)
            {
                defStyle.Font = ttFont12;
            }
            else
            {
                defStyle.Font = ttFont40;
            }


            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.DefaultStyle = defStyle;

            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            PdfStringFormat format22 = new PdfStringFormat();

            //Set the text Alignment
            format22.Alignment = PdfTextAlignment.Left;


            //Set the line Alignment
            format22.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[2].StringFormat = format22;

            //table.Columns["%"].StringFormat = format22;
            // table.Columns[6].StringFormat = format22;


            PdfStringFormat formath1 = new PdfStringFormat();

            //  table.Draw(page, new PointF(0, 51));
            PdfLightTableLayoutResult result = table.Draw(page, new PointF(0, 51));

            // ตรวจสอบว่าตารางไปต่อที่หน้าใหม่หรือไม่
            PdfPage lastPage = result.Page; // ✅ หน้าใหม่ที่ตารางไปจบ
            PdfGraphics graphics1_1 = lastPage.Graphics; // ✅ ใช้ Graphics ของหน้านี้

            // คำนวณตำแหน่งถัดไป (เพิ่มระยะห่าง 20px)
            float nextTextY = result.Bounds.Bottom + 20;

            // เพิ่มข้อความหลังตารางที่หน้าใหม่ (ถ้ามี)
            graphics1_1.DrawString($"ลงชื่อ................................ครูผู้สอน", tFont, PdfBrushes.Black, new PointF(0, nextTextY));
            graphics1_1.DrawString($"ลงชื่อ................................หัวหน้ากลุ่มสาระ", tFont, PdfBrushes.Black, new PointF(lastPage.Size.Width / 2, nextTextY));
            graphics1_1.DrawString($"   ({sqlacc.Fullname})", tFont, PdfBrushes.Black, new PointF(0, nextTextY + 15));
            graphics1_1.DrawString($"   (                                 )", tFont, PdfBrushes.Black, new PointF(lastPage.Size.Width / 2, nextTextY + 15));



            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปการเช็คชื่อรายวิชา" + subject_name + ".pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        public async Task<IActionResult> printsummarizeAll(string subject_id, string subject_name, string s_floor, int room_id, int t_code)
        {
            PdfDocument document = new PdfDocument();
            document.PageSettings.Size = PdfPageSize.A4;
            // document.DefaultPageSettings.Landscape = true;
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Subdistricts).Include(x => x.Provinces).Include(x => x.Districts).FirstOrDefaultAsync();
            string pathpic1 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 6, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont4 = new PdfTrueTypeFont(fontStream, 4, PdfFontStyle.Regular);

            PdfTrueTypeFont ttFont12 = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont20 = new PdfTrueTypeFont(fontStream, 10, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont40 = new PdfTrueTypeFont(fontStream, 8, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont60 = new PdfTrueTypeFont(fontStream, 6, PdfFontStyle.Regular);

            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            PdfStringFormat format2 = new PdfStringFormat();
            format2.Alignment = PdfTextAlignment.Left;
            PdfPage page = document.Pages.Add();
            // page.Section.PageSettings.Orientation = PdfPageOrientation.Landscape;


            PdfGraphics graphics = page.Graphics;
            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 700;
            int ww3 = 250;
            int w = 35;


            /////หน้าแรกบันทึกข้อความ
            ///
            var sqlaccAll = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.id == t_code).FirstOrDefaultAsync();

            graphics.DrawImage(image1, new RectangleF(w, 0, 60, 60));
            graphics.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
            graphics.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics.DrawString("วันที่ " + nowdate, tFont, PdfBrushes.Black, new PointF(240, 85));

            graphics.DrawString($"เรื่อง ส่งเอกสารการเช็คชื่อรายวิชา {subject_name}", tFont, PdfBrushes.Black, new PointF(w, 105));
            graphics.DrawString("________________________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));
            //graphics1.DrawString(todo.subject1, tFont, PdfBrushes.Black, new PointF(65, 105));
            graphics.DrawString("เรียน ผู้อำนวย " + sqldatasetting.s_name, bFont, PdfBrushes.Black, new PointF(w, 135));
            ////เนื้อเรื่อง
            ///
            int hh = 155;
            int x = 0;
            var sqlperiod = await _context.period.Where(x => x.subject_id == subject_id && x.teacher_code == sqlaccAll.idref && x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).OrderBy(x => x.room_id).ToListAsync();
            // กรองข้อมูลให้เหลือค่าเฉพาะของ s_floor และ room_id ที่ไม่ซ้ำกัน
            var distinctRooms = sqlperiod
                .Select(x => new { x.s_floor, x.room_id })  // เลือกเฉพาะ s_floor และ room_id
                .Distinct()  // กรองค่าที่ซ้ำออก
                .OrderBy(x => x.room_id)  // เรียงลำดับห้อง
                .ToList();
            // สร้างรายการห้องเรียนเป็น List เพื่อใช้ใน Where
            var roomList = distinctRooms.Select(dr => new { dr.s_floor, dr.room_id }).ToList();
            // ดึงข้อมูลนักเรียน โดยใช้ AsEnumerable() เพื่อประมวลผล roomList ฝั่ง C#
            var sqlstudentsAll = _context.student
                .Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1")
                .AsEnumerable() // ✅ ทำให้ EF Core ดึงข้อมูลมาก่อน แล้วใช้ LINQ ฝั่ง C#
                .Where(x => roomList.Any(r => x.s_floor == r.s_floor && x.room_id == r.room_id))
                .ToList();

            // นับจำนวนนักเรียนที่มี status = 1 และอยู่ในห้องเรียนที่ตรงกัน
            // ดึงข้อมูลจำนวนนักเรียนที่มี status = 1 ในห้องที่ระบุ
            int studentCount = await _context.student
                .Where(s => s.s_staus == "1"
                    && s.studentcol == HttpContext.Session.GetString("s_code"))
                .ToListAsync() // ✅ ดึงข้อมูลนักเรียนมาก่อน
                .ContinueWith(t => t.Result.Count(s => roomList.Any(r => s.s_floor == r.s_floor && s.room_id == r.room_id)));
            // สร้างตัวแปรเก็บชื่อห้องเรียน
            string classroom = string.Join(", ", distinctRooms.Select(dr => $"{dr.s_floor}/{dr.room_id}"));

            // ข้อความที่ต้องการแสดง
            string str = $"     ด้วยข้าพเจ้า {sqlaccAll.Fullname} ได้รับมอบหมายให้ทำการจัดการเรียนการสอนในรายวิชา " +
                         $"{subject_name} {subject_id} ปีการศึกษา {HttpContext.Session.GetString("year")} ภาคเรียนที่ {HttpContext.Session.GetInt32("term")} ประกอบด้วย {classroom} มีนักเรียนทั้งหมด {studentCount} คน\n"
                         + $"    บัดนี้ข้าพเจ้่าได้ดำเนินการเรียบร้อยแล้ว จึงขอรายงานการเช็คเวลาเรียนของนักเรียนในรายวิชา {subject_name} ดังรายละเอียดเอกสารที่แนบ\r\n\n"
                         + $"                จึงเรียนมาเพื่อโปรดทราบและพิจจารณาดำเนินการต่อ"
                         ;

            // สร้าง PdfTextElement
            PdfTextElement textElement = new PdfTextElement(str, tFont, PdfBrushes.Black);

            // ตั้งค่าให้ข้อความขึ้นบรรทัดใหม่เมื่อเกินขอบ
            textElement.StringFormat = new PdfStringFormat
            {
                LineAlignment = PdfVerticalAlignment.Top,
                Alignment = PdfTextAlignment.Justify, // ✅ จัดข้อความให้เต็มบรรทัดก่อนขึ้นบรรทัดใหม่
                WordWrap = PdfWordWrapType.Word
            };

            // ตั้งค่าการแสดงผล ให้สามารถขึ้นหน้าใหม่ได้
            PdfLayoutFormat layoutFormat = new PdfLayoutFormat
            {
                Layout = PdfLayoutType.Paginate // ✅ อนุญาตให้ข้อความขึ้นหน้าใหม่
            };

            // กำหนดขอบเขตของข้อความในหน้า PDF
            RectangleF textBounds = new RectangleF(40, hh += 20, page.Size.Width - 120, page.Size.Height - hh - 40);

            // วาดข้อความลงใน PDF
            PdfLayoutResult result = textElement.Draw(page, textBounds, layoutFormat);



            //graphics.DrawString(str, tFont, PdfBrushes.Black, new RectangleF(w, hh += 20, ww2 + 200, hh1), format2);
            //ลงชื่อ
            int hr = 330;
            graphics.DrawString("ลงชื่อ......................................ครูผู้สอน", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            graphics.DrawString("(" + HttpContext.Session.GetString("f_name") + ")", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);

            graphics.DrawString("ลงชื่อ......................................หัวหน้ากลุ่มสาระ", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(..........................................)", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);

            /*  graphics.DrawString("ลงชื่อ......................................เจ้าหน้าที่วัดผล", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
              graphics.DrawString("(..........................................)", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            */

            graphics.DrawString("ลงชื่อ................................", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(" + sqldatasetting.name3 + ")", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            graphics.DrawString(sqldatasetting.titlename3, tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);

            string pathpic3 = _env.WebRootPath + "/img/eri.png";
            FileStream imageStream3 = new FileStream(pathpic3, FileMode.Open, FileAccess.Read);
            PdfBitmap image3 = new PdfBitmap(imageStream3);
            graphics.DrawImage(image3, new RectangleF(60, hr += 30, 15, 15));
            graphics.DrawImage(image3, new RectangleF(120, hr, 15, 15));
            graphics.DrawString("อนุมัติ", tFont, PdfBrushes.Black, new PointF(80, hr - 2));
            graphics.DrawString("ไม่อนุมัติ เนื่องจาก..........................................................................................................", tFont, PdfBrushes.Black, new PointF(140, hr - 2));

            graphics.DrawString("ลงชื่อ................................", tFont, PdfBrushes.Black, new RectangleF(100, hr += 30, ww1, hh1), format1);
            graphics.DrawString("(" + sqldatasetting.nameboss + ")", tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);
            graphics.DrawString("ผู้อำนวยการ" + sqldatasetting.s_name, tFont, PdfBrushes.Black, new RectangleF(100, hr += 20, ww1, hh1), format1);


            ///หน้าที่ 2
            // เพิ่มหน้าที่ 2 และตั้งค่าแนวนอน
            // ✅ หน้าที่ 2 (แนวนอน)
            foreach (var drr in distinctRooms)
            {
                PdfStringFormat format2_1 = new PdfStringFormat();
                format2_1.Alignment = PdfTextAlignment.Center;
                PdfSection section = document.Sections.Add();
                section.PageSettings.Orientation = PdfPageOrientation.Landscape; // กำหนดเป็นแนวนอน
                PdfPage page2 = section.Pages.Add();
                PdfGraphics graphics2 = page2.Graphics;
                int ww1_1 = 500;
                int hh1_1 = 100;
                int ww1_2 = 700;
                int ww1_3 = 250;
                int w1 = 35;


                var sqldata = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == drr.s_floor && x.room_id == drr.room_id && x.u_code == t_code.ToString() && x.c_code == subject_id).OrderBy(x => x.checkdate1).ToListAsync();
                var datasql = sqldata.GroupBy(n => new { n.checkdate, n.period }).Select(x => new { checkdate = x.Key.checkdate, period = x.Key.period, Count = x.Count() > 1 }).ToList();
                //var sqlacc = await _context.Account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.id == t_code).FirstOrDefaultAsync();
                var sqlstudents = sqlstudentsAll.Where(x => x.s_floor == drr.s_floor && x.room_id == drr.room_id).ToList();
                var sqlcouse = await _context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.c_code == subject_id).FirstOrDefaultAsync();
                int totalcouse = (int)(sqlcouse.credit * 40);
                int x1 = 0;


                graphics2.DrawString("สรุปการเช็คเวลาเรียน", tFont, PdfBrushes.Black, new RectangleF(0, 0, page2.Size.Width, hh1), format2_1);
                graphics2.DrawString("รหัสวิชา " + subject_id + " ชื่อวิชา " + subject_name + "ชั้น " + drr.s_floor + "/" + drr.room_id + " ชื่อผู้สอน " + sqlaccAll.Fullname, tFont, PdfBrushes.Black, new RectangleF(0, 15, page2.Size.Width, hh1), format2_1);


                PdfLightTable table = new PdfLightTable();
                //Create a DataTable.
                DataTable dataTable = new DataTable();
                //Add columns to the DataTable
                dataTable.Columns.Add("ลำดับ");
                dataTable.Columns.Add("รหัส");
                dataTable.Columns.Add("ชื่อ-สกุล");
                // dataTable.Columns.Add("ชั้น");
                // ตั้งค่า PdfLightTable
                table.Style.CellPadding = 0.1f;
                table.Style.BorderPen = new PdfPen(PdfBrushes.Black, 0.1f); // ความหนา 2 หน่วย
                table.Style.ShowHeader = true;
                table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;


                foreach (var item in datasql)
                {
                    if (item.checkdate != null)
                    {
                        string verticalText = $"{item.checkdate} ({item.period})";
                        dataTable.Columns.Add(verticalText);
                    }
                }
                dataTable.Columns.Add("เวลาจริง");
                dataTable.Columns.Add("เวลาเรียน");
                dataTable.Columns.Add("%");
                /*for (int i = 1; i <= 60; i++)
                {
                    dataTable.Columns.Add(i.ToString());
                }*/


                int a = 1;

                foreach (var dr in sqlstudents)
                {

                    var name = $"{dr.titleId}{dr.s_fname} {dr.s_lname}";
                    // var classroom1 = $"{dr.s_floor}/{dr.room_id}";

                    dataTable.Rows.Add(new object[] {
                    a,
                    dr.s_code,
                    name

                });

                    int ckeckincouse = 0;
                    var row = dataTable.Rows.Cast<DataRow>().FirstOrDefault(r => r["รหัส"].ToString() == dr.s_code);
                    //var rowtotal = dataTable.Rows.Cast<DataRow>().FirstOrDefault(r => r["เวลาจริง"].ToString() == "เวลาจริง");
                    row["เวลาจริง"] = totalcouse;
                    if (row != null)
                    {
                        foreach (var item in datasql)
                        {
                            if (item.checkdate != null)
                            {
                                string verticalText = $"{item.checkdate} ({item.period})";

                                // ตรวจสอบว่าคอลัมน์มีอยู่ใน DataTable
                                if (dataTable.Columns.Contains(verticalText))
                                {
                                    // ค้นหาข้อมูลการมาโรงเรียนของนักเรียนคนปัจจุบัน
                                    var checknames = sqldata.FirstOrDefault(x => x.s_code == dr.s_code && x.checkdate == item.checkdate);

                                    if (checknames != null)
                                    {
                                        // กำหนดค่าตามสถานะ
                                        switch (checknames.c1)
                                        {
                                            case "1":
                                                row[verticalText] = "ม"; // มา
                                                ckeckincouse += 1;
                                                break;
                                            case "2":
                                                row[verticalText] = "ข"; // ขาด
                                                break;
                                            case "3":
                                                row[verticalText] = "ล"; // ลา
                                                                         // ckeckincouse += 1;
                                                break;
                                            case "4":
                                                row[verticalText] = "ส"; // สาย
                                                ckeckincouse += 1;
                                                break;
                                            case "5":
                                                row[verticalText] = "น"; // หนีเรียน
                                                break;
                                            case "6":
                                                row[verticalText] = "ก"; // กิจกรรม
                                                ckeckincouse += 1;
                                                break;
                                            case "7":
                                                row[verticalText] = "ป"; // ไปแข่งขัน
                                                break;
                                            case "8":
                                                row[verticalText] = "ย"; // ยกเว้น
                                                ckeckincouse += 1;
                                                break;
                                            case "9":
                                                row[verticalText] = "ส"; // สอบ
                                                ckeckincouse += 1;
                                                break;
                                            default:
                                                row[verticalText] = "-"; // ไม่ทราบสถานะ
                                                break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    row["เวลาเรียน"] = ckeckincouse;

                    ///
                    decimal pz = (ckeckincouse * 100) / totalcouse;
                    row["%"] = pz;
                    a += 1;
                }
                table.DataSource = dataTable;

                // Iterate through the columns and apply vertical text rotation


                table.Columns[0].Width = 20;
                table.Columns[1].Width = 25;
                table.Columns[2].Width = 120;
                //table.Columns[3].Width = 25;


                PdfCellStyle defStyle = new PdfCellStyle();
                if (totalcouse < 80)
                {
                    defStyle.Font = ttFont12;
                }
                else
                {
                    defStyle.Font = ttFont40;
                }
                defStyle.BackgroundBrush = PdfBrushes.White;
                // defStyle.BorderPen = borderPen;
                defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
                table.Style.DefaultStyle = defStyle;
                table.Style.ShowHeader = true;
                //Repeate header in all the pages
                table.Style.RepeatHeader = true;
                //Set header data from column caption
                table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                PdfStringFormat format22 = new PdfStringFormat();
                //Set the text Alignment
                format22.Alignment = PdfTextAlignment.Left;
                //Set the line Alignment
                format22.LineAlignment = PdfVerticalAlignment.Middle;
                table.Columns[2].StringFormat = format22;

                PdfStringFormat formath1 = new PdfStringFormat();

                //  table.Draw(page, new PointF(0, 51));
                PdfLightTableLayoutResult result1 = table.Draw(page2, new PointF(0, 51));

                // ตรวจสอบว่าตารางไปต่อที่หน้าใหม่หรือไม่
                PdfPage lastPage = result1.Page; // ✅ หน้าใหม่ที่ตารางไปจบ
                PdfGraphics graphics1_1 = lastPage.Graphics; // ✅ ใช้ Graphics ของหน้านี้

                // คำนวณตำแหน่งถัดไป (เพิ่มระยะห่าง 20px)
                float nextTextY = result1.Bounds.Bottom + 20;

            }

            // ✅ หน้าที่ 3 (แนวตั้ง - กลับมาเหมือนเดิม)
            /*  PdfPage page3 = document.Pages.Add();
              PdfGraphics graphics3 = page3.Graphics;
              graphics3.DrawString("หน้าที่ 3 - แนวตั้ง", new PdfStandardFont(PdfFontFamily.Helvetica, 12), PdfBrushes.Black, new PointF(10, 10));
            */

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปการเช็คชื่อรายวิชา" + subject_name + ".pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        [HttpPost]
        public async Task<IActionResult> frmsummarynamechecking(string datepickerstart, string datepickerend, int level)
        {
            if (datepickerstart == null)
            {
                //   ViewBag.CheckName = null;
                ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            }
            else
            {
                //   ViewBag.CheckName = checkItems;
                ViewBag.datetimesatrt = datepickerstart;
            }
            if (datepickerend == null)
            {
                //   ViewBag.CheckName = null;
                ViewBag.datepickerend = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            }
            else
            {
                //   ViewBag.CheckName = checkItems;
                ViewBag.datepickerend = datepickerend;
            }

            if (level == null || level == 0)
            {
                ViewBag.levelData = new SelectList(_context.category.Where(x => x.categoryId != 1).ToList(), "categoryId", "categoryName");
                ViewBag.currentTypelevel = level;
                Notify("กรุณาใส่กลุ่มสาระที่ต้องการปริ้นก่อน", notificationType: NotificationType.warning);
                return RedirectToAction("frmsummarynamechecking", "Classroom");
            }

            var result = Convert.ToDateTime(datepickerstart, usDtfi);
            var resultend = Convert.ToDateTime(datepickerend, usDtfi);

            System.DateTime sdate = Convert.ToDateTime(datepickerstart, usDtfi);
            System.DateTime edate = Convert.ToDateTime(datepickerend, usDtfi);
            PdfDocument document = new PdfDocument();
            //Set the standard font
            //  PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 20);
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            //Draw the text
            //Add a page to the document
            PdfPage page = document.Pages.Add();
            // PdfPage page2 = document.Pages.Add();
            int w = 35;
            int yy = 0;
            string[] sd = datepickerstart.ToString().Split('/');
            string[] ed = datepickerend.ToString().Split('/');
            DateTime StartDate = new DateTime(Convert.ToInt16(sd[2]), Convert.ToInt16(sd[1]),
                Convert.ToInt16(sd[0]));
            DateTime EndDate = new DateTime(Convert.ToInt16(ed[2]), Convert.ToInt16(ed[1]),
                Convert.ToInt16(ed[0]));

            if (StartDate.Year > 2500)
            {
                StartDate = StartDate.AddYears(-543);
            }
            if (EndDate.Year > 2500)
            {
                EndDate = EndDate.AddYears(-543);
            }

            int DayInterval = 1;
            PdfGraphics graphics1 = page.Graphics;
            // ขนาดของหน้า PDF
            float pageWidth = page.GetClientSize().Width;


            var datagroup = await _context.category.Where(x => x.categoryId == level).FirstOrDefaultAsync();




            // ข้อความที่จะวาด
            string title = "รายงานสรุปการเช็คชื่อของ " + datagroup.categoryName;
            string dateText = "จากวันที่วันที่ " + StartDate.ToString("dd/MM/yyyy", new CultureInfo("th-TH")) + " ถึงวันที่  " + EndDate.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

            // คำนวณความกว้างของข้อความ
            // กำหนดการจัดตำแหน่งแบบตรงกลาง
            PdfStringFormat formatCenter = new PdfStringFormat
            {
                Alignment = PdfTextAlignment.Center
            };
            graphics1.DrawString(title, BFont, PdfBrushes.Black, new PointF(pageWidth / 2, 0), formatCenter);
            graphics1.DrawString(dateText, bFont, PdfBrushes.Black, new PointF(pageWidth / 2, 20), formatCenter);
            ////ตาราง
            ///
            int no = 1;
            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("รายละเอียด");
            dataTable.Columns.Add("ลงชื่อ");
            var nextDay = EndDate.Date.AddDays(1);

            var checkAll = await _context.checkname
                .Where(x =>
                    x.ss_code == HttpContext.Session.GetString("s_code") &&
                    x.s_year == HttpContext.Session.GetString("year") &&
                    x.term == HttpContext.Session.GetInt32("term") &&
                    x.checkdate1 >= StartDate.Date &&
                    x.checkdate1 < nextDay)
                .ToListAsync();
            var datatescher = await _context.teacher.Where(x => x.categoryId == level.ToString() && x.status == "1" && x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.title).ToListAsync();
            var dataaccout = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code != 5).ToListAsync();
            var dataHcouse = await _context.period.Where(x => x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
            foreach (var dr in datatescher)
            {
                var name = dr.title.titleName + "" + dr.fname + " " + dr.lname;
                var detail = "";
                var dataacc = dataaccout.Where(x => x.idref == dr.t_Code).FirstOrDefault();
                var duplicateData = dataHcouse
    .Where(x => x.teacher_code == dr.t_Code)
    .GroupBy(x => new { x.teacher_code, x.year, x.term, x.s_floor, x.room_id, x.subject_id })
    .Select(g => new
    {
        TeacherCode = g.Key.teacher_code,
        subject_id = g.Key.subject_id,
        Year = g.Key.year,
        Term = g.Key.term,
        Floor = g.Key.s_floor,
        RoomId = g.Key.room_id,
        Count = g.Count() // นับจำนวนข้อมูลซ้ำ
    })
    .Where(g => g.Count > 1) // กรองเฉพาะข้อมูลที่ซ้ำ
    .ToList();
                foreach (var ddr in duplicateData)
                {
                    var duplicateCounts = checkAll
    .Where(x => x.ss_code == HttpContext.Session.GetString("s_code")
                && x.s_year == HttpContext.Session.GetString("year")
                && x.term == HttpContext.Session.GetInt32("term")
                && x.c_code == ddr.subject_id
                && x.u_code == dataacc.id.ToString()
                && x.s_floor == ddr.Floor
                && x.room_id == ddr.RoomId)
    .GroupBy(c => new { c.checkdate, c.period, c.s_year, c.term, c.c_code, c.u_code, c.s_floor, c.room_id })
    .Where(g => g.Count() > 1)
    .Select(g => new
    {
        SsCode = g.Key,          // รหัส ss_code
        Count = g.Count()         // นับจำนวนข้อมูลซ้ำ
    })
    .ToList();
                    int countc = 0;
                    if (duplicateCounts.Any())  // ตรวจสอบว่ามีข้อมูลในผลลัพธ์หรือไม่
                    {
                        countc = duplicateCounts.Count;  // นับจำนวนที่ตรงกับ ddr.s
                    }
                    decimal unit = 0;
                    var couses = await _context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.c_code == ddr.subject_id).FirstOrDefaultAsync();
                    if (couses != null)
                    {
                        unit = couses.credit;
                    }
                    else
                    {
                        unit = 0;
                    }

                    decimal total = unit * 2;
                    if (countc < total)
                    {
                        detail += ddr.subject_id + " " + ddr.Floor + "/" + ddr.RoomId + " (ต้องมีการเช็ค " + total + " ครั้งเช็คไป " + countc + " ครั้ง ไม่ครบ ";
                    }

                }

                if (detail == "")
                {
                    detail = "ครบ";
                }


                dataTable.Rows.Add(new object[] { no, name, detail, "" });
                no += 1;
            }
            table.DataSource = dataTable;
            //Create PDF light table build style settings instance.
            PdfCellStyle headerStyle = new PdfCellStyle(tFont, PdfBrushes.Black, PdfPens.DarkBlue);
            headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(255, 64, 64));
            headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            PdfStringFormat format1 = new PdfStringFormat();
            PdfStringFormat format2 = new PdfStringFormat();

            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Center;
            format1.Alignment = PdfTextAlignment.Left;
            format1.LineAlignment = PdfVerticalAlignment.Top;
            //Set the line Alignment
            format2.LineAlignment = PdfVerticalAlignment.Top;
            int x = 30;
            //Set right to left is true
            table.Columns[0].Width = 30;
            table.Columns[1].Width = 120;
            table.Columns[2].Width = 290;
            table.Columns[3].Width = 60;

            table.Columns[0].StringFormat = format2;
            table.Columns[1].StringFormat = format1;
            table.Columns[2].StringFormat = format1;
            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = ttFont;
            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.HeaderStyle = headerStyle;
            //Show the header row
            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            //Set layout properties
            PdfLayoutFormat format = new PdfLayoutFormat();
            format.Layout = PdfLayoutType.Paginate;
            table.Style.DefaultStyle = defStyle;

            float currentYPosition = 60;
            PdfLayoutResult gridResult = table.Draw(page, new PointF(10, currentYPosition));
            PdfPage currentPage = gridResult.Page; // หน้าใหม่ที่ตารางไปอยู่ (อัตโนมัติหากตารางข้ามหน้า)
            float nextPositionY = gridResult.Bounds.Bottom + 10;
            // ตรวจสอบว่าตำแหน่งถัดไปเกินหน้าหรือไม่
            if (nextPositionY >= currentPage.GetClientSize().Height)
            {
                // เพิ่มหน้าใหม่
                currentPage = document.Pages.Add();
                nextPositionY = 20; // เริ่มจากด้านบนของหน้าใหม่
            }
            graphics1.DrawString("ลงชื่อ......................................", bFont, PdfBrushes.Black, new PointF(pageWidth / 2, nextPositionY), formatCenter);
            graphics1.DrawString("(                                         )", bFont, PdfBrushes.Black, new PointF(pageWidth / 2, nextPositionY += bFont.Height), formatCenter);
            graphics1.DrawString($"หัวหน้า{datagroup.categoryName}", bFont, PdfBrushes.Black, new PointF(pageWidth / 2, nextPositionY += bFont.Height), formatCenter);

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปการเช็คชื่่อประจำสัปดาห์.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
            // return View();
        }
        public async Task<IActionResult> SignPdf()
        {
            return View();
        }
        // โหลด PDF
        [HttpPost]
        public ActionResult LoadPdf()
        {
            string filePath = _env.WebRootPath + "/Content/example.pdf"; // ไฟล์ PDF ต้นฉบับ
            if (!System.IO.File.Exists(filePath))
            {
                //  return HttpNotFound("PDF not found.");
            }

            byte[] pdfData = System.IO.File.ReadAllBytes(filePath);
            return File(pdfData, "application/pdf");
        }
        public async Task<IActionResult> GetStudentData(string subject_id, string t_code)
        {
            var lowAttendanceCount = 0; // ตัวแปรสำหรับเก็บจำนวน
            var sqldata = await _context.period.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.subject_id == subject_id && x.teacher_code == t_code).ToListAsync();
            // var datasql = sqldata.GroupBy(n => new { n.checkdate, n.period }).Select(x => new { checkdate = x.Key.checkdate, period = x.Key.period, Count = x.Count() > 1 }).ToList();
            var sqlacc = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.idref == t_code).FirstOrDefaultAsync();
            var dataTable = new List<object>();
            int a = 1;

            var sqlP = sqldata.GroupBy(x => new { x.subject_id, x.s_floor, x.room_id })
                .Select(x => new { subject_id = x.Key.subject_id, s_floor = x.Key.s_floor, room_id = x.Key.room_id, ccount = x.AsQueryable().Count() > 1 });

            foreach (var dr in sqlP)
            {
                var sqlcheck = await _context.checkname
                    .Where(x => x.ss_code == HttpContext.Session.GetString("s_code") &&
                                x.s_year == HttpContext.Session.GetString("year") &&
                                x.term == HttpContext.Session.GetInt32("term") &&
                                x.s_floor == dr.s_floor &&
                                x.room_id == dr.room_id &&
                                x.c_code == dr.subject_id &&
                                x.u_code == sqlacc.id.ToString())
                    .ToListAsync();

                var sqlstu = await _context.student
                    .Where(x => x.studentcol == HttpContext.Session.GetString("s_code") &&
                                x.s_floor == dr.s_floor &&
                                x.room_id == dr.room_id)
                    .ToListAsync();

                foreach (var ds in sqlstu)
                {
                    if (ds.s_staus == "1")
                    {

                        var sumtotal = sqlcheck.Count(x => x.s_code == ds.s_code);
                        var sumk = sqlcheck.Count(x => x.s_code == ds.s_code && x.c1 == "2"); // ขาด
                        var sumn = sqlcheck.Count(x => x.s_code == ds.s_code && x.c1 == "5"); // หนี
                        var sumkn = sumk + sumn;
                        var total = ((sumtotal - sumkn) * 100) / sumtotal;

                        if (total < 80)
                        {
                            lowAttendanceCount++; // เพิ่มจำนวน
                            // ตรวจสอบสถานะใน LowAttendanceStudent
                            var existsInLowAttendance = _context.LowAttendanceStudent.Any(l =>
                                l.StudentCode == ds.s_code &&
                                l.SubjectCode == dr.subject_id &&
                                l.SsCode == HttpContext.Session.GetString("s_code") &&
                                l.AcademicYear == HttpContext.Session.GetString("year") &&
                                l.Term == (int)HttpContext.Session.GetInt32("term") &&
                                l.Status != "0");
                            dataTable.Add(new
                            {
                                s_code = ds.s_code,
                                subjectId = sqlcheck.Where(x => x.s_code == ds.s_code).FirstOrDefault().c_code,
                                teacherId = sqlcheck.Where(x => x.s_code == ds.s_code).FirstOrDefault().u_code,
                                fullname = $"{ds.titleId}{ds.s_fname} {ds.s_lname}",
                                room = $"{ds.s_floor}/{ds.room_id}",
                                score = sumtotal,
                                studyTime = sumk + sumn,
                                percent = total,
                                status = existsInLowAttendance ? "1" : "0", // กำหนดสถานะ
                                isChecked = existsInLowAttendance // ระบุสถานะ checkbox
                            });
                        }
                    }
                }
            }

            return Json(dataTable);
        }

        public async Task<IActionResult> PrintLowAttendanceStudents()
        {

            PdfDocument document = new PdfDocument();

            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            //Draw the text
            //Add a page to the document
            var sqlstu = await _context.student
                        .AsNoTracking()
                        .Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1")
                        .Select(g => new { g.s_code, g.titleId, g.s_fname, g.s_lname, g.s_floor, g.room_id })
                        .ToListAsync();
            var sqldatacategory = await _context.category.Where(x => x.categoryId != 1).ToListAsync();
            var sqlperiod = await _context.period
                .AsNoTracking()
                .Include(x => x.Teacher)
                .Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            var couse = await _context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
            foreach (var dr in sqldatacategory)
            {
                string title = $"รายงานสรุปรายชื่อนักเรียนที่มีผลการเรียนไม่ถึง 80% ของ {dr.categoryName}";
                PdfPage page = document.Pages.Add();
                PdfGraphics graphics1 = page.Graphics;
                // ขนาดของหน้า PDF
                float pageWidth = page.GetClientSize().Width;
                PdfStringFormat formatCenter = new PdfStringFormat
                {
                    Alignment = PdfTextAlignment.Center
                };
                float pageHeight = page.GetClientSize().Height;
                int positionY = 20;
                graphics1.DrawString(title, tFont, PdfBrushes.Black, new PointF(pageWidth / 2, 0), formatCenter);
                var sqlp = sqlperiod.Where(x => x.Teacher.categoryId == dr.categoryId.ToString() && x.Teacher.s_code == HttpContext.Session.GetString("s_code")).OrderBy(x => x.teacher_code).ToList();
                var duplicateRecords = sqlp
    .GroupBy(x => new { x.teacher_code, x.teacher_name, x.subject_id, x.subject_name }) // จัดกลุ่มตามค่าที่ต้องการ
    .Where(g => g.Count() > 1) // กรองเฉพาะกลุ่มที่มีมากกว่า 1 รายการ (ข้อมูลซ้ำ)
    .Select(g => new { g.Key.teacher_code, g.Key.teacher_name, g.Key.subject_id, g.Key.subject_name }) // ดึงข้อมูลทั้งหมดที่อยู่ในกลุ่มนั้น
    .ToList();

                var sqlcheckAll = await _context.checkname
                        .AsNoTracking()
                    .Where(x => x.ss_code == HttpContext.Session.GetString("s_code") &&
                                x.s_year == HttpContext.Session.GetString("year") &&
                                x.term == HttpContext.Session.GetInt32("term") && x.period != "0")
                    .Select(x => new { x.s_code, x.c1, x.c_code, x.u_code }) // ดึงเฉพาะฟิลด์ที่ต้องใช้
                    .ToListAsync();
                foreach (var drr in duplicateRecords)
                {
                    var sqlacc = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.idref == drr.teacher_code).FirstOrDefaultAsync();
                    var sqlcheck = sqlcheckAll
                    .Where(x =>
                                x.c_code == drr.subject_id &&
                                x.u_code == sqlacc.id.ToString())
                    .Select(x => new { x.s_code, x.c1 }) // ดึงเฉพาะฟิลด์ที่ต้องใช้
                    .ToList();

                    var datacouse = couse.FirstOrDefault(x => x.c_code == drr.subject_id);

                    decimal sumtotal = 0;
                    decimal requiredAttendance = 0;
                    // ตรวจสอบว่า datacouse มีค่า null หรือไม่
                    if (datacouse?.credit != null && decimal.TryParse(datacouse.credit.ToString(), out sumtotal))
                    {
                        sumtotal *= 40; // คูณ 40 ถ้าจำเป็น (อาจไม่ต้องถ้าค่า credit เป็นชั่วโมงอยู่แล้ว)
                        requiredAttendance = sumtotal * 0.8M; // 80% ของ sumtotal
                    }

                    //  var requiredAttendance = sumtotal * 0.8; // 80% ของ sumtotal (40 * 0.8 = 32)

                    var studentsBelowThreshold = sqlcheck
                        .GroupBy(x => x.s_code) // จัดกลุ่มตาม student_id
                        .Select(g => new
                        {
                            StudentId = g.Key,
                            TotalCount = g.Count(), // จำนวนครั้งที่นักเรียนมีข้อมูลทั้งหมด
                            MatchedCount = g.Count(x => new[] { "1", "4", "6", "8", "9" }.Contains(x.c1)), // นับเฉพาะกรณีที่ c1 เป็น 1,6,8,9
                            KadLaCount = g.Count(x => new[] { "2", "3", "5", "7" }.Contains(x.c1))
                        })
                        .Where(g => g.MatchedCount < g.TotalCount * 0.8M) // กรองเฉพาะคนที่ไม่ถึง 80%
                        .ToList();


                    if (studentsBelowThreshold.Count > 0)
                    {
                        int positionY2 = 20;
                        PdfPage page2 = document.Pages.Add();
                        PdfGraphics graphics2 = page2.Graphics;
                        var name = $"{drr.teacher_name} รหัส:{drr.subject_id} ชื่อวิชา:{drr.subject_name}";
                        graphics2.DrawString(name, tFont, PdfBrushes.Black, new PointF(pageWidth / 2, positionY2), formatCenter);
                        positionY2 += 20;
                        PdfLightTable table = new PdfLightTable();
                        //Create a DataTable.
                        DataTable dataTable = new DataTable();
                        //Add columns to the DataTable
                        dataTable.Columns.Add("ลำดับ");
                        dataTable.Columns.Add("ชื่อ-สกุล");
                        dataTable.Columns.Add("เวลาเรียนเต็ม");
                        dataTable.Columns.Add("จำนวนเช็ค");
                        dataTable.Columns.Add("เวลาเรียน");
                        dataTable.Columns.Add("ขาด ลา หนี");
                        dataTable.Columns.Add("หมายเหตุ");

                        // ดึงข้อมูลนักเรียนที่มีเวลาเรียนน้อยกว่า 80%
                        int index = 1;
                        foreach (var student in studentsBelowThreshold)
                        {
                            // ค้นหาชื่อของนักเรียนจากฐานข้อมูล (_context.students)
                            var studentInfo = sqlstu.FirstOrDefault(s => s.s_code == student.StudentId);
                            string studentName = studentInfo != null ? studentInfo.titleId + "" + studentInfo.s_fname + " " + studentInfo.s_lname + " " + studentInfo.s_floor + "/" + studentInfo.room_id : "ไม่พบข้อมูล";

                            if (studentName != "ไม่พบข้อมูล")
                            {
                                // เพิ่มข้อมูลนักเรียนลงใน DataTable
                                dataTable.Rows.Add(
                                    index++,                   // ลำดับที่
                                    studentName,                // ชื่อ-สกุล
                                    sumtotal,                   // เวลาเรียนเต็ม
                                    student.TotalCount,         //จำนวน
                                    student.MatchedCount,       // เวลาเรียนที่ได้
                                    student.KadLaCount,
                                    "เวลาเรียนน้อยกว่า 80%"    // หมายเหตุ
                                );
                            }
                        }
                        // กำหนด DataTable ให้ PdfLightTable
                        table.DataSource = dataTable;

                        PdfStringFormat format1 = new PdfStringFormat();
                        PdfStringFormat format2 = new PdfStringFormat();

                        //Set the text Alignment
                        format2.Alignment = PdfTextAlignment.Center;
                        format1.Alignment = PdfTextAlignment.Left;
                        format1.LineAlignment = PdfVerticalAlignment.Top;
                        //Set the line Alignment
                        format2.LineAlignment = PdfVerticalAlignment.Top;
                        // ผสานเซลล์แถวแรกให้ครอบคลุมทุกคอลัมน์
                        table.Columns[0].Width = 50;
                        table.Columns[1].Width = 150;
                        table.Columns[2].Width = 50;
                        table.Columns[3].Width = 50;
                        table.Columns[4].Width = 50;
                        table.Columns[5].Width = 50;
                        table.Columns[6].Width = 100;
                        table.Columns[1].StringFormat = format1;
                        table.Columns[6].StringFormat = format1;

                        PdfCellStyle defStyle = new PdfCellStyle();
                        defStyle.Font = ttFont;
                        defStyle.BackgroundBrush = PdfBrushes.White;

                        // defStyle.BorderPen = borderPen;
                        defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
                        PdfCellStyle headerStyle = new PdfCellStyle(bFont, PdfBrushes.Black, PdfPens.DarkBlue);
                        headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
                        table.Style.HeaderStyle = headerStyle;
                        defStyle.Font = ttFont;
                        defStyle.BackgroundBrush = PdfBrushes.White;

                        // defStyle.BorderPen = borderPen;
                        defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

                        table.Style.DefaultStyle = defStyle;

                        // ปรับแต่งสไตล์
                        table.Style.ShowHeader = true; // ไม่แสดงหัวตาราง
                        table.Draw(page2, new PointF(0, positionY2));
                        positionY2 += table.Rows.Count * 20 + 30;
                    }
                }
            }

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปรายชื่อนักเรียนที่มีเวลาเรียนไม่ถึง 80%ทั้งหมด.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        public async Task<IActionResult> printHighAttendanceStudents()
        {

            PdfDocument document = new PdfDocument();

            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 11, PdfFontStyle.Regular);
            //Draw the text
            //Add a page to the document
            var sqlstu = await _context.student
                        .AsNoTracking()
                        .Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1")
                        .Select(g => new { g.s_code, g.titleId, g.s_fname, g.s_lname, g.s_floor, g.room_id })
                        .ToListAsync();
            var sqldatacategory = await _context.category.Where(x => x.categoryId != 1).ToListAsync();
            var sqlperiod = await _context.period
                .AsNoTracking()
                .Include(x => x.Teacher)
                .Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            var couse = await _context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
            foreach (var dr in sqldatacategory)
            {
                string title = $"รายงานสรุปรายชื่อนักเรียนที่มีเวลาเรียนไม่ถึงที่กำหนด ของ {dr.categoryName}";
                PdfPage page = document.Pages.Add();
                PdfGraphics graphics1 = page.Graphics;
                // ขนาดของหน้า PDF
                float pageWidth = page.GetClientSize().Width;
                PdfStringFormat formatCenter = new PdfStringFormat
                {
                    Alignment = PdfTextAlignment.Center
                };
                float pageHeight = page.GetClientSize().Height;
                int positionY = 20;
                graphics1.DrawString(title, tFont, PdfBrushes.Black, new PointF(pageWidth / 2, 0), formatCenter);
                var sqlp = sqlperiod.Where(x => x.Teacher.categoryId == dr.categoryId.ToString() && x.Teacher.s_code == HttpContext.Session.GetString("s_code")).OrderBy(x => x.teacher_code).ToList();
                var duplicateRecords = sqlp
    .GroupBy(x => new { x.teacher_code, x.teacher_name, x.subject_id, x.subject_name }) // จัดกลุ่มตามค่าที่ต้องการ
    .Where(g => g.Count() > 1) // กรองเฉพาะกลุ่มที่มีมากกว่า 1 รายการ (ข้อมูลซ้ำ)
    .Select(g => new { g.Key.teacher_code, g.Key.teacher_name, g.Key.subject_id, g.Key.subject_name }) // ดึงข้อมูลทั้งหมดที่อยู่ในกลุ่มนั้น
    .ToList();

                var sqlcheckAll = await _context.checkname
                        .AsNoTracking()
                    .Where(x => x.ss_code == HttpContext.Session.GetString("s_code") &&
                                x.s_year == HttpContext.Session.GetString("year") &&
                                x.term == HttpContext.Session.GetInt32("term") && x.period != "0")
                    .Select(x => new { x.s_code, x.c1, x.c_code, x.u_code }) // ดึงเฉพาะฟิลด์ที่ต้องใช้
                    .ToListAsync();
                foreach (var drr in duplicateRecords)
                {
                    var sqlacc = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.idref == drr.teacher_code).FirstOrDefaultAsync();
                    var sqlcheck = sqlcheckAll
                    .Where(x =>
                                x.c_code == drr.subject_id &&
                                x.u_code == sqlacc.id.ToString())
                    .Select(x => new { x.s_code, x.c1 }) // ดึงเฉพาะฟิลด์ที่ต้องใช้
                    .ToList();

                    var datacouse = couse.FirstOrDefault(x => x.c_code == drr.subject_id);

                    decimal sumtotal = 0;
                    decimal requiredAttendance = 0;
                    int totalAll = 0;
                    // ตรวจสอบว่า datacouse มีค่า null หรือไม่
                    if (datacouse?.credit != null && decimal.TryParse(datacouse.credit.ToString(), out sumtotal))
                    {
                        sumtotal *= 40; // คูณ 40 ถ้าจำเป็น (อาจไม่ต้องถ้าค่า credit เป็นชั่วโมงอยู่แล้ว)
                        requiredAttendance = sumtotal * 0.8M; // 80% ของ sumtotal
                        totalAll = Convert.ToInt32((sumtotal - (sumtotal * 80) / 100));
                    }

                    //  var requiredAttendance = sumtotal * 0.8; // 80% ของ sumtotal (40 * 0.8 = 32)

                    var studentsBelowThreshold = sqlcheck
                        .GroupBy(x => x.s_code) // จัดกลุ่มตาม student_id
                        .Select(g => new
                        {
                            StudentId = g.Key,
                            TotalCount = g.Count(), // จำนวนครั้งที่นักเรียนมีข้อมูลทั้งหมด
                            MatchedCount = g.Count(x => new[] { "1", "4", "6", "8", "9" }.Contains(x.c1)), // นับเฉพาะกรณีที่ c1 เป็น 1,6,8,9
                            KadLaCount = g.Count(x => new[] { "2", "3", "5", "7" }.Contains(x.c1))
                        })
                        .Where(g => g.KadLaCount >= totalAll) // กรองเฉพาะคนที่ไม่ถึง 80%
                        .ToList();


                    if (studentsBelowThreshold.Count > 0)
                    {
                        int positionY2 = 20;
                        PdfPage page2 = document.Pages.Add();
                        PdfGraphics graphics2 = page2.Graphics;
                        var name = $"{drr.teacher_name} รหัส:{drr.subject_id} ชื่อวิชา:{drr.subject_name}";
                        graphics2.DrawString(name, tFont, PdfBrushes.Black, new PointF(pageWidth / 2, positionY2), formatCenter);
                        positionY2 += 20;
                        PdfLightTable table = new PdfLightTable();
                        //Create a DataTable.
                        DataTable dataTable = new DataTable();
                        //Add columns to the DataTable
                        dataTable.Columns.Add("ลำดับ");
                        dataTable.Columns.Add("ชื่อ-สกุล");
                        dataTable.Columns.Add("เวลาเรียนเต็ม");
                        dataTable.Columns.Add("จำนวนเช็ค");
                        dataTable.Columns.Add("เวลาเรียน");
                        dataTable.Columns.Add("จำนวนที่กำหนด");
                        dataTable.Columns.Add("ขาด ลา หนี");
                        dataTable.Columns.Add("หมายเหตุ");

                        // ดึงข้อมูลนักเรียนที่มีเวลาเรียนน้อยกว่า 80%
                        int index = 1;
                        foreach (var student in studentsBelowThreshold)
                        {
                            // ค้นหาชื่อของนักเรียนจากฐานข้อมูล (_context.students)
                            var studentInfo = sqlstu.FirstOrDefault(s => s.s_code == student.StudentId);
                            string studentName = studentInfo != null ? studentInfo.titleId + "" + studentInfo.s_fname + " " + studentInfo.s_lname + " " + studentInfo.s_floor + "/" + studentInfo.room_id : "ไม่พบข้อมูล";

                            if (studentName != "ไม่พบข้อมูล")
                            {
                                // เพิ่มข้อมูลนักเรียนลงใน DataTable
                                dataTable.Rows.Add(
                                    index++,                   // ลำดับที่
                                    studentName,                // ชื่อ-สกุล
                                    sumtotal,                   // เวลาเรียนเต็ม
                                    student.TotalCount,         //จำนวน
                                    student.MatchedCount,       // เวลาเรียนที่ได้
                                    totalAll,
                                    student.KadLaCount,
                                    "เวลาเรียนน้อยกว่า 80%"    // หมายเหตุ
                                );
                            }
                        }
                        // กำหนด DataTable ให้ PdfLightTable
                        table.DataSource = dataTable;

                        PdfStringFormat format1 = new PdfStringFormat();
                        PdfStringFormat format2 = new PdfStringFormat();

                        //Set the text Alignment
                        format2.Alignment = PdfTextAlignment.Center;
                        format1.Alignment = PdfTextAlignment.Left;
                        format1.LineAlignment = PdfVerticalAlignment.Top;
                        //Set the line Alignment
                        format2.LineAlignment = PdfVerticalAlignment.Top;
                        // ผสานเซลล์แถวแรกให้ครอบคลุมทุกคอลัมน์
                        table.Columns[0].Width = 30;
                        table.Columns[1].Width = 130;
                        table.Columns[2].Width = 50;
                        table.Columns[3].Width = 40;
                        table.Columns[4].Width = 40;
                        table.Columns[5].Width = 70;
                        table.Columns[6].Width = 50;
                        table.Columns[7].Width = 90;
                        table.Columns[1].StringFormat = format1;
                        table.Columns[7].StringFormat = format1;

                        PdfCellStyle defStyle = new PdfCellStyle();
                        defStyle.Font = ttFont;
                        defStyle.BackgroundBrush = PdfBrushes.White;

                        // defStyle.BorderPen = borderPen;
                        defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
                        PdfCellStyle headerStyle = new PdfCellStyle(bFont, PdfBrushes.Black, PdfPens.DarkBlue);
                        headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
                        table.Style.HeaderStyle = headerStyle;
                        defStyle.Font = ttFont;
                        defStyle.BackgroundBrush = PdfBrushes.White;

                        // defStyle.BorderPen = borderPen;
                        defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

                        table.Style.DefaultStyle = defStyle;

                        // ปรับแต่งสไตล์
                        table.Style.ShowHeader = true; // ไม่แสดงหัวตาราง
                        table.Draw(page2, new PointF(0, positionY2));
                        positionY2 += table.Rows.Count * 20 + 30;
                    }
                }
            }

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปรายชื่อนักเรียนที่มีเวลาเรียนไม่ถึงที่กำหนดทั้งหมด.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
        public async Task<IActionResult> ExportActualLowAttendanceStudentsExcel()
        {
            var workbook = new ClosedXML.Excel.XLWorkbook();
            // ดึงข้อมูลครูทั้งหมดที่มี categoryId และ Navigation Property 'Category'
            var allTeachers = await _context.teacher
            .AsNoTracking()
            .Where(t => t.s_code == HttpContext.Session.GetString("s_code"))
            .ToListAsync();

            var allCategories = await _context.category
                .AsNoTracking()
                .Where(c => c.categoryId != 0)
                .ToListAsync();

            // Step 2: Perform the join in memory (client-side) using LINQ to Objects.
            var teachersWithCategory = (from t in allTeachers
                                        join c in allCategories on int.Parse(t.categoryId) equals c.categoryId
                                        select new
                                        {
                                            Teacher = t,
                                            CategoryName = c.categoryName
                                        })
                                        .ToList();

            // Group the results by category name.
            var teachersByCategory = teachersWithCategory
                .GroupBy(x => x.CategoryName ?? "ไม่ระบุกลุ่มสาระ")
                .OrderBy(g => g.Key);

            // Fetch all other data in advance to avoid multiple database calls inside loops.
            var sqlstu = await _context.student
                .AsNoTracking()
                .Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1")
                .Select(g => new { g.s_code, g.titleId, g.s_fname, g.s_lname, g.s_floor, g.room_id })
                .ToListAsync();

            var sqlcheckAll = await _context.checkname
                .AsNoTracking()
                .Where(x => x.ss_code == HttpContext.Session.GetString("s_code") &&
                            x.s_year == HttpContext.Session.GetString("year") &&
                            x.term == HttpContext.Session.GetInt32("term") && x.period != "0")
                .Select(x => new { x.s_code, x.c1, x.c_code, x.u_code })
                .ToListAsync();

            var allAccounts = await _context.account
                .AsNoTracking()
                .Where(x => x.s_code == HttpContext.Session.GetString("s_code"))
                .ToListAsync();

            var allPeriods = await _context.period
                .AsNoTracking()
                .Where(x => x.s_code == HttpContext.Session.GetString("s_code") &&
                            x.year == HttpContext.Session.GetString("year") &&
                            x.term == HttpContext.Session.GetInt32("term"))
                .ToListAsync();

            foreach (var categoryGroup in teachersByCategory)
            {
                var worksheetName = categoryGroup.Key.Length > 31 ? categoryGroup.Key.Substring(0, 31) : categoryGroup.Key;
                var worksheet = workbook.Worksheets.Add(worksheetName);

                // Updated Header with Student ID and Subject ID
                worksheet.Cell(1, 1).Value = "ลำดับ";
                worksheet.Cell(1, 2).Value = "รหัสนักเรียน";
                worksheet.Cell(1, 3).Value = "ชั้น";
                worksheet.Cell(1, 4).Value = "ห้อง";
                worksheet.Cell(1, 5).Value = "ชื่อ-สกุล";
                worksheet.Cell(1, 6).Value = "ครูผู้สอน";
                worksheet.Cell(1, 7).Value = "รหัสวิชา";
                worksheet.Cell(1, 8).Value = "รายวิชา";
                worksheet.Cell(1, 9).Value = "จำนวนคาบเต็ม";
                worksheet.Cell(1, 10).Value = "จำนวนคาบที่เช็ค";
                worksheet.Cell(1, 11).Value = "จำนวนคาบเข้าเรียน";
                worksheet.Cell(1, 12).Value = "ขาด ลา หนี";
                worksheet.Cell(1, 13).Value = "หมายเหตุ";

                int row = 2;

                foreach (var item in categoryGroup)
                {
                    var teacher = item.Teacher;

                    var sqlacc = allAccounts.FirstOrDefault(x => x.idref == teacher.t_Code);

                    if (sqlacc != null)
                    {
                        var sqlperiod = allPeriods.Where(x => x.teacher_code == teacher.t_Code).ToList();

                        foreach (var period in sqlperiod)
                        {
                            var sqlcheck = sqlcheckAll
                                .Where(x => x.c_code == period.subject_id && x.u_code == sqlacc.id.ToString())
                                .ToList();

                            var studentsBelowThreshold = sqlcheck
                                .GroupBy(x => x.s_code)
                                .Select(g => new
                                {
                                    StudentId = g.Key,
                                    TotalSessions = g.Count(),
                                    AttendedCount = g.Count(x => new[] { "1", "4", "6", "8", "9" }.Contains(x.c1)),
                                    KadLaCount = g.Count(x => new[] { "2", "3", "5", "7" }.Contains(x.c1))
                                })
                                .Where(g => g.AttendedCount < g.TotalSessions * 0.8M)
                                .ToList();

                            int index = 1;
                            foreach (var student in studentsBelowThreshold)
                            {
                                var studentInfo = sqlstu.FirstOrDefault(s => s.s_code == student.StudentId);
                                if (studentInfo == null) continue;

                                string grade = studentInfo.s_floor ?? "-";
                                int room = studentInfo.room_id ?? 0;
                                string studentName = $"{studentInfo.titleId}{studentInfo.s_fname} {studentInfo.s_lname}";

                                string teacherName = period.teacher_name ?? "-";
                                string subjectName = period.subject_name ?? "-";
                                string subjectId = period.subject_id ?? "-";

                                worksheet.Cell(row, 1).Value = index++;
                                worksheet.Cell(row, 2).Value = student.StudentId; // Student ID
                                worksheet.Cell(row, 3).Value = grade;
                                worksheet.Cell(row, 4).Value = room;
                                worksheet.Cell(row, 5).Value = studentName;
                                worksheet.Cell(row, 6).Value = teacherName;
                                worksheet.Cell(row, 7).Value = subjectId; // Subject ID
                                worksheet.Cell(row, 8).Value = subjectName;
                                worksheet.Cell(row, 9).Value = student.TotalSessions;
                                worksheet.Cell(row, 10).Value = student.TotalSessions;
                                worksheet.Cell(row, 11).Value = student.AttendedCount;
                                worksheet.Cell(row, 12).Value = student.KadLaCount;
                                worksheet.Cell(row, 13).Value = "เวลาเรียนน้อยกว่า 80%";

                                row++;
                            }
                        }
                    }
                }
                worksheet.Columns().AdjustToContents();
            }
            // ส่งไฟล์
            var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            string excelName = "รายชื่อนักเรียนไม่ถึง80.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }
        public async Task<IActionResult> printsummarizecalculate(string subject_id, string subject_name, string s_floor, int room_id, int t_code)
        {
            // 1. Initialize Document and Fonts
            PdfDocument document = new PdfDocument();

            document.PageSettings.Size = PdfPageSize.A4;
            document.PageSettings.Orientation = PdfPageOrientation.Portrait;

            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            var nowdate = DateTime.Now.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Subdistricts).Include(x => x.Provinces).Include(x => x.Districts).FirstOrDefaultAsync();
            // 4. Fetch data and draw table (Same as your code)
            var sqldata = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.room_id == room_id).OrderBy(x => x.checkdate1).ToListAsync();
            var datasql = sqldata.GroupBy(n => new { n.checkdate, n.period }).Select(x => new { checkdate = x.Key.checkdate, period = x.Key.period, Count = x.Count() > 1 }).ToList();
            var sqlacc = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.id == Convert.ToInt32(sqldata[0].u_code)).FirstOrDefaultAsync();
            var query = _context.student
                .Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1");
            query = query.Where(x => _context.studentgroup.Any(g => g.StudentID == x.s_code && g.GroupID == room_id));
            var sqlstudents = await query.ToListAsync();
            var sqlcouse = await _context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.c_code == subject_id).FirstOrDefaultAsync();
            if (sqlcouse == null)
            {
                sqlcouse = new Models.course();
                sqlcouse.credit = 0.5m;
            }
            int totalcouse = (int)(sqlcouse.credit * 40);
            string pathpic1 = _env.WebRootPath + $"/img/{sqldatasetting?.PhotoUrl ?? "logo.png"}";
            if (!System.IO.File.Exists(pathpic1))
            {
                pathpic1 = _env.WebRootPath + "/img/logo.png";
            }

            var studentGrades = await _context.studentgrades
        .Where(x => x.GroupID == room_id) // หรือใช้เงื่อนไขอื่นที่ระบุวิชา/กิจกรรม
        .ToListAsync();
            int activityPassedCount = studentGrades.Count(g => g.Grade == "ผ" || g.Grade == "ผ่าน");
            int activityFailedCount = studentGrades.Count(g => g.Grade == "มผ" || g.Grade == "ไม่ผ่าน");

            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 15, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont12 = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont40 = new PdfTrueTypeFont(fontStream, 8, PdfFontStyle.Regular);

            // สร้าง StringFormat สำหรับจัดกึ่งกลาง
            PdfStringFormat centerFormat = new PdfStringFormat();
            centerFormat.Alignment = PdfTextAlignment.Center;
            PdfStringFormat leftFormat = new PdfStringFormat();
            leftFormat.Alignment = PdfTextAlignment.Left;

            // 2. Add the Cover Page (Page 1)
            PdfPage coverPage = document.Pages.Add();
            PdfGraphics coverGraphics = coverPage.Graphics;

            // คำนวณความกว้างหน้ากระดาษเพื่อใช้ใน RectangleF
            float pageWidth = coverPage.Size.Width;
            float xOffset = 5f;
            float adjustedWidth = pageWidth - (xOffset * 2);
            // แก้ไขการวาดข้อความให้ใช้ RectangleF เพื่อจัดกึ่งกลาง
            coverGraphics.DrawImage(image1, new RectangleF(pageWidth / 2 - 30, 40, 60, 60)); // โลโก้อยู่กึ่งกลาง
            float currentY = 110;
            coverGraphics.DrawString(
                "แบบบันทึกผลกิจกรรมพัฒนาผู้เรียน",
                BFont, PdfBrushes.Black,
                // ใช้ XOffset และ AdjustedWidth
                new RectangleF(xOffset, currentY, adjustedWidth, BFont.Height * 1.5f),
                centerFormat
            );
            currentY += BFont.Height + 10;
            // 2. ชื่อโรงเรียน
            coverGraphics.DrawString(
                $"{sqldatasetting?.s_name}",
                BFont, PdfBrushes.Black,
                new RectangleF(xOffset, currentY, adjustedWidth, BFont.Height * 1.5f),
                centerFormat
            );
            currentY += BFont.Height + 10;

            // 3. ที่ตั้ง
            coverGraphics.DrawString(
                $"อำเภอ{sqldatasetting?.Districts?.name_in_thai} จังหวัด{sqldatasetting?.Provinces?.name_in_thai}",
                bFont, PdfBrushes.Black,
                new RectangleF(xOffset, currentY, adjustedWidth, bFont.Height * 1.5f),
                centerFormat
            );
            currentY += bFont.Height + 10;

            // 4. ภาคเรียน/ปีการศึกษา
            string textTermYear = $"ภาคเรียนที่ {HttpContext.Session.GetInt32("term")}          ปีการศึกษา {HttpContext.Session.GetString("year")}";
            coverGraphics.DrawString(
                textTermYear,
                bFont, PdfBrushes.Black,
                new RectangleF(xOffset, currentY, adjustedWidth, bFont.Height * 1.5f),
                centerFormat
            );
            // PdfLightTableLayoutResult result = table.Draw(page, new PointF(0, 51));
            float coverNextY = 220;
            coverGraphics.DrawString($"ชั้นเรียน/กลุ่มที่เรียน {s_floor}/{room_id}", tFont, PdfBrushes.Black, new PointF(60, coverNextY));
            coverGraphics.DrawString($"จำนวน {sqlcouse.credit} ชั่วโมง/คาบ/สัปดาห์", tFont, PdfBrushes.Black, new PointF(380, coverNextY));
            coverNextY += 30;
            coverGraphics.DrawString("ครูผู้สอน 1....................................................", tFont, PdfBrushes.Black, new PointF(60, coverNextY));
            coverNextY += 30;

            // --- การคำนวณตำแหน่งสำหรับตารางเคียงข้างกัน ---
            float totalWidth = coverGraphics.ClientSize.Width;
            float margin = 35; // ระยะห่างระหว่างตาราง
            float tableWidth = (totalWidth - margin) / 2;
            float tableStartY = coverNextY + 20; // Y position for the tables
            float leftTableX = 0; // เริ่มจากขอบซ้าย

            PdfLightTable activityTable = new PdfLightTable();
            DataTable activityData = new DataTable();
            // คอลัมน์ตามแบบฟอร์ม: 4 คอลัมน์
            activityData.Columns.Add("จำนวนนักเรียน\nทั้งหมด");
            activityData.Columns.Add("ผลการประเมิน\nผ่าน");
            activityData.Columns.Add("ผลการประเมิน\nไม่ผ่าน");
            activityData.Columns.Add("หมายเหตุ");


            activityData.Rows.Add(sqlstudents.Count, activityPassedCount, activityFailedCount, "");
            activityTable.DataSource = activityData;

            activityTable.Style.CellPadding = 4;// เพิ่มระยะห่าง 2 หน่วย

            activityTable.Style.HeaderStyle = new PdfCellStyle();
            activityTable.Style.DefaultStyle.Font = tFont;
            activityTable.Style.HeaderStyle.Font = bFont;
            activityTable.Style.DefaultStyle.BorderPen = new PdfPen(PdfBrushes.Black, 1);
            activityTable.Style.HeaderStyle.BorderPen = new PdfPen(PdfBrushes.Black, 1);


            activityTable.Style.ShowHeader = true;
            activityTable.Style.RepeatHeader = true;

            activityTable.Columns[0].Width = tableWidth * 0.30f; // 20%
            activityTable.Columns[1].Width = tableWidth * 0.30f; // 30% (กว้างขึ้น)
            activityTable.Columns[2].Width = tableWidth * 0.30f; // 30% (กว้างขึ้น)
            activityTable.Columns[3].Width = tableWidth * 0.23f; // 20%
            // กำหนดความกว้างคอลัมน์ตาม tableWidth ที่คำนวณแล้ว (4 คอลัมน์เท่ากัน)
            for (int i = 0; i < activityTable.Columns.Count; i++)
            {
                //activityTable.Columns[i].Width = tableWidth / 4;
                activityTable.Columns[i].StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            }

            // วาดหัวข้อ
            coverGraphics.DrawString("สรุปผลการประเมินกิจกรรมพัฒนาผู้เรียน", bFont, PdfBrushes.Black, new PointF(leftTableX, coverNextY));

            // วาดตาราง (ใช้ Draw ที่คืนค่า void เพื่อหลีกเลี่ยง error CS0029)
            activityTable.Draw(coverGraphics, new PointF(leftTableX, tableStartY));

            // คำนวณความสูงโดยประมาณของตารางกิจกรรม (2 แถว: Header + Data)
            float approxRowHeight = tFont.Height * 2f;
            float approxTableHeight = approxRowHeight * 2 + 10; // +10 for margin/padding

            // ----------------------------------------------------------------------
            // --- 2. ตาราง "สรุปผลการประเมินคุณลักษณะอันพึงประสงค์" (RIGHT SIDE) ---
            // ----------------------------------------------------------------------
            float rightTableX = tableWidth + margin; // ตำแหน่งเริ่มตารางขวา

            PdfLightTable attributeTable = new PdfLightTable();
            DataTable attributeData = new DataTable();
            // คอลัมน์ตามแบบฟอร์ม: 5 คอลัมน์
            //attributeData.Columns.Add("ประเมินคุณลักษณะ\nอันพึงประสงค์");
            attributeData.Columns.Add("3 = ดีเยี่ยม");
            attributeData.Columns.Add("2 = ดี");
            attributeData.Columns.Add("1 = ผ่าน");
            attributeData.Columns.Add("0 = ไม่ผ่าน");

            attributeData.Rows.Add("-", "-", "-", "-");
            attributeTable.DataSource = attributeData;

            attributeTable.Style.HeaderStyle = new PdfCellStyle();
            attributeTable.Style.DefaultStyle.Font = tFont;
            attributeTable.Style.HeaderStyle.Font = bFont;
            attributeTable.Style.DefaultStyle.BorderPen = new PdfPen(PdfBrushes.Black, 1);
            attributeTable.Style.HeaderStyle.BorderPen = new PdfPen(PdfBrushes.Black, 1);


            attributeTable.Style.ShowHeader = true;
            attributeTable.Style.RepeatHeader = true;
            // กำหนดความกว้างคอลัมน์ในตารางคุณลักษณะฯ 
            attributeTable.Columns[0].Width = tableWidth * 0.35f; // คอลัมน์แรกกว้างกว่า
            attributeTable.Columns[1].Width = tableWidth * 0.1625f; // 4 คอลัมน์ที่เหลือแบ่งกัน
            attributeTable.Columns[2].Width = tableWidth * 0.1625f;
            attributeTable.Columns[3].Width = tableWidth * 0.2625f;
            // attributeTable.Columns[4].Width = tableWidth * 0.1625f;

            activityTable.Style.ShowHeader = true;
            activityTable.Style.RepeatHeader = true;
            for (int i = 0; i < attributeTable.Columns.Count; i++)
            {
                attributeTable.Columns[i].StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            }

            // วาดหัวข้อ (จัดตำแหน่งขวา)
            coverGraphics.DrawString("สรุปผลการประเมินคุณลักษณะอันพึงประสงค์", bFont, PdfBrushes.Black, new PointF(rightTableX, coverNextY));

            // วาดตารางคุณลักษณะฯ
            attributeTable.Draw(coverGraphics, new PointF(rightTableX, tableStartY));


            // คำนวณตำแหน่งต่อไปสำหรับการเซ็นชื่อ (ต้องอยู่ใต้ตารางที่วาดต่ำที่สุด)
            // ใช้ความสูงของตารางที่คำนวณโดยประมาณ
            coverNextY = tableStartY + approxTableHeight + 40;

            // -------------------------------------------------------------------
            // --- ส่วนของการเซ็นชื่อและตำแหน่ง (ต่อจากตาราง) ---
            // -------------------------------------------------------------------

            // ตำแหน่ง X สำหรับข้อความเซ็นชื่อ (ต้องอยู่ตรงกลางตารางแต่ละฝั่ง)
            float signLeftX = leftTableX + tableWidth / 4;
            float signRightX = rightTableX + tableWidth / 4;

            // วาดหัวข้อเซ็นชื่อ
            coverGraphics.DrawString("การอนุมัติผลการประเมินกิจกรรม", bFont, PdfBrushes.Black, new PointF(0, coverNextY));

            coverNextY += 30;

            // วาดชื่อผู้เซ็น (ปรับให้เข้ากับรูปแบบหน้าปก)
            coverGraphics.DrawString($"ครูผู้สอน", tFont, PdfBrushes.Black, new PointF(rightTableX + 10, coverNextY));
            coverGraphics.DrawString($"ลงชื่อ................................", tFont, PdfBrushes.Black, new PointF(signLeftX, coverNextY));
            coverNextY += 20;

            coverGraphics.DrawString($"หัวหน้างานกิจกรรม", tFont, PdfBrushes.Black, new PointF(rightTableX + 10, coverNextY));
            coverGraphics.DrawString($"ลงชื่อ................................", tFont, PdfBrushes.Black, new PointF(signLeftX, coverNextY));
            coverNextY += 20;

            coverGraphics.DrawString($"หัวหน้ากลุ่มกิจกรรมพัฒนาผู้เรียน", tFont, PdfBrushes.Black, new PointF(rightTableX + 10, coverNextY));
            coverGraphics.DrawString($"ลงชื่อ................................", tFont, PdfBrushes.Black, new PointF(signLeftX, coverNextY));
            coverNextY += 20;

            coverGraphics.DrawString($"หัวหน้างานวัดผลประเมินผล", tFont, PdfBrushes.Black, new PointF(rightTableX + 10, coverNextY));
            coverGraphics.DrawString($"ลงชื่อ................................", tFont, PdfBrushes.Black, new PointF(signLeftX, coverNextY));
            coverNextY += 20;

            coverGraphics.DrawString("เรียนเสนอเพื่อพิจารณาอนุมัติ", bFont, PdfBrushes.Black, new PointF(0, coverNextY));
            coverNextY += 30;
            coverGraphics.DrawString($"{sqldatasetting.titlename3}", tFont, PdfBrushes.Black, new PointF(rightTableX + 10, coverNextY));
            coverGraphics.DrawString($"ลงชื่อ................................", tFont, PdfBrushes.Black, new PointF(signLeftX, coverNextY));
            coverNextY += 30; // เว้นช่องว่างระหว่างลายเซ็นกับ Checkbox

            // 3. Checkbox (อนุมัติ/ไม่อนุมัติ)
            float checkboxSize = 10;
            float checkboxSpacing = 15;
            float checkboxX = signLeftX + 10;

            // ช่อง อนุมัติ
            coverGraphics.DrawRectangle(new PdfPen(PdfBrushes.Black, 1), checkboxX, coverNextY, checkboxSize, checkboxSize);
            coverGraphics.DrawString("อนุมัติ", tFont, PdfBrushes.Black, new PointF(checkboxX + checkboxSize + 5, coverNextY - 5));

            // ช่อง ไม่อนุมัติ
            checkboxX += (checkboxSize * 2) + checkboxSpacing + 40; // เว้นระยะ
            coverGraphics.DrawRectangle(new PdfPen(PdfBrushes.Black, 1), checkboxX, coverNextY, checkboxSize, checkboxSize);
            coverGraphics.DrawString("ไม่อนุมัติ", tFont, PdfBrushes.Black, new PointF(checkboxX + checkboxSize + 5, coverNextY - 5));

            coverNextY += 40; // เว้นระยะห่างก่อนลายเซ็น ผอ.

            // 4. ลายเซ็น ผู้อำนวยการโรงเรียน (กลางค่อนไปทางขวา)

            // ตำแหน่งสำหรับลายเซ็น
            float directorSignX = pageWidth / 2 + 30;

            coverGraphics.DrawString($"ลงชื่อ................................", tFont, PdfBrushes.Black, new PointF(directorSignX, coverNextY));
            coverNextY += 20;

            coverGraphics.DrawString($"ผู้อำนวยการ{sqldatasetting.s_name}", tFont, PdfBrushes.Black, new PointF(directorSignX, coverNextY));
            // 3. Add a new section and page for the data table (Page 2)
            PdfSection section = document.Sections.Add();
            section.PageSettings.Orientation = PdfPageOrientation.Landscape;
            PdfPage page = section.Pages.Add();
            PdfGraphics graphics = page.Graphics;



            graphics.DrawString("สรุปการเช็คเวลาเรียน", tFont, PdfBrushes.Black, new RectangleF(0, 0, page.Size.Width, 100), centerFormat);
            graphics.DrawString("รหัสวิชา " + subject_id + " ชื่อวิชา " + subject_name + "ชั้น " + s_floor + "/" + room_id + " ชื่อผู้สอน " + (sqlacc?.Fullname ?? ""), tFont, PdfBrushes.Black, new RectangleF(0, 15, page.Size.Width, 100), centerFormat);

            PdfLightTable table = new PdfLightTable();
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("รหัส");
            dataTable.Columns.Add("ชื่อ-สกุล");
            table.Style.CellPadding = 0.1f;
            table.Style.BorderPen = new PdfPen(PdfBrushes.Black, 0.1f);
            table.Style.ShowHeader = true;
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;

            foreach (var item in datasql)
            {
                if (item.checkdate != null)
                {
                    string verticalText = $"{item.checkdate} ({item.period})";
                    dataTable.Columns.Add(verticalText);
                }
            }
            dataTable.Columns.Add("เวลาจริง");
            dataTable.Columns.Add("เวลาเรียน");
            dataTable.Columns.Add("%");

            int a = 1;
            foreach (var dr in sqlstudents)
            {
                var name = $"{dr.titleId}{dr.s_fname} {dr.s_lname}";
                dataTable.Rows.Add(new object[] { a, dr.s_code, name });
                int ckeckincouse = 0;
                var row = dataTable.Rows.Cast<DataRow>().FirstOrDefault(r => r["รหัส"].ToString() == dr.s_code);
                row["เวลาจริง"] = totalcouse;
                if (row != null)
                {
                    foreach (var item in datasql)
                    {
                        if (item.checkdate != null)
                        {
                            string verticalText = $"{item.checkdate} ({item.period})";
                            if (dataTable.Columns.Contains(verticalText))
                            {
                                var checknames = sqldata.FirstOrDefault(x => x.s_code == dr.s_code && x.checkdate == item.checkdate);
                                if (checknames != null)
                                {
                                    switch (checknames.c1)
                                    {
                                        case "1":
                                            row[verticalText] = "ม";
                                            ckeckincouse += 1;
                                            break;
                                        case "2":
                                            row[verticalText] = "ข";
                                            break;
                                        case "3":
                                            row[verticalText] = "ล";
                                            break;
                                        case "4":
                                            row[verticalText] = "ส";
                                            ckeckincouse += 1;
                                            break;
                                        case "5":
                                            row[verticalText] = "น";
                                            break;
                                        case "6":
                                            row[verticalText] = "ก";
                                            ckeckincouse += 1;
                                            break;
                                        case "7":
                                            row[verticalText] = "ป";
                                            break;
                                        case "8":
                                            row[verticalText] = "ย";
                                            ckeckincouse += 1;
                                            break;
                                        case "9":
                                            row[verticalText] = "ส";
                                            ckeckincouse += 1;
                                            break;
                                        default:
                                            row[verticalText] = "-";
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
                row["เวลาเรียน"] = ckeckincouse;
                decimal pz = 0;
                if (totalcouse != 0)
                {
                    pz = (ckeckincouse * 100m) / totalcouse;
                }
                row["%"] = pz;
                a += 1;
            }
            table.DataSource = dataTable;
            table.Columns[0].Width = 20;
            table.Columns[1].Width = 25;
            table.Columns[2].Width = 120;

            PdfCellStyle defStyle = new PdfCellStyle();
            if (totalcouse < 80)
            {
                defStyle.Font = ttFont12;
            }
            else
            {
                defStyle.Font = ttFont40;
            }
            defStyle.BackgroundBrush = PdfBrushes.White;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            table.Style.DefaultStyle = defStyle;
            table.Style.ShowHeader = true;
            table.Style.RepeatHeader = true;
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            PdfStringFormat format22 = new PdfStringFormat();
            format22.Alignment = PdfTextAlignment.Left;
            format22.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[2].StringFormat = format22;

            PdfLightTableLayoutResult result = table.Draw(page, new PointF(0, 51));
            PdfPage lastPage = result.Page;
            PdfGraphics graphics1_1 = lastPage.Graphics;
            float nextTextY = result.Bounds.Bottom + 20;

            graphics1_1.DrawString($"ลงชื่อ................................ครูผู้สอน", tFont, PdfBrushes.Black, new PointF(0, nextTextY));
            graphics1_1.DrawString($"ลงชื่อ................................หัวหน้ากลุ่มสาระ", tFont, PdfBrushes.Black, new PointF(lastPage.Size.Width / 2, nextTextY));
            graphics1_1.DrawString($"   ({sqlacc.Fullname})", tFont, PdfBrushes.Black, new PointF(0, nextTextY + 15));
            graphics1_1.DrawString($"   (                                 )", tFont, PdfBrushes.Black, new PointF(lastPage.Size.Width / 2, nextTextY + 15));

            //หน้าที่ 3
            PdfPage detailPage = document.Pages.Add();
            PdfGraphics detailGraphics = detailPage.Graphics;
            float detailPageWidth = detailGraphics.ClientSize.Width;
            float detailNextY = 40;

            // หัวข้อตาราง
            string detailHeader = $"ตารางบันทึกผลกิจกรรมพัฒนาผู้เรียน ชั้นเรียน/กลุ่มที่เรียน {s_floor}/{room_id}";
            detailGraphics.DrawString(
                detailHeader,
                BFont, PdfBrushes.Black,
                new RectangleF(0, detailNextY, detailPageWidth, BFont.Height * 1.5f),
                centerFormat
            );
            detailNextY += BFont.Height + 20;
            // 1. ดึงข้อมูลเกรดและนักเรียน (ใช้ตัวแปรที่ดึงไว้ก่อนหน้านี้)
            string currentYear = HttpContext.Session.GetString("year");
            int? currentTerm = HttpContext.Session.GetInt32("term");
            string subjectId = subject_id; // ใช้ subject_id ที่ดึงมาก่อนหน้า
                                           // ค้นหากลุ่มทั้งหมดที่เชื่อมโยงกับวิชา (subject_id) นี้
            var relatedGroups = await _context.groups
                .Where(g => g.subject_id == subjectId)
                .Select(g => g.GroupID)
                .ToListAsync();


            // *** 2. ดึงข้อมูลเกรดและ JOIN กับ StudentGroup เพื่อกรองตามปี/เทอม ***
            var studentDetailsForTable = await _context.studentgrades // เปลี่ยน studentgrades เป็น StudentGrades ตาม Model
       .Where(sg => relatedGroups.Contains(sg.GroupID))
       .Join(
           _context.studentgroup, // เปลี่ยน studentgroup เป็น StudentGroup ตาม Model
           sg => new { sg.StudentID, sg.GroupID },
           stg => new { stg.StudentID, stg.GroupID },
           (sg, stg) => new { StudentGrade = sg, StudentGroup = stg }
       )
       // กรองเฉพาะนักเรียนที่ลงทะเบียนในกลุ่มนี้ในปีและเทอมปัจจุบัน
       .Where(x => x.StudentGroup.s_year == currentYear && x.StudentGroup.term == currentTerm)
       .Join(
           _context.student, // ต้อง Join กับตาราง student เพื่อดึงชื่อเต็ม (fullname)
           x => x.StudentGrade.StudentID,
           s => s.s_code,
           (x, s) => new { x.StudentGrade, StudentInfo = s }
       )
       .Select(x => new
       {
           StudentID = x.StudentGrade.StudentID,
           FullName = x.StudentInfo.titleId + x.StudentInfo.s_fname + " " + x.StudentInfo.s_lname, // สมมติว่าคอลัมน์ชื่อเต็มในตาราง student คือ full_name
           Score = x.StudentGrade.Score,
           // สมมติว่าคอลัมน์ Grade ใน StudentGrades เก็บผลประเมินกิจกรรม (ผ/มผ)
           ActivityGrade = x.StudentGrade.Grade,
           // NOTE: ถ้าคุณมีตาราง AttributeEvaluation แล้ว ควรใช้ค่า FinalAttributeGrade ที่คำนวณไว้
           AttributeGrade = "ดูตารางสรุป", // ใส่ค่าเริ่มต้นไว้ก่อน
       })
       .ToListAsync();

            // 2. สร้าง PdfGrid
            PdfLightTable studentTable = new PdfLightTable();
            DataTable studentDataTable = new DataTable();

            // กำหนดคอลัมน์
            studentDataTable.Columns.Add("ลำดับ");
            studentDataTable.Columns.Add("รหัสนักเรียน");
            studentDataTable.Columns.Add("ชื่อ-สกุล");
            studentDataTable.Columns.Add("คะแนน (เต็ม 100)");
            studentDataTable.Columns.Add("ผลประเมิน\nกิจกรรม"); // เช่น ผ/มผ
                                                                //   studentDataTable.Columns.Add("ผลประเมิน\nคุณลักษณะ"); // เช่น 3/2/1/0
            studentDataTable.Columns.Add("หมายเหตุ");

            // เพิ่มข้อมูลแถว
            int rowCount = 1;
            foreach (var student in studentDetailsForTable)
            {
                studentDataTable.Rows.Add(
                    rowCount++,
                    student.StudentID,
                    student.FullName,
                    student.Score,
                    student.ActivityGrade,
                    ""
                );
            }
            studentTable.DataSource = studentDataTable;

            // 3. กำหนดสไตล์และการจัดวางคอลัมน์
            PdfCellStyle headerStyle = new PdfCellStyle();
            headerStyle.Font = bFont;
            headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            studentTable.Style.HeaderStyle = headerStyle;

            // ** Default Cell Style **
            PdfCellStyle defaultStyle = new PdfCellStyle();
            defaultStyle.Font = tFont; // ใช้ tFont
            defaultStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            studentTable.Style.DefaultStyle = defaultStyle;

            // การตั้งค่า Header อื่นๆ (ตามตัวอย่างที่ใช้งานได้)
            studentTable.Style.ShowHeader = true;
            studentTable.Style.RepeatHeader = true;
            studentTable.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            studentTable.Style.CellPadding = 4; // เพิ่ม Padding ให้สวยงาม

            // 4. กำหนด StringFormat ชิดซ้ายให้คอลัมน์ "ชื่อ-สกุล" (Index 2)
            PdfStringFormat formatLeft = new PdfStringFormat();
            formatLeft.Alignment = PdfTextAlignment.Left;
            formatLeft.LineAlignment = PdfVerticalAlignment.Middle;
            // กำหนดให้คอลัมน์ Index 2 (ชื่อ-สกุล)
            studentTable.Columns[2].StringFormat = formatLeft;

            // 5. ปรับความกว้างคอลัมน์ 
            float totalColWidth = detailPageWidth - 20; // หัก Margin
            studentTable.Columns[0].Width = totalColWidth * 0.08f; // ลำดับ
            studentTable.Columns[1].Width = totalColWidth * 0.15f; // รหัส
            studentTable.Columns[2].Width = totalColWidth * 0.35f; // ชื่อ-สกุล (กว้างสุด)
            studentTable.Columns[3].Width = totalColWidth * 0.12f; // คะแนน
            studentTable.Columns[4].Width = totalColWidth * 0.12f; // ผลกิจกรรม
                                                                   // studentTable.Columns[5].Width = totalColWidth * 0.12f; // ผลคุณลักษณะ
            studentTable.Columns[5].Width = totalColWidth * 0.16f; // หมายเหตุ

            // 6. วาดตาราง
            // *** PdfLightTable ไม่สามารถ Paginate ได้โดยตรงเหมือน PdfGrid ***
            // เราต้องใช้เมธอด Draw ที่คืนค่า LayoutResult เพื่อจัดการการแบ่งหน้า
            RectangleF bounds = new RectangleF(10, detailNextY, totalColWidth, detailGraphics.ClientSize.Height - detailNextY - 20);

            // ใช้ Draw ที่คืนค่า result เพื่อจัดการการแบ่งหน้า (ถ้าจำเป็น)
            PdfLightTableLayoutResult result3 = studentTable.Draw(detailPage, new PointF(0, 80));



            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            stream.Position = 0;
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปการเช็คชื่อรายวิชา" + subject_name + ".pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
        }
    }
}

