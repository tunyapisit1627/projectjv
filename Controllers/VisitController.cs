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
using ImageProcessor;
using ImageProcessor.Imaging;
using ImageProcessor.Imaging.Formats;
using System.Drawing;
using RectangleF = Syncfusion.Drawing.RectangleF;
using PointF = Syncfusion.Drawing.PointF;
using Color = Syncfusion.Drawing.Color;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Syncfusion.Pdf.Parsing;
using SizeF = Syncfusion.Drawing.SizeF;
using Syncfusion.Pdf.Interactive;
using DocumentFormat.OpenXml.Drawing.Charts;
using static System.Net.Mime.MediaTypeNames;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Policy;
using Syncfusion.EJ2.Charts;


// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
//AIzaSyBM1S1d2gYDNXVOxKAdK3gdLnX_d-_0T0s      api google
namespace projectjv.Controllers
{
    public class VisitController : BaseController
    {
        DateTimeFormatInfo usDtfi = new CultureInfo("th-TH", false).DateTimeFormat;
        private readonly ILogger<VisitController> _logger;
        private readonly DotnetCoreDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly Dayof _Dayof = new Dayof();
        //  private readonly string genpdfkey = "Mgo+DSMBPh8sVXJxS0d+X1RPcEBDWHxLflFyVWJZdV5xflRPcDwsT3RfQFljTH9VdEdjWnxedHVRRA==";
        // GET: /<controller>/
        public VisitController(ILogger<VisitController> logger, DotnetCoreDbContext context, IWebHostEnvironment env)
        {
            _logger = logger;
            _context = context;
            _env = env;
        }
        [SessionCheck]
        public IActionResult profilestudentslist()
        {
            IQueryable<student> sql;
            sql = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_staus == "1");
            return View(sql.OrderBy(x => x.s_code).ToList());
        }
        [SessionCheck]
        public IActionResult vehicleUpdate()
        {
            return View();
        }
        [SessionCheck]
        public IActionResult printvisit()
        {
            var sql = _context.visit.Where(x => x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.ss_code == HttpContext.Session.GetString("s_code")).ToList();
            var sqlstu = _context.student.Count(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1");
            var sumvisit = sqlstu - sql.Count;
            string[] a = { sql.Count(x => x.s_floor == "ม.1").ToString(), sql.Count(x => x.s_floor == "ม.2").ToString(), sql.Count(x => x.s_floor == "ม.3").ToString(), sql.Count(x => x.s_floor == "ม.4").ToString(), sql.Count(x => x.s_floor == "ม.5").ToString(), sql.Count(x => x.s_floor == "ม.6").ToString(), sumvisit.ToString() };

            ViewBag.mytags = a;


            var d = sql.GroupBy(x => new { x.lastupdate }).Select(x => new { Count = x.Count(), Month = x.Key.lastupdate.Month }).ToList();
            List<string> list = new List<string>();
            List<string> list1 = new List<string>();
            for (int i = 1; i <= 12; i++)
            {
                int u = 0;
                try
                {
                    /*
                    if (i == 6)
                    {
                        u = 300 * 6;
                    }
                    else
                    {
                        u = 12 * i; //sql.Count(x => x.lastupdate.Month == i);
                    }
                    */
                    //   u= sql.Where(x => x.lastupdate.Month == i).Count();


                    u = d.Count(x => x.Month == i);
                    // u = dd;
                }
                catch
                {
                    u = 0;
                }

                list.Add(Convert.ToString((u * 100) / sqlstu));
                list1.Add(Convert.ToString(((sqlstu - u) * 100) / sqlstu));
            }
            ViewBag.mytagsb = list;
            ViewBag.mytagsc = list1;

            return View();
        }
        [SessionCheck]
        public async Task<IActionResult> visitlist()
        {
            ///จังหวัด
            ///

            ViewBag.Provinces = new SelectList(GetProvinces(), "id", "name_in_thai");
            ViewBag.Districts = new SelectList(GetDistricts1(0), "id", "name_in_thai");
            ViewBag.subDistricts = new SelectList(GetsubDistricts1(0), "id", "name_in_thai");

            var visitdata = await _context.visit.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.ss_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            string markers = "[";
            ViewBag.datavisit = visitdata;
            IQueryable<student> sql;
            sql = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_staus == "1");

            foreach (var i in visitdata)
            {
                // var datastu=
                if (i.Lat != null && i.Lat != "" && i.Lat != "-")
                {
                    markers += "{";

                    markers += string.Format("'title': '{0}',", i.titleId + i.s_fname + " " + i.s_lname);
                    markers += string.Format("'lat': '{0}',", i.Lat);
                    markers += string.Format("'lng': '{0}',", i.lLong);
                    markers += string.Format("'description': '{0}'", i.s_tel);


                    markers += "},";
                }

            }
            markers += "];";
            ViewBag.Markers = markers;
            ViewBag.student = sql.OrderBy(x => x.s_code).ToList();

            ViewBag.approvevisit = _context.approvevisit.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToList();


            return View(sql.OrderBy(x => x.s_code).ToList());
        }
        [SessionCheck]
        public IActionResult vehicleList()
        {
            var data = _context.vehicle.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.ss_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == (int)HttpContext.Session.GetInt32("term")).ToList();
            ViewBag.datavisit = data;
            IQueryable<student> sql;
            sql = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_staus == "1");
            return View(sql.OrderBy(x => x.s_code).ToList());
        }
        [SessionCheck]
        public IActionResult vehicleListAll()
        {
            var data = _context.vehicle.Where(x => x.ss_code == HttpContext.Session.GetString("s_code")).Include(x => x.Typevehicle).ToList();
            ViewBag.datavisit = data;
            IQueryable<student> sql;
            sql = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1");
            return View(sql.OrderBy(x => x.s_code).ToList());
        }
        [SessionCheck]
        public IActionResult vehicleAlllist(string typevehicleid, string txtname)
        {
            ViewBag.levelData = new SelectList(_context.typevehicle.Where(x => x.ss_code == HttpContext.Session.GetString("s_code")).ToList(), "Id", "name");
            ViewBag.currentTypelevel = typevehicleid;
            ViewBag.txtname = txtname;
            IQueryable<vehicle> sql;
            sql = _context.vehicle.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.tabien.Contains(txtname)).Include(x => x.Student);
            if (typevehicleid != null)
            {
                sql = sql.Where(x => x.typevehicleid == Convert.ToInt32(typevehicleid));
            }
            return View(sql.OrderBy(x => x.s_code).ToList());
        }
        [SessionCheck]
        public IActionResult vehicleAdd(string id)
        {
            string level = "";
            ViewBag.levelData = new SelectList(_context.typevehicle.Where(x => x.ss_code == HttpContext.Session.GetString("s_code")).ToList(), "Id", "name");
            ViewBag.currentTypelevel = level;

            IQueryable<student> sql;
            sql = _context.student.Where(x => x.s_code == id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_staus == "1");
            ViewBag.student = sql.ToList();
            var sqldata = _context.vehicle.Where(x => x.s_code == id && x.ss_code == HttpContext.Session.GetString("s_code")).ToList();
            if (sqldata.Count == 0)
            {
                return View();
            }
            else
            {

                return View(_context.vehicle.Find(sqldata[0].Id));

            }
        }
        [SessionCheck]
        public IActionResult visitadd(string id)
        {
            ViewBag.Provinces = new SelectList(GetProvinces(), "id", "name_in_thai");
            ViewBag.Districts = new SelectList(GetDistricts1(0), "id", "name_in_thai");
            ViewBag.subDistricts = new SelectList(GetsubDistricts1(0), "id", "name_in_thai");
            IQueryable<student> sql;
            sql = _context.student.Where(x => x.s_code == id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_staus == "1");
            ViewBag.student = sql.ToList();

            ///checkbox
            ///
            CheckboxList cbm = new CheckboxList
            {
                Checkboxs = ChkMRole()
            };
            ViewBag.cbm = cbm;
            var sqldata = _context.visit.Where(x => x.s_code == id && x.ss_code == HttpContext.Session.GetString("s_code")).ToList();
            if (sqldata.Count == 0)
            {
                return View();
            }
            else
            {
                int aa = Convert.ToInt32(sqldata[0].s_province);
                int bb = Convert.ToInt32(sqldata[0].s_prefecture);
                ViewBag.Districts = new SelectList(GetDistricts1(aa), "id", "name_in_thai");
                ViewBag.subDistricts = new SelectList(GetsubDistricts1(bb), "id", "name_in_thai");
                return View(_context.visit.Find(sqldata[0].Id));

            }


        }
        [SessionCheck]
        public IActionResult sdqList()
        {
            var studentIds = _context.student
    .Where(x => x.studentcol == HttpContext.Session.GetString("s_code") &&
                x.s_floor == HttpContext.Session.GetString("s_floor") &&
                x.room_id == HttpContext.Session.GetInt32("room_id") &&
                x.s_staus == "1")
    .Select(x => x.s_code)
    .ToList();
            var data = _context.sdq
    .Where(x => studentIds.Contains(x.s_code) &&
                x.s_floor == HttpContext.Session.GetString("s_floor") &&
                x.room_id == HttpContext.Session.GetInt32("room_id") &&
                x.ss_code == HttpContext.Session.GetString("s_code") &&
                x.year == HttpContext.Session.GetString("year") &&
                x.term == (int)HttpContext.Session.GetInt32("term"))
    .ToList();
            ViewBag.datavisit = data;
            var dataeq = _context.eq
               .Where(x => studentIds.Contains(x.s_code) &&
                x.s_floor == HttpContext.Session.GetString("s_floor") &&
                x.room_id == HttpContext.Session.GetInt32("room_id") &&
                x.ss_code == HttpContext.Session.GetString("s_code") &&
                x.year == HttpContext.Session.GetString("year") &&
                x.term == (int)HttpContext.Session.GetInt32("term"))
    .ToList();
            ViewBag.dataeq = dataeq;
            ViewBag.approvesdqeq = _context.approvesdqeq.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == (int)HttpContext.Session.GetInt32("term")).ToList();
            IQueryable<student> sql;
            sql = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_staus == "1");
            return View(sql.OrderBy(x => x.s_code).ToList());
        }
        [SessionCheck]
        public IActionResult sdqAdd(string id, string type)
        {
            ViewBag.type = type;
            if (type == "1")
            {
                ViewBag.typename = "นักเรียน";
            }
            else if (type == "2")
            {
                ViewBag.typename = "ผู้ปกครอง";
            }
            else if (type == "3")
            {
                ViewBag.typename = "ครู";
            }

            IQueryable<student> sql;
            sql = _context.student.Where(x => x.s_code == id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_staus == "1");
            ViewBag.student = sql.ToList();
            var sqldata = _context.sdq.Where(x => x.s_code == id && x.ss_code == HttpContext.Session.GetString("s_code") && x.type == type).ToList();
            if (sqldata.Count == 0)
            {
                ViewBag.status = "add";
                return View();

            }
            else
            {
                ViewBag.status = "update";
                return View(_context.sdq.Find(sqldata[0].Id));

            }
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> sdqAdd([Bind("s_code", "s_floor", "room_id", "titleId", "s_fname", "s_lname", "s_floor", "room_id", "type", "c1", "c2", "c3", "c4", "c5", "c6", "c7", "c8", "c9", "c10", "c11", "c12", "c13", "c14", "c15", "c16", "c17", "c18", "c19", "c20", "c21", "c22", "c23", "c24", "c25", "d", "d1", "d2", "d3", "d4", "d5", "d6", "d7")] sdq data)
        {
            if (!ModelState.IsValid)
            {
                if (data.type == "1" || data.type == "2" || data.type == "3")
                {
                    data.ss_code = HttpContext.Session.GetString("s_code");
                    data.year = HttpContext.Session.GetString("year");
                    data.term = (int)HttpContext.Session.GetInt32("term");
                    data.status = "1";
                    data.lastupdate = DateTime.Now;
                    data.u_id = (int)HttpContext.Session.GetInt32("u_code");
                    if (data.d == "ไม่มีปัญหา")
                    {
                        data.d1 = "";
                        data.d2 = "";
                        data.d3 = "";
                        data.d4 = "";
                        data.d5 = "";
                        data.d6 = "";
                        data.d7 = "";
                    }
                    var sdqdata = await _context.sdq.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == data.s_code && x.year == HttpContext.Session.GetString("year") && x.type == data.type).AsNoTracking().FirstOrDefaultAsync();
                    await _context.Database.BeginTransactionAsync();
                    if (sdqdata == null)
                    {
                        await _context.AddAsync(data);
                        await _context.SaveChangesAsync();
                        await _context.Database.CommitTransactionAsync();
                        Notify("บันทึกข้อมูลเรียบร้อยแล้ว", "บันทึก", notificationType: NotificationType.success);
                    }
                    else
                    {
                        data.Id = (int)sdqdata.Id;
                        _context.ChangeTracker.AutoDetectChangesEnabled = false;
                        _context.Entry(data).State = EntityState.Modified;
                        // _context.sdq.Update(data);
                        await _context.SaveChangesAsync();
                        await _context.Database.CommitTransactionAsync();
                        Notify("แก้ไขข้อมูลเรียบร้อยแล้ว", "แก้ไข", notificationType: NotificationType.success);
                    }
                }
            }

            string url = "";
            string con = "";
            if (HttpContext.Session.GetInt32("g_code") == 5)
            {
                con = "Home";
                url = "Index";
            }
            else
            {
                con = "Visit";
                url = "sdqList";
            }
            return RedirectToAction(url, con);
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> EqAdd([Bind("s_code", "s_floor", "room_id", "titleId", "s_fname", "s_lname", "s_floor", "room_id","a1", "a2", "a3", "a4", "a5", "a6", "a7", "a8", "a9", "a10", "a11"
            , "a12", "a13", "a14", "a15", "a16", "a17", "a18", "a19", "a20", "a21", "a22", "a23", "a24", "a25", "a26", "a27", "a28", "a29", "a30", "a31", "a32", "a33", "a34", "a35"
            , "a36", "a37", "a38", "a39", "a40", "a41", "a42", "a43", "a44", "a45", "a46", "a47", "a48", "a49", "a50", "a51", "a52")] Eq data)
        {
            if (!ModelState.IsValid)
            {
                int e = 1;
                if (data.a1 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 1 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a2 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 2 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a3 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 3 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a4 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 4 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a5 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 5 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a6 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 6 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a7 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 7 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a8 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 8 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a9 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 9 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a10 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 10 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a11 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 11 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a12 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 12 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a13 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ " + 13 + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a14 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 14 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a15 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 15 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a16 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 16 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a17 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 17 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a18 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 18 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a19 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 19 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a20 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 20 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a21 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 21 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a22 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 22 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a23 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 23 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a24 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 24 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a25 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 25 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a26 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 26 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a27 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 27 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a28 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 28 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a29 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 29 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a30 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 30 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a31 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 31 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a32 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 32 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a33 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 33 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a34 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 34 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a35 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 35 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a36 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 36 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a37 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 37 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a38 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 38 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a39 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 39 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a40 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 40 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a41 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 41 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a42 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 42 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a43 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 43 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a44 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 44 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a45 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 45 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a46 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 46 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a47 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 47 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a48 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 48 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a49 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 49 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a50 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 50 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a51 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 51 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }
                if (data.a52 == 0) { Notify("กรุณาใส่ข้อมูลในข้อ 52 ก่อน", "ตรวจสอบ", notificationType: NotificationType.error); goto exit; }


                ///คำนวณ
                ///
                data.a1_6 = data.a1 + data.a2 + data.a3 + data.a4 + data.a5 + data.a6;
                data.a7_12 = data.a7 + data.a8 + data.a9 + data.a10 + data.a11 + data.a12;
                data.a13_18 = data.a13 + data.a14 + data.a15 + data.a16 + data.a17 + data.a18;
                data.a19_24 = data.a19 + data.a20 + data.a21 + data.a22 + data.a23 + data.a24;
                data.a25_30 = data.a25 + data.a26 + data.a27 + data.a28 + data.a29 + data.a30;
                data.a31_36 = data.a31 + data.a32 + data.a33 + data.a34 + data.a35 + data.a36;
                data.a37_40 = data.a37 + data.a38 + data.a39 + data.a40;
                data.a41_46 = data.a41 + data.a42 + data.a43 + data.a44 + data.a45 + data.a46;
                data.a47_52 = data.a47 + data.a48 + data.a49 + data.a50 + data.a51 + data.a52;
                data.status = "1";
                data.year = HttpContext.Session.GetString("year");
                data.term = HttpContext.Session.GetInt32("term");
                data.ss_code = HttpContext.Session.GetString("s_code");

                var sqldata = await _context.eq.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_code == data.s_code).AsNoTracking().FirstOrDefaultAsync();
                await _context.Database.BeginTransactionAsync();
                if (sqldata == null)
                {
                    data.u_code = (int)HttpContext.Session.GetInt32("u_code");
                    data.u_update = (int)HttpContext.Session.GetInt32("u_code");
                    data.lastupdate = DateTime.Now;
                    await _context.AddAsync(data);
                    await _context.SaveChangesAsync();
                    await _context.Database.CommitTransactionAsync();
                    Notify("บันทึกข้อมูลเรียบร้อยแล้ว", "บันทึก", notificationType: NotificationType.success);

                }
                else
                {
                    data.u_update = (int)HttpContext.Session.GetInt32("u_code");
                    data.lastupdate = DateTime.Now;
                    data.Id = (int)sqldata.Id;
                    _context.ChangeTracker.AutoDetectChangesEnabled = false;
                    _context.Entry(data).State = EntityState.Modified;
                    // _context.sdq.Update(data);
                    await _context.SaveChangesAsync();
                    await _context.Database.CommitTransactionAsync();
                    Notify("แก้ไขข้อมูลเรียบร้อยแล้ว", "แก้ไข", notificationType: NotificationType.success);
                }
            }
            string url = "";
            string con = "";
            if (HttpContext.Session.GetInt32("g_code") == 5)
            {
                con = "Home";
                url = "Index";
            }
            else
            {
                con = "Visit";
                url = "sdqList";
            }
            return RedirectToAction(url, con);
        exit:;
            ViewBag.student = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == data.s_code).FirstOrDefaultAsync();
            return View("frmeq", data);

        }
        [SessionCheck]
        public List<districts> GetDistricts1(int id)
        {
            List<districts> districts = _context.districts.Where(s => s.province_id == id).ToList();
            return districts;
        }
        public List<subdistricts> GetsubDistricts1(int id)
        {
            List<subdistricts> subdistricts = _context.subdistricts.Where(s => s.district_id == id).ToList();
            return subdistricts;
        }
        [NonAction]
        public List<CheckboxList_model> ChkMRole()

        {
            List<CheckboxList_model> chkRole = new List<CheckboxList_model>(){

            new CheckboxList_model{ Text="ร่างกายสมบูรณ์แข็งแรง", Value = 1 ,Selected=false},
            new CheckboxList_model{ Text="มีโรคประจำตัว", Value = 2 ,Selected=false},
            new CheckboxList_model{ Text="มีภาวะทุพโภชนาการ", Value = 3 ,Selected=false},
            new CheckboxList_model{ Text="ป่วยเป็นโรคร้ายแรง/เรื้อรัง", Value = 4 ,Selected=false},
            new CheckboxList_model{ Text="สมรรถภาพทางร่างกายต่ำ", Value = 5 ,Selected=false},
            new CheckboxList_model{ Text="มีความบกพร่องทางการเรียนรู้", Value = 6 ,Selected=false }

        };
            return chkRole;
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> visitadd(IFormFile postedFiles1, IFormFile postedFiles2, IFormFile postedFiles3, [Bind("s_code", "Idcard", "s_floor", "room_id", "titleId", "s_fname", "s_lname", "s_tel", "nickname", "birthday", "ethnicity", "nationality", "religion", "blood", "fathername", "fatheridcard", "fatheroccupation", "fatherincome", "fatherqualification", "mothername", "motheridcard", "motheroccupation", "motherincome", "motherqualification", "parentname", "parentidcard", "parenttel", "parentrelationship", "parentoccupation", "parentoccupationtext", "parentqualification", "parentalstatus", "parentaltext", "housenumber", "Moo", "village", "road", "alley", "s_province", "s_prefecture", "s_district", "s_zipcode", "distance", "timedistance", "pricetypetravel", "environment", "housework", "academic", "impressed", "talent1", "talent", "help", "informationname", "mapname", "mapnikename", "mapstutel", "mapparentname", "mapparentnikename", "mapparenttel", "maprelationship", "Lat", "lLong", "capital", "capitalprice", "capitaltxt", "housestyle", "housestyletxt", "intimate", "intimatetxt", "live", "livetxt", "nurture", "intimatetxt", "residenceof", "sparetime", "sparetimetxt", "support", "supporttxt", "travelstyle", "travelstyletxt", "talenttxt")] visit data)
        {
            if (!ModelState.IsValid)
            {
                int maxWidth = 1024;
                int maxHeight = 768;
                var newHeight = 0;
                var newWidth = 0;
                //data.birthday= Convert.ToDateTime(DateTime.Now, usDtfi);
                string selected = Request.Form["chkPicture"].ToString();
                //  string[] selectedList = selected.Split(',');
                data.health = selected;
                data.ss_code = HttpContext.Session.GetString("s_code");
                data.year = HttpContext.Session.GetString("year");
                data.term = HttpContext.Session.GetInt32("term");
                data.status = "1";
                data.lastupdate = DateTime.Now;
                data.u_id = (int)HttpContext.Session.GetInt32("u_code");
                ///เช็คอื่นๆ
                ///
                if (data.parentalstatus == "อื่นๆ")
                {
                    data.parentaltext = "";
                }
                string selectedparent = Request.Form["parentcheck"].ToString();
                string[] selectedList = selectedparent.Split(',');
                data.parentcheck = Convert.ToBoolean(selectedList[0]);
                if (data.parentcheck == true)
                {
                    data.parentname = "";
                    data.parentidcard = "";
                    data.parenttel = "";
                    data.parentrelationship = "";
                    data.parentoccupation = "";
                    data.parentqualification = "";
                }

                // student student = new student();
                /*  var student = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == data.s_code).AsNoTracking().FirstOrDefaultAsync();
                  student.s_parent = data.parentname;
                  student.s_relevant = data.parentrelationship;
                  student.s_telparent = data.parenttel;
                  student.s_tel = data.s_tel;
                  _context.Update(student);*/

                ///update students
                ///

                await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == data.s_code)
                    .ExecuteUpdateAsync(x => x.SetProperty(x => x.s_parent, data.parentname)
                    .SetProperty(x => x.s_relevant, data.parentrelationship)
                    .SetProperty(x => x.s_telparent, data.parenttel)
                    .SetProperty(x => x.s_tel, data.s_tel)
                    );


                var visitdata = await _context.visit.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == data.s_code).AsNoTracking().FirstOrDefaultAsync();
                if (visitdata == null)
                {
                    try
                    {
                        await _context.Database.BeginTransactionAsync();
                        string wwwPath = this._env.WebRootPath;
                        string contentPath = this._env.ContentRootPath;
                        string path = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/visit/" + HttpContext.Session.GetString("s_code"));

                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }


                        ///รูปในบ้าน
                        ///
                        if (postedFiles1 != null)
                        {
                            if (postedFiles1.Length > 5 * 1024 * 1024) // 5MB
                            {
                                Notify("ไฟล์รูปภาพเกินขนาดที่กำหนด (ไม่เกิน 5MB)", "ข้อผิดพลาด", NotificationType.warning);
                                return View(data); // กลับไปแสดงผล
                            }
                            string imgname1 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "-1.jpg";
                            data.PhotoUrl1 = imgname1;
                            using var image1 = SixLabors.ImageSharp.Image.Load(postedFiles1.OpenReadStream());
                            if (image1.Width > 1200)
                            {
                                var ratio = (double)image1.Width / (double)image1.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image1.Height > image1.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image1.Mutate(x => x.Resize(newWidth, newHeight));
                            }
                            image1.Save(System.IO.Path.Combine(path, imgname1));
                        }
                        else
                        {
                            data.PhotoUrl1 = "";
                        }
                        ///รูปนอกบ้าน
                        ///
                        if (postedFiles2 != null)
                        {
                            if (postedFiles2.Length > 5 * 1024 * 1024) // 5MB
                            {
                                Notify("ไฟล์รูปภาพเกินขนาดที่กำหนด (ไม่เกิน 5MB)", "ข้อผิดพลาด", NotificationType.warning);
                                return View(data); // กลับไปแสดงผล
                            }
                            string imgname2 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "-2.jpg";
                            data.PhotoUrl2 = imgname2;
                            using var image2 = SixLabors.ImageSharp.Image.Load(postedFiles2.OpenReadStream());
                            if (image2.Width > 1200)
                            {
                                var ratio = (double)image2.Width / (double)image2.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image2.Height > image2.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image2.Mutate(x => x.Resize(newWidth, newHeight));
                            }
                            image2.Save(System.IO.Path.Combine(path, imgname2));
                        }
                        else
                        {
                            data.PhotoUrl2 = "";
                        }
                        ///รูปอื่นๆ
                        ///
                        if (postedFiles3 != null)
                        {
                            if (postedFiles3.Length > 5 * 1024 * 1024) // 5MB
                            {
                                Notify("ไฟล์รูปภาพเกินขนาดที่กำหนด (ไม่เกิน 5MB)", "ข้อผิดพลาด", NotificationType.warning);
                                return View(data); // กลับไปแสดงผล
                            }
                            string imgname3 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "-3.jpg";
                            data.PhotoUrl3 = imgname3;
                            using var image3 = SixLabors.ImageSharp.Image.Load(postedFiles3.OpenReadStream());
                            if (image3.Width > 1200)
                            {
                                var ratio = (double)image3.Width / (double)image3.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image3.Height > image3.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image3.Mutate(x => x.Resize(newWidth, newHeight));
                            }
                            image3.Save(System.IO.Path.Combine(path, imgname3));
                        }
                        else
                        {
                            data.PhotoUrl3 = "";
                        }

                        await _context.AddAsync(data);

                    }
                    catch (Exception ex)
                    {
                        string pathdel1 = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/visit", data.PhotoUrl1);
                        string pathdel2 = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/visit", data.PhotoUrl2);
                        string pathdel3 = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/visit", data.PhotoUrl3);
                        System.IO.File.Delete(pathdel1);//ลบ
                        System.IO.File.Delete(pathdel2);//ลบ
                        System.IO.File.Delete(pathdel3);//ลบ
                                                        // 
                        Notify("เกิดข้อผิดพลาดในการบันทึกข้อมูล " + ex.ToString(), "ตรวจสอบ", notificationType: NotificationType.error);
                    }


                    await _context.SaveChangesAsync();
                    await _context.Database.CommitTransactionAsync();
                    Notify("บันทึกข้อมูลเรียบร้อยแล้ว", "บันทึก", notificationType: NotificationType.success);
                }
                else
                {
                    try
                    {
                        data.Id = (int)visitdata.Id;
                        //  await _context.Database.BeginTransactionAsync();
                        string wwwPath = this._env.WebRootPath;
                        string contentPath = this._env.ContentRootPath;
                        string path = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/visit/" + HttpContext.Session.GetString("s_code"));
                        string imgname1 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "-1.jpg";
                        string imgname2 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "-2.jpg";
                        string imgname3 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "-3.jpg";

                        ///รูปในบ้าน
                        ///

                        data.PhotoUrl1 = imgname1;
                        data.PhotoUrl2 = imgname2;
                        data.PhotoUrl3 = imgname3;

                        if (postedFiles1 != null)
                        {
                            using var image1 = SixLabors.ImageSharp.Image.Load(postedFiles1.OpenReadStream());
                            if (image1.Width > 1200)
                            {
                                var ratio = (double)image1.Width / (double)image1.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image1.Height > image1.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image1.Mutate(x => x.Resize(newWidth, newHeight));
                            }
                            image1.Save(System.IO.Path.Combine(path, imgname1));
                        }
                        if (postedFiles2 != null)
                        {
                            ///รูปนอกบ้าน
                            ///
                            using var image2 = SixLabors.ImageSharp.Image.Load(postedFiles2.OpenReadStream());
                            if (image2.Width > 1200)
                            {
                                var ratio = (double)image2.Width / (double)image2.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image2.Height > image2.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image2.Mutate(x => x.Resize(newWidth, newHeight));
                            }
                            image2.Save(System.IO.Path.Combine(path, imgname2));
                        }
                        if (postedFiles3 != null)
                        {
                            ///รูปอื่นๆ
                            ///
                            using var image3 = SixLabors.ImageSharp.Image.Load(postedFiles3.OpenReadStream());
                            if (image3.Width > 1200)
                            {
                                var ratio = (double)image3.Width / (double)image3.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image3.Height > image3.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image3.Mutate(x => x.Resize(newWidth, newHeight));
                            }
                            image3.Save(System.IO.Path.Combine(path, imgname3));
                        }
                        _context.ChangeTracker.AutoDetectChangesEnabled = false;
                        _context.Entry(data).State = EntityState.Modified;
                        //  _context.visit.Update(data);
                        await _context.SaveChangesAsync();
                        //  await _context.Database.CommitTransactionAsync();
                        Notify("แก้ไขข้อมูลเรียบร้อยแล้ว", "แก้ไข", notificationType: NotificationType.success);
                    }
                    catch (Exception ex)
                    {
                        Notify("เกิดข้อผิดพลาดในการบันทึกข้อมูล " + ex.ToString(), "ตรวจสอบ", notificationType: NotificationType.error);
                    }

                }
            }
            string url = "";
            string con = "";
            if (HttpContext.Session.GetInt32("g_code") == 5)
            {
                con = "Home";
                url = "Index";
            }
            else
            {
                con = "Visit";
                url = "visitlist";
            }
            return RedirectToAction(url, con);
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> vehicleAdd(IFormFile postedFiles1, IFormFile postedFiles2, [Bind("s_code", "s_floor", "room_id", "typevehicleid", "tabien")] vehicle data)
        {
            if (!ModelState.IsValid)
            {
                int maxWidth = 1024;
                int maxHeight = 768;
                var newHeight = 0;
                var newWidth = 0;

                data.ss_code = HttpContext.Session.GetString("s_code");
                data.year = HttpContext.Session.GetString("year");
                data.term = (int)HttpContext.Session.GetInt32("term");
                data.status = "1";
                data.details = "-";
                data.lastupdate = DateTime.Now;
                data.u_id = (int)HttpContext.Session.GetInt32("u_code");

                var visitdata = await _context.vehicle.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == data.s_code).AsNoTracking().FirstOrDefaultAsync();
                if (visitdata == null)
                {
                    try
                    {
                        await _context.Database.BeginTransactionAsync();
                        string wwwPath = this._env.WebRootPath;
                        string contentPath = this._env.ContentRootPath;
                        string path = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/vehicle/" + HttpContext.Session.GetString("s_code"));

                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }

                        ///รูปในบ้าน
                        ///
                        if (postedFiles1 != null)
                        {
                            string imgname1 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "vehicle-1.jpg";
                            data.PhotoUrl1 = imgname1;
                            using var image1 = SixLabors.ImageSharp.Image.Load(postedFiles1.OpenReadStream());
                            if (image1.Width > 1200)
                            {
                                var ratio = (double)image1.Width / (double)image1.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image1.Height > image1.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image1.Mutate(x => x.Resize(newWidth, maxHeight));
                            }
                            image1.Save(System.IO.Path.Combine(path, imgname1));
                        }
                        else
                        {
                            data.PhotoUrl1 = "";
                        }
                        ///รูปนอกบ้าน
                        ///
                        if (postedFiles2 != null)
                        {
                            string imgname2 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "vehicle-2.jpg";
                            data.PhotoUrl2 = imgname2;
                            using var image2 = SixLabors.ImageSharp.Image.Load(postedFiles2.OpenReadStream());
                            if (image2.Width > 1200)
                            {
                                var ratio = (double)image2.Width / (double)image2.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image2.Height > image2.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image2.Mutate(x => x.Resize(newWidth, newHeight));
                            }
                            image2.Save(System.IO.Path.Combine(path, imgname2));
                        }
                        else
                        {
                            data.PhotoUrl2 = "";
                        }

                        await _context.AddAsync(data);

                    }
                    catch (Exception ex)
                    {
                        string pathdel1 = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/vehicle", data.PhotoUrl1);
                        string pathdel2 = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/vehicle", data.PhotoUrl2);
                        System.IO.File.Delete(pathdel1);//ลบ
                        System.IO.File.Delete(pathdel2);//ลบ
                                                        // 
                        Notify("เกิดข้อผิดพลาดในการบันทึกข้อมูล " + ex.ToString(), "ตรวจสอบ", notificationType: NotificationType.error);
                    }


                    await _context.SaveChangesAsync();
                    await _context.Database.CommitTransactionAsync();
                    Notify("บันทึกข้อมูลเรียบร้อยแล้ว", "บันทึก", notificationType: NotificationType.success);
                }
                else
                {
                    try
                    {
                        data.Id = (int)visitdata.Id;
                        //  await _context.Database.BeginTransactionAsync();
                        string wwwPath = this._env.WebRootPath;
                        string contentPath = this._env.ContentRootPath;
                        string path = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/vehicle/" + HttpContext.Session.GetString("s_code"));
                        string imgname1 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "vehicle-1.jpg";
                        string imgname2 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "vehicle-2.jpg";

                        ///รูปในบ้าน
                        ///

                        data.PhotoUrl1 = imgname1;
                        data.PhotoUrl2 = imgname2;

                        if (postedFiles1 != null)
                        {
                            using var image1 = SixLabors.ImageSharp.Image.Load(postedFiles1.OpenReadStream());
                            if (image1.Width > 1200)
                            {
                                var ratio = (double)image1.Width / (double)image1.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image1.Height > image1.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image1.Mutate(x => x.Resize(newWidth, maxHeight));
                            }
                            image1.Save(System.IO.Path.Combine(path, imgname1));
                        }
                        if (postedFiles2 != null)
                        {
                            ///รูปนอกบ้าน
                            ///
                            using var image2 = SixLabors.ImageSharp.Image.Load(postedFiles2.OpenReadStream());
                            if (image2.Width > 1200)
                            {
                                var ratio = (double)image2.Width / (double)image2.Height;
                                var ratioImg = (double)maxWidth / (double)maxHeight;
                                if (image2.Height > image2.Width)
                                {
                                    newHeight = maxHeight;
                                    newWidth = (int)(ratio * newHeight);
                                }
                                else
                                {
                                    newWidth = maxWidth;
                                    newHeight = (int)(newWidth / ratio);
                                }
                                image2.Mutate(x => x.Resize(newWidth, newHeight));
                            }
                            image2.Save(System.IO.Path.Combine(path, imgname2));
                        }
                        _context.ChangeTracker.AutoDetectChangesEnabled = false;
                        _context.Entry(data).State = EntityState.Modified;
                        //  _context.visit.Update(data);
                        await _context.SaveChangesAsync();
                        //  await _context.Database.CommitTransactionAsync();
                        Notify("แก้ไขข้อมูลเรียบร้อยแล้ว", "แก้ไข", notificationType: NotificationType.success);
                    }
                    catch (Exception ex)
                    {
                        Notify("เกิดข้อผิดพลาดในการบันทึกข้อมูล " + ex.ToString(), "ตรวจสอบ", notificationType: NotificationType.error);
                    }

                }
            }
            string url = "";
            string con = "";
            if (HttpContext.Session.GetInt32("g_code") == 5)
            {
                con = "Home";
                url = "Index";
            }
            else
            {
                con = "Visit";
                url = "vehicleList";
            }
            return RedirectToAction(url, con);
        }
        public List<provinces> GetProvinces()
        {
            List<provinces> provinces = _context.provinces.ToList();
            return provinces;
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> printvisit3(string datepickerstart, string datepickerend)
        {
            //    Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            PdfDocument document = new PdfDocument();
            string pathpdf = _env.WebRootPath + "/Uploads/t1.pdf";
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";



            Stream fontStreampdf = new FileStream(System.IO.Path.Combine(pathpdf), FileMode.Open, FileAccess.Read);
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 14, PdfFontStyle.Regular);

            //Add the section.

            PdfLoadedDocument doc = new PdfLoadedDocument(fontStreampdf);
            document.Append(doc);
            PdfSection section = document.Sections.Add();
            //Add pages to the section.
            PdfPage page = section.Pages.Add();
            PdfGraphics pdfGraphics = page.Graphics;
            pdfGraphics.DrawString("1", tFont, PdfBrushes.Black, new PointF(280, 0));

            PdfPage page2 = section.Pages.Add();
            //Create a header and draw the image.
            RectangleF bounds = new RectangleF(0, 0, document.Pages[0].GetClientSize().Width, 50);
            PdfSectionTemplate template = new PdfSectionTemplate();
            template.ApplyDocumentTopTemplate = true;
            //Create a page template.
            string pathpic11 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream11 = new FileStream(pathpic11, FileMode.Open, FileAccess.Read);
            PdfBitmap image = new PdfBitmap(imageStream11);
            PdfPageTemplateElement header = new PdfPageTemplateElement(bounds);
            // PdfImage image = new PdfBitmap(@"Input.jpg");
            //Draw the image in the header.
            header.Graphics.DrawImage(image, bounds);
            template.Top = header;
            //Add the header at the top of the section

            // section.Template = template;
            //Save the document.
            //this.AddDocumentFooter(document, "@Copyright 2022");
            MemoryStream stream = new MemoryStream();

            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "รายงานการเยี่ยมบ้าน.pdf";
            fileStreamResult.FileDownloadName = namepdf;
            document.Close(true);
            return fileStreamResult;
            return View();
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> printvisit(string datepickerstart1, string cb1)
        {
            //  Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            int w = 65;
            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Provinces).Include(x => x.Districts).Include(x => x.Subdistricts).FirstOrDefaultAsync();
            var studata = await _context.visit.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.year == datepickerstart1).OrderBy(x => x.s_code).Include(x => x.Student).Include(x => x.Provinces).Include(x => x.Districts).Include(x => x.Subdistricts).ToListAsync();
            var sqlacc = await _context.account.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToListAsync();
            var sqlstu = await _context.student.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
            var sqlsubdistricts = await _context.subdistricts.ToListAsync();
            var sqlprovinces = await _context.provinces.ToListAsync();
            int accsum = sqlstu.Count();
            decimal visitsum = studata.Count();

            if (datepickerstart1 == null)
            {
                Notify("กรุณาเลือกปีการศึกษาก่อน", notificationType: NotificationType.error);
                return View();
            }
            else
            {
                if (studata.Count(x => x.year == datepickerstart1) == 0)
                {
                    Notify("ไม่พบข้อมูลการเยี่ยมบ้านปีการศึกษา " + datepickerstart1, notificationType: NotificationType.error);
                    ViewBag.datetimesatrt1 = datepickerstart1;
                    return View();
                }

            }

            //ตราครุต
            string pathpic11 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream11 = new FileStream(pathpic11, FileMode.Open, FileAccess.Read);
            PdfBitmap image11 = new PdfBitmap(imageStream11);

            string pathpic1 = _env.WebRootPath + "/Uploads/logo/" + sqldatasetting.PhotoUrl;
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //ตั้งค่ากระดาษ
            PdfDocument document = new PdfDocument();
            document.PageSettings.Size = PdfPageSize.A4;



            // PdfPageSettings setting = new PdfPageSettings(new SizeF(900,400), PdfPageOrientation.Landscape, 20f, 50f, 20f, 50f);
            // document.PageSettings = setting;



            string pathpdf = _env.WebRootPath + "/Uploads/t1.pdf";
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";



            Stream fontStreampdf = new FileStream(System.IO.Path.Combine(pathpdf), FileMode.Open, FileAccess.Read);
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 14, PdfFontStyle.Regular);

            int xx = 10;

            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 200;
            int ww3 = 250;
            PdfPage page1 = document.Pages.Add(); PdfPage page2 = document.Pages.Add(); PdfPage page3 = document.Pages.Add(); PdfPage page4 = document.Pages.Add();
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            //หน้าปก
            PdfGraphics graphics1 = page1.Graphics;
            graphics1.DrawImage(image1, new RectangleF(w + 170, 0, 60, 70));
            graphics1.DrawString("รายงานผลการเยี่ยมบ้านนักเรียน", BFont, PdfBrushes.Black, new RectangleF(xx, 70, ww1, hh1), format1);
            graphics1.DrawString("ปีการศึกษา " + sqldatasetting.s_year, BFont, PdfBrushes.Black, new RectangleF(xx, 90, ww1, hh1), format1);
            graphics1.DrawString("ชั้นมัธยมศึกษาปีที่ " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, BFont, PdfBrushes.Black, new RectangleF(xx, 110, ww1, hh1), format1);
            graphics1.DrawString("โดย", BFont, PdfBrushes.Black, new RectangleF(xx, 230, ww1, hh1), format1);


            int w1 = 30;
            int x = 170;
            int y = 250;
            int z = 0;
            string nameacc = "";
            foreach (var acc in sqlacc)
            {
                if (z > 0)
                {
                    nameacc += " และ ";
                }
                nameacc += acc.Fullname;

                //graphics1.DrawString(acc.Fullname, BFont, PdfBrushes.Black, new PointF(x + 40, y += 20));
                graphics1.DrawString(acc.Fullname, BFont, PdfBrushes.Black, new RectangleF(xx, y += 20, ww1, hh1), format1);
                graphics1.DrawString("ครูที่ปรึกษา", BFont, PdfBrushes.Black, new RectangleF(xx, y += 20, ww1, hh1), format1);

                z += 1;
            }
            graphics1.DrawString("งานระบบดูแลช่วยเหลือนักเรียน", BFont, PdfBrushes.Black, new RectangleF(xx, 670, ww1, hh1), format1);
            graphics1.DrawString(sqldatasetting.s_name, BFont, PdfBrushes.Black, new RectangleF(xx, 690, ww1, hh1), format1);
            graphics1.DrawString(sqldatasetting.Affiliation, BFont, PdfBrushes.Black, new RectangleF(xx, 710, ww1, hh1), format1);


            ///คำนำ
            ///
            // PdfPage page2 = pa.Add();

            int x2 = 0;
            //หน้าที่ 2 บันทึกข้อความ
            PdfGraphics graphics2 = page2.Graphics;
            graphics2.DrawImage(image11, new RectangleF(w1, 0, 60, 60));
            //Draw the text
            graphics2.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics2.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w1, 65));
            graphics2.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics2.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w1, 85));
            graphics2.DrawString("วันที่       เดือน                           พ.ศ.", tFont, PdfBrushes.Black, new PointF(240, 85));
            graphics2.DrawString("เรื่อง รายงานผลการออกเยี่ยมบ้านนักเรียน ปีการศึกษา " + sqldatasetting.s_year, bFont, PdfBrushes.Black, new PointF(w1, 105));
            graphics2.DrawString("เรียน ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(w1, 135));

            graphics2.DrawString("ตามที่" + sqldatasetting.s_name + " แต่งตั้งข้าพเจ้า " + nameacc, tFont, PdfBrushes.Black, new PointF(w1 + 60, 155));
            //int accsum = sqlstu.Count();
            graphics2.DrawString("เป็นครูที่ปรึกษา ชั้น " + sqlacc.FirstOrDefault().s_floor + "/" + sqlacc.FirstOrDefault().room_id + " มีนักเรียนในที่ปรึกษาจำนวน " + accsum + " คน และตามที่งานระบบช่วยเหลือนักเรียนมี", tFont, PdfBrushes.Black, new PointF(w1, 175));
            graphics2.DrawString("โครงการเยี่ยมบ้านนักเรียน โดยกำหนดให้ครูที่ปรึกษา ให้ปฏิบัติกิจกรรมเยี่ยมบ้านนักเรียนในความปกครอง", tFont, PdfBrushes.Black, new PointF(w1, 195));
            graphics2.DrawString("โดยมีจุดมุ่งหมายเพื่อสร้างความสัมพันธ์และความเข้าใจที่ดี ระหว่างผู้ปกครอง กับครูและโรงเรียน และเพื่อ", tFont, PdfBrushes.Black, new PointF(w1, 215));
            graphics2.DrawString("รวมพลังขับเคลื่อนระบบดูแลช่วยเหลือนักเรียนให้มีประสิทธิภาพและยั่งยืนต่อไป ทำให้ครูที่ปรึกษานำข้อมูลที่ได้", tFont, PdfBrushes.Black, new PointF(w1, 235));
            graphics2.DrawString("รับทราบจากการออกเยี่ยมบ้านนักเรียนนำมาดูแล ช่วยเหลือ ส่งเสริม สนับสนุน พัฒนาผู้เรียนตาม", tFont, PdfBrushes.Black, new PointF(w1, 255));
            graphics2.DrawString("ระบบการดูแลช่วยเหลือนักเรียนนั้น", tFont, PdfBrushes.Black, new PointF(w1, 275));
            graphics2.DrawString("บัดนี้ การออกเยี่ยมบ้านนักเรียนในที่ปรึกษา ตามโครงการเยี่ยมบ้านนักเรียนดังกว่าว ได้ดำเนินการ", tFont, PdfBrushes.Black, new PointF(w1 + 60, 295));
            graphics2.DrawString("เสร็จเรียบร้อยแล้ว จึงรายงานผลการดำเนินการเยี่ยมบ้านนักเรียน ดังรายละเอียดที่แนบมาพร้อมนี้", tFont, PdfBrushes.Black, new PointF(w1, 315));
            graphics2.DrawString("จึงเรียนมาเพื่อโปรดทราบ", tFont, PdfBrushes.Black, new PointF(w1 + 60, 335));
            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(xx, 380, ww2, hh1), format1);
            graphics2.DrawString("(" + sqlacc[0].Fullname + ")", tFont, PdfBrushes.Black, new RectangleF(xx, 400, ww2, hh1), format1);
            graphics2.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(xx, 420, ww2, hh1), format1);
            if (sqlacc.Count > 1)
            {
                graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(260, 380, ww2, hh1), format1);
                graphics2.DrawString("(" + sqlacc[1].Fullname + ")", tFont, PdfBrushes.Black, new RectangleF(260, 400, ww2, hh1), format1);
                graphics2.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(260, 420, ww2, hh1), format1);
            }
            int x1 = 500;
            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(xx, 450, ww2, hh1), format1);
            graphics2.DrawString("  (                                               )", tFont, PdfBrushes.Black, new RectangleF(xx, 470, ww2, hh1), format1);
            graphics2.DrawString("หัวหน้าระดับ " + sqlacc.FirstOrDefault().s_floor, tFont, PdfBrushes.Black, new RectangleF(xx, 490, ww2, hh1), format1);

            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(260, 450, ww3, hh1), format1);
            graphics2.DrawString("  (                                              )", tFont, PdfBrushes.Black, new RectangleF(260, 470, ww3, hh1), format1);
            graphics2.DrawString("หัวหน้างานระบบดูแลช่วยเหลือนักเรียน", tFont, PdfBrushes.Black, new RectangleF(260, 490, ww3, hh1), format1);

            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(xx, 520, ww2, hh1), format1);
            graphics2.DrawString("(" + sqldatasetting.name1 + ")", tFont, PdfBrushes.Black, new RectangleF(xx, 540, ww2, hh1), format1);
            graphics2.DrawString(sqldatasetting.titlename1, tFont, PdfBrushes.Black, new RectangleF(xx, 560, ww2, hh1), format1);

            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(260, 520, ww3, hh1), format1);
            graphics2.DrawString("(" + sqldatasetting.name2 + ")", tFont, PdfBrushes.Black, new RectangleF(260, 540, ww3, hh1), format1);
            graphics2.DrawString(sqldatasetting.titlename2, tFont, PdfBrushes.Black, new RectangleF(260, 560, ww3, hh1), format1);


            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(xx, 700, ww1, hh1), format1);
            graphics2.DrawString("(" + sqldatasetting.nameboss + ")", tFont, PdfBrushes.Black, new RectangleF(xx, 720, ww1, hh1), format1);
            graphics2.DrawString("ผู้อำนวยการ" + sqldatasetting.s_name, tFont, PdfBrushes.Black, new RectangleF(xx, 740, ww1, hh1), format1);




            ///หน้า 3 คำนำ
            ///
            // PdfPage page3 = p.Add();
            PdfGraphics graphics3 = page3.Graphics;
            graphics3.DrawString("ก", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics3.DrawString("คำนำ", BFont, PdfBrushes.Black, new PointF(230, 20));
            graphics3.DrawString("รายงานการเยี่ยมบ้านนักเรียน มีจุดมุ่งหมายเพื่อรวบรวมผลการปฏิบัติงานของครูที่ปรึกษาสายชั้น", tFont, PdfBrushes.Black, new PointF(w1 + 60, 50));
            graphics3.DrawString(sqlacc[0].s_floor + "/" + sqlacc[0].room_id + " ประจำปีการศึกษา " + sqldatasetting.s_year + " เพื่อใช้เป็นแนวทางในการพัฒนางานในครั้งต่อๆไป", tFont, PdfBrushes.Black, new PointF(w1, 70));
            graphics3.DrawString("รายงานการเยี่ยมบ้านเล่มนี้ ประกอบด้วย ข้อเสนอแนะ/ความคิดเห็นของผู้อำนวยการ ", tFont, PdfBrushes.Black, new PointF(w1 + 60, 90));
            graphics3.DrawString("รองผู้อำนวยการกลุ่มบริหารทั่วไป หัวหน้ากิจการนักเรียน หัวหน้างานระบบดูแลช่วยเหลือนักเรียน", tFont, PdfBrushes.Black, new PointF(w1, 110));
            graphics3.DrawString("และหัวหน้าสายชั้น " + sqldatasetting.s_name + " เหตุผลของการเยี่ยมบ้าน วัตถุประสงค์ เป้าหมาย แนวคิดหลัก", tFont, PdfBrushes.Black, new PointF(w1, 130));
            graphics3.DrawString("ผลการดำเนินงานการเยี่ยมบ้านนักเรียน อุปสรรค/ปัญหา/ข้อเสนอแนะ ในการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w1, 150));
            graphics3.DrawString("รายชื่อนักเรียนพร้อมที่อยู่ของนักเรียน " + sqlacc[0].s_floor + "/" + sqlacc[0].room_id + " รวมทั้งภาคผนวก ซึ่งประกอบด้วย", tFont, PdfBrushes.Black, new PointF(w1, 170));
            graphics3.DrawString("ประมวลภาพถ่าย ประกอบการเยี่ยมบ้าน แบบบันทึกการเยี่ยมบ้าน แบบสัมภาษณ์ผู้ปกครองและความรู้สึก", tFont, PdfBrushes.Black, new PointF(w1, 190));
            graphics3.DrawString("ก่อนครูไปเยี่ยมบ้านและหลังไปเยี่ยมบ้านของนักเรียน สรุปข้อมูลการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w1, 210));
            graphics3.DrawString("ผู้จัดทำหวังว่า รายงานการเยี่ยมบ้านนักเรียนฉบับนี้ คงเป็นประโยชน์แก่ครูหรือผู้ที่สนใจที่จะใช้", tFont, PdfBrushes.Black, new PointF(w1 + 60, 230));
            graphics3.DrawString("เป็นแนวทางในการปฏิบัติงานต่อไป", tFont, PdfBrushes.Black, new PointF(w1, 250));
            graphics3.DrawString("ผู้จัดทำ", tFont, PdfBrushes.Black, new RectangleF(260, 360, ww3, hh1), format1);
            graphics3.DrawString("(" + sqlacc[0].Fullname + ")", tFont, PdfBrushes.Black, new RectangleF(260, 400, ww3, hh1), format1);
            graphics3.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(260, 420, ww3, hh1), format1);
            if (sqlacc.Count > 1)
            {
                graphics3.DrawString("(" + sqlacc[1].Fullname + ")", tFont, PdfBrushes.Black, new RectangleF(260, 470, ww3, hh1), format1);
                graphics3.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(260, 490, ww3, hh1), format1);
            }

            ///หน้า 4 สารบัญ
            ///
           // PdfPage page4 = section.Pages.Add();
            PdfGraphics graphics4 = page4.Graphics;
            graphics4.DrawString("ข", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics4.DrawString("สารบัญ", BFont, PdfBrushes.Black, new PointF(220, 20));
            graphics4.DrawString("หน้า", tFont, PdfBrushes.Black, new PointF(420, 30));
            graphics4.DrawString("บันทึกข้อความ", tFont, PdfBrushes.Black, new PointF(w1, 50));
            graphics4.DrawString("คำนำ", tFont, PdfBrushes.Black, new PointF(w1, 70));
            graphics4.DrawString("ก", tFont, PdfBrushes.Black, new PointF(420, 70));
            graphics4.DrawString("สารบัญ", tFont, PdfBrushes.Black, new PointF(w1, 90));
            graphics4.DrawString("ข", tFont, PdfBrushes.Black, new PointF(420, 90));
            graphics4.DrawString("บทที่ 1", tFont, PdfBrushes.Black, new PointF(w1, 110));
            graphics4.DrawString("1", tFont, PdfBrushes.Black, new PointF(420, 110));
            graphics4.DrawString("บทที่ 2", tFont, PdfBrushes.Black, new PointF(w1, 130));
            graphics4.DrawString("3", tFont, PdfBrushes.Black, new PointF(420, 130));
            graphics4.DrawString("บทที่ 3", tFont, PdfBrushes.Black, new PointF(w1, 150));
            graphics4.DrawString("12", tFont, PdfBrushes.Black, new PointF(420, 150));
            graphics4.DrawString("บทที่ 4", tFont, PdfBrushes.Black, new PointF(w1, 170));
            graphics4.DrawString("13", tFont, PdfBrushes.Black, new PointF(420, 170));
            graphics4.DrawString("บทที่ 5", tFont, PdfBrushes.Black, new PointF(w1, 190));
            graphics4.DrawString("17", tFont, PdfBrushes.Black, new PointF(420, 190));
            graphics4.DrawString("เอกสารภาคผนวก", tFont, PdfBrushes.Black, new PointF(w1, 210));
            graphics4.DrawString("18", tFont, PdfBrushes.Black, new PointF(420, 210));



            PdfLoadedDocument doc = new PdfLoadedDocument(fontStreampdf);

            document.Append(doc);
            PdfSection section = document.Sections.Add();
            PdfPage page = section.Pages.Add();
            PdfGraphics graphics10 = page.Graphics;
            //  document.Pages.Insert(12, page);
            graphics10.DrawString("12", tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics10.DrawString("บทที่ 3", bFont, PdfBrushes.Black, new PointF(240, 20));
            graphics10.DrawString("วิธีดำเนินการ", bFont, PdfBrushes.Black, new PointF(220, 40));
            graphics10.DrawString("การดำเนินงานระบบดูแลช่วยเหลือนักเรียน ในกิจกรรมการเยี่ยมบ้านนักเรียน ชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, tFont, PdfBrushes.Black, new PointF(w + 30, 60));
            graphics10.DrawString(sqldatasetting.s_name + " ปีการศึกษา " + sqldatasetting.s_year + " จำนวน " + accsum + " คน ได้ดำเนินการ ดังนี้", tFont, PdfBrushes.Black, new PointF(w, 80));
            graphics10.DrawString("1.ขั้นเตรียมการ", tFont, PdfBrushes.Black, new PointF(w + 30, 100));
            graphics10.DrawString("1.1 ครูที่ปรึกษา " + nameacc + " วางแผนการเยี่ยมบ้านนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 40, 120));
            graphics10.DrawString("1.2 ศึกษาข้อมูล ที่อยู่นักเรียน สภาพเส้นทาง", tFont, PdfBrushes.Black, new PointF(w + 40, 140));
            graphics10.DrawString("1.3 วางแผนการเดินทาง โดยจัดนักเรียนที่อยู่พื้นที่เดียวกันได้รับการเยี่ยมบ้านวันเดียวกัน", tFont, PdfBrushes.Black, new PointF(w + 40, 160));
            graphics10.DrawString("2.ขั้นดำเนินการ", tFont, PdfBrushes.Black, new PointF(w + 30, 180));
            graphics10.DrawString("2.1 วางแผนดำเนินการ", tFont, PdfBrushes.Black, new PointF(w + 40, 200));
            graphics10.DrawString("2.2 จัดเตรียมเอกสารเยี่ยมบ้านนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 40, 220));
            graphics10.DrawString("2.3 นัดหมายนักเรียน แจ้งผู้ปกครองนักเรียนล่วงหน้า", tFont, PdfBrushes.Black, new PointF(w + 40, 240));
            graphics10.DrawString("2.4 ดำเนินการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w + 40, 260));
            graphics10.DrawString("3.ขั้นสรุปรายงาน", tFont, PdfBrushes.Black, new PointF(w + 30, 280));
            graphics10.DrawString("3.1 สรุปรายงานผลการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w + 40, 300));
            graphics10.DrawString("4.นำรายงานผลการดำเนินงานเสนอฝ่ายบริหารและเผยแพร่ต่อผู้เกี่ยวข้อง", tFont, PdfBrushes.Black, new PointF(w + 30, 320));



            PdfPage page11 = section.Pages.Add();
            PdfGraphics graphics11 = page11.Graphics;
            graphics11.DrawString("13", tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics11.DrawString("บทที่ 4", bFont, PdfBrushes.Black, new PointF(240, 20));
            graphics11.DrawString("ผลการดำเนินการ", bFont, PdfBrushes.Black, new PointF(220, 40));
            graphics11.DrawString("การเยี่ยมบ้านนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " จำนวน " + accsum + " คน จากการไปเยี่ยมบ้านของครูที่ปรึกษา ปรากฏผล", tFont, PdfBrushes.Black, new PointF(w + 30, 60));
            graphics11.DrawString("ดังตาราง", tFont, PdfBrushes.Black, new PointF(w, 80));
            graphics11.DrawString("ตารางที่  1 แสดงที่อยู่ ลักษณะที่พักอาศัย และการพักอาศัย ของนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, tFont, PdfBrushes.Black, new PointF(w, 100));
            //  PdfPage page2 = document.Pages.Add();
            ///ตาราง
            ///
            //Create a new PDF light table instance.
            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            System.Data.DataTable dataTable = new System.Data.DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("เลขที่");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("ที่อยู่");
            dataTable.Columns.Add("ลักษณะที่พักอาศัย");
            dataTable.Columns.Add("อาศัยอยู่กับ");
            int no = 1;
            foreach (var datastu in sqlstu)
            {
                var address = studata.Where(x => x.s_code == datastu.s_code).FirstOrDefault();
                var add = "";
                var tel = "";
                var parent = "";
                if (address != null)
                {
                    add = "บ้านเลขที่ " + address.housenumber + " หมู่ที่ " + address.Moo + " หมู่บ้าน " + address.village + " ถนน " + address.road + " ซอย " + address.alley + " ต." + address.Subdistricts.name_in_thai + " อ." + address.Districts.name_in_thai + " จ." + address.Provinces.name_in_thai;

                    if (address.live == "อื่นๆ")
                    {
                        tel = address.live + "(" + address.livetxt + ")";
                    }
                    else
                    {
                        tel = address.live;
                    }
                    parent = address.housestyle;
                }
                else
                {
                    add = "ยังไม่ได้เยี่ยมบ้าน";
                    tel = "-";
                    parent = "-";
                }

                dataTable.Rows.Add(new object[] { no, datastu.titleId + "" + datastu.s_fname + " " + datastu.s_lname, add, parent, tel });
                no += 1;
            }

            //Assign data source.
            table.DataSource = dataTable;
            //Create PDF light table build style settings instance.
            PdfCellStyle headerStyle = new PdfCellStyle(ttFont, PdfBrushes.Black, PdfPens.DarkBlue);
            headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(255, 64, 64));
            headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = ttFont;
            defStyle.BackgroundBrush = PdfBrushes.White;
            // defStyle.BordetrPen = borderPen;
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
            PdfStringFormat format2 = new PdfStringFormat();
            PdfStringFormat format3 = new PdfStringFormat();
            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;
            format2.LineAlignment = PdfVerticalAlignment.Top;
            format3.Alignment = PdfTextAlignment.Center;
            format3.LineAlignment = PdfVerticalAlignment.Top;
            //Set the line Alignment
            // format2.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[0].Width = 30;
            table.Columns[3].Width = 70;
            table.Columns[4].Width = 70;
            table.Columns[0].StringFormat = format3;
            table.Columns[1].StringFormat = format2;
            table.Columns[2].StringFormat = format2;
            table.Columns[3].StringFormat = format2;
            table.Columns[4].StringFormat = format3;
            table.Draw(page11, new PointF(30, 120));


            PdfPage page12 = section.Pages.Add();
            PdfGraphics graphics12 = page12.Graphics;
            int x12 = 0;
            graphics12.DrawString("14", tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics12.DrawString("จากตารางที่ 1 สรุปได้ดังนี้", tFont, PdfBrushes.Black, new PointF(w, x12 += 20));
            graphics12.DrawString("1.ภูมิลำเนา", bFont, PdfBrushes.Black, new PointF(w, x12 += 20));
            graphics12.DrawString("1.1 ภูมิลำเนาในเขตอำเภอ " + sqldatasetting.Districts.name_in_thai + " จำนวน " + studata.Count(x => x.s_prefecture == sqldatasetting.s_districts) + " คน แยกเป็น " + sqlsubdistricts.Count(x => x.district_id == sqldatasetting.s_districts) + " ตำบล ดังนี้", tFont, PdfBrushes.Black, new PointF(w + 20, x12 += 20));
            //ตำบล
            var tt = sqlsubdistricts.Where(x => x.district_id == sqldatasetting.s_districts).ToList();
            int t1 = 1;
            foreach (var t in tt)
            {
                graphics12.DrawString("1.1." + t1 + " ตำบล" + t.name_in_thai + " จำนวน " + studata.Count(x => x.s_district == t.id) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_district == t.id)), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                t1 += 1;
            }
            graphics12.DrawString("1.2 ภูมิลำเนานอกเขตอำเภอ " + sqldatasetting.Districts.name_in_thai + " จำนวน " + studata.Count(x => x.s_prefecture != sqldatasetting.s_districts) + " คน ดังนี้ ", tFont, PdfBrushes.Black, new PointF(w + 20, x12 += 20));
            var ttt = studata.Where(x => x.s_prefecture != sqldatasetting.s_districts).GroupBy(x => x.s_prefecture).Select(x => new { s_prefecture = x.Key, Count = x.Count() > 1 }).ToList();
            if (ttt.Count > 0)
            {
                int t1_2 = 1;
                foreach (var t in ttt)
                {

                    var prefecturedata = sqlsubdistricts.Where(x => x.id == t.s_prefecture).First();
                    graphics12.DrawString("1.2." + t1_2 + " ตำบล" + prefecturedata.name_in_thai + " จำนวน " + studata.Count(x => x.s_district == prefecturedata.id) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_district == prefecturedata.id)), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                    t1_2 += 1;

                }
            }
            else
            {
                graphics12.DrawString("-ไม่มีนักเรียนนอกเขต", tFont, PdfBrushes.Black, new PointF(w + 40, x12 += 20));
            }
            int t1_3 = 1;
            var tttt = studata.Where(x => x.s_province != sqldatasetting.s_provinces).GroupBy(x => x.s_province).Select(x => new { s_provinces = x.Key, Count = x.Count() > 1 }).ToList();
            graphics12.DrawString("1.3 ที่พักอาศัยต่างจังหวัด จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน ดังนี้ ", tFont, PdfBrushes.Black, new PointF(w + 20, x12 += 20));
            if (tttt.Count > 0)
            {
                // var vv = await tttt.Where(x => x.Count == true).ToListAsync();
                foreach (var t in tttt)
                {

                    var provincesdata = sqlprovinces.Where(x => x.id == t.s_provinces).First();
                    graphics12.DrawString("1.3." + t1_3 + " จังหวัด" + provincesdata.name_in_thai + " จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_province != sqldatasetting.s_provinces)), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                    t1_3 += 1;

                }
            }
            else
            {
                graphics12.DrawString("-ไม่มีนักเรียนนอกจังหวัด", tFont, PdfBrushes.Black, new PointF(w + 40, x12 += 20));
            }
            graphics12.DrawString("2.บ้านที่พักอาศัยเป็นของ", bFont, PdfBrushes.Black, new PointF(w, x12 += 20));
            graphics12.DrawString("2.1 ตนเอง(พ่อแม่) จำนวน " + studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("2.2 บ้านเช่า จำนวน " + studata.Count(x => x.residenceof == "บ้านเช่า") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "บ้านเช่า")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("2.3 อาศัยอยู่กับบุคคลอื่น จำนวน " + studata.Count(x => x.residenceof == "อาศัยอยู่กับบุคคลอื่น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "อาศัยอยู่กับบุคคลอื่น")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));

            graphics12.DrawString("3.ลักษณะบ้าน", bFont, PdfBrushes.Black, new PointF(w, x12 += 20));
            graphics12.DrawString("3.1 บ้านไม้ชั้นเดียว จำนวน " + studata.Count(x => x.housestyle == "บ้านไม้ชั้นเดียว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "บ้านไม้ชั้นเดียว")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.2 บ้านปูนชั้นเดียว จำนวน " + studata.Count(x => x.housestyle == "บ้านปูนชั้นเดียว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "บ้านปูนชั้นเดียว")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.3 ใต้ถุนสูง จำนวน " + studata.Count(x => x.housestyle == "ใต้ถุนสูง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ใต้ถุนสูง")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.4 ไม้สองชั้น จำนวน " + studata.Count(x => x.housestyle == "ไม้สองชั้น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ไม้สองชั้น")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.5 ปูนชั้นล่างไม้ชั้นบน จำนวน " + studata.Count(x => x.housestyle == "ปูนชั้นล่างไม้ชั้นบน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ปูนชั้นล่างไม้ชั้นบน")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.6 ปูนสองชั้น จำนวน " + studata.Count(x => x.housestyle == "ปูนสองชั้น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ปูนสองชั้น")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.7 อื่นๆ จำนวน " + studata.Count(x => x.housestyle == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));

            int pagesetion = 14;

            if (t1_3 < 2)
            {
                graphics12.DrawString("4.นักเรียนพักอาศัยอยู่กับ", bFont, PdfBrushes.Black, new PointF(w, x12 += 20));
                graphics12.DrawString("4.1 อยู่กับบิดาและมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดาและมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดาและมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.2 อยู่กับบิดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.3 อยู่กับมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.4 อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.5 อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.6 พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า) จำนวน " + studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.7 อยู่กับเพื่อน/คนรู้จัก จำนวน " + studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.8 อื่นๆ จำนวน " + studata.Count(x => x.live == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            }
            else
            {
                PdfPage page23 = section.Pages.Add();
                PdfGraphics graphics23 = page23.Graphics;
                int x23 = 0;
                graphics23.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
                graphics23.DrawString("4.นักเรียนพักอาศัยอยู่กับ", bFont, PdfBrushes.Black, new PointF(w, x23 += 20));
                graphics23.DrawString("4.1 อยู่กับบิดาและมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดาและมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดาและมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.2 อยู่กับบิดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.3 อยู่กับมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.4 อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.5 อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.6 พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า) จำนวน " + studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.7 อยู่กับเพื่อน/คนรู้จัก จำนวน " + studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.8 อื่นๆ จำนวน " + studata.Count(x => x.live == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                // pagesetion += 1;
            }





            PdfPage page13 = section.Pages.Add();
            PdfGraphics graphics13 = page13.Graphics;
            int x13 = 0;

            graphics13.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics13.DrawString("ตาราง 2 แสดงสถานะภาพครอบครัวนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, tFont, PdfBrushes.Black, new PointF(w, x13 += 20));
            ///ตาราง
            ///
            //Create a new PDF light table instance.
            PdfLightTable table13 = new PdfLightTable();
            //Create a DataTable.
            System.Data.DataTable dataTable13 = new System.Data.DataTable();
            //Add columns to the DataTable
            dataTable13.Columns.Add("เลขที่");
            dataTable13.Columns.Add("ชื่อ-สกุล");
            dataTable13.Columns.Add("สถานภาพบิดา-มารดา");
            dataTable13.Columns.Add("อาชีพผู้ปกครอง");
            dataTable13.Columns.Add("มาโรงเรียน");
            int no13 = 1;
            foreach (var datastu in sqlstu)
            {
                var address = studata.Where(x => x.s_code == datastu.s_code).FirstOrDefault();
                var add = "";
                var tel = "";
                var parent = "";
                if (address != null)
                {
                    if (address.parentalstatus == "อื่นๆ")
                    {
                        add = "อื่นๆ(" + address.parentaltext + ")";
                    }
                    else
                    {
                        add = address.parentalstatus;
                    }
                    tel = address.parentoccupation;
                    parent = address.travelstyle;
                }
                else
                {
                    add = "ยังไม่ได้เยี่ยมบ้าน";
                    tel = "-";
                    parent = "-";
                }

                dataTable13.Rows.Add(new object[] { no13, datastu.titleId + "" + datastu.s_fname + " " + datastu.s_lname, add, tel, parent });
                no13 += 1;
            }

            //Assign data source.
            table13.DataSource = dataTable13;
            table13.Style.HeaderStyle = headerStyle;
            //Show the header row
            table13.Style.ShowHeader = true;
            table13.Style.DefaultStyle = defStyle;
            //Repeate header in all the pages
            table13.Style.RepeatHeader = true;
            //Set header data from column caption
            table13.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;

            table13.Columns[0].Width = 30;
            table13.Columns[2].Width = 100;
            table13.Columns[3].Width = 120;
            table13.Columns[4].Width = 100;
            table13.Columns[0].StringFormat = format3;
            table13.Columns[1].StringFormat = format2;
            table13.Columns[2].StringFormat = format2;
            table13.Columns[3].StringFormat = format2;
            table13.Columns[4].StringFormat = format2;
            table13.Draw(page13, new PointF(30, 50));


            PdfPage page14 = section.Pages.Add();
            PdfGraphics graphics14 = page14.Graphics;
            int x14 = 0;

            graphics14.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics14.DrawString("จากตารางที่ 2 สรุปได้ดังนี้", tFont, PdfBrushes.Black, new PointF(w, x14 += 20));
            graphics14.DrawString("1.สถานภาพครอบครัว", bFont, PdfBrushes.Black, new PointF(w, x14 += 20));
            graphics14.DrawString("1.1 อยู่ด้วยกัน จำนวน " + studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.2 แยกกันอยู่ จำนวน " + studata.Count(x => x.parentalstatus == "แยกกันอยู่") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "แยกกันอยู่")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.3 หย่าร้าง จำนวน " + studata.Count(x => x.parentalstatus == "หย่าร้าง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "หย่าร้าง")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.4 บิดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.5 มารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.6 ทั้งบิดาและมารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.6 อื่นๆ จำนวน " + studata.Count(x => x.parentalstatus == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.อาชีพของผู้ปกครอง", bFont, PdfBrushes.Black, new PointF(w, x14 += 20));
            graphics14.DrawString("2.1 รับจ้าง จำนวน " + studata.Count(x => x.parentoccupation == "รับจ้าง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "รับจ้าง")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.2 ค้าขาย จำนวน " + studata.Count(x => x.parentoccupation == "ค้าขาย") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "ค้าขาย")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.3 รับราชการ จำนวน " + studata.Count(x => x.parentoccupation == "รับราชการ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "รับราชการ")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.4 เกษตรกร จำนวน " + studata.Count(x => x.parentoccupation == "เกษตรกร") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "เกษตรกร")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.5 ธุรกิจส่วนตัว จำนวน " + studata.Count(x => x.parentoccupation == "ธุรกิจส่วนตัว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "ธุรกิจส่วนตัว")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.6 แม่บ้าน จำนวน " + studata.Count(x => x.parentoccupation == "แม่บ้าน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "แม่บ้าน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.7 อื่นๆ จำนวน " + studata.Count(x => x.parentoccupation == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.การเดินทางมาโรงเรียน", bFont, PdfBrushes.Black, new PointF(w, x14 += 20));
            graphics14.DrawString("3.1 ผู้ปกครองมาส่ง จำนวน " + studata.Count(x => x.travelstyle == "ผู้ปกครองมาส่ง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "ผู้ปกครองมาส่ง")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.2 รถโดยสารประจำทาง จำนวน " + studata.Count(x => x.travelstyle == "รถโดยสารประจำทาง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถโดยสารประจำทาง")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.3 รถจักรยานยนต์ จำนวน " + studata.Count(x => x.travelstyle == "รถจักรยานยนต์") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถจักรยานยนต์")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.4 รถโรงเรียน จำนวน " + studata.Count(x => x.travelstyle == "รถโรงเรียน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถโรงเรียน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.5 รถยนต์ จำนวน " + studata.Count(x => x.travelstyle == "รถยนต์") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถยนต์")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.6 รถจักรยาน จำนวน " + studata.Count(x => x.travelstyle == "รถจักรยาน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถจักรยาน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.7 เดิน จำนวน " + studata.Count(x => x.travelstyle == "เดิน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "เดิน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.8 อื่นๆ จำนวน " + studata.Count(x => x.travelstyle == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));


            PdfPage page15 = section.Pages.Add();
            PdfGraphics graphics15 = page15.Graphics;
            int x15 = 0;

            graphics15.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics15.DrawString("บทที่ 5", bFont, PdfBrushes.Black, new PointF(240, x15 += 20));
            graphics15.DrawString("สรุปอภิปราบผลและข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(190, x15 += 20));
            graphics15.DrawString("การดำเนินงานระบบดูแลช่วยเหลือนักเรียนในกิจกรรมการเยี่ยมบ้านนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString(sqldatasetting.s_name + " ปีการศึกษา " + sqldatasetting.s_year + " ครูที่ปรึกษาได้ดำเนินการ โดยมีวัตถุประสงค์คือ 1. เพื่อให้โรงเรียนมีระบบ", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("การดูแลช่วยเหลือนักเรียนเป็นไปอย่างมีระบบและมีประสิทธิภาพ 2. เพื่อให้ครูที่ปรึกษา ผู้ปกครอง ชุมชน", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("องค์กร และหน่วยงานที่เกี่ยวข้อง มีส่วนร่วมในการดูแลช่วยเหลือนักเรียน และ 3. เพื่อให้นักเรียนได้รับการดูแล", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("ช่วยเหลือและส่งเสริมพัฒนาเต็มตามศักยภาพ เป็นคนที่สมบูรณ์ ทั้งด้านร่างกาย อารมณ์ สังคม และสติปัญญา", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("กลุ่มประชากรคือ นักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " " + sqldatasetting.s_name + " ปีการศึกษา " + sqldatasetting.s_year + " จำนวน " + accsum + " คน", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("ขั้นตอนในการดำเนินการ", bFont, PdfBrushes.Black, new PointF(w1, x15 += 20));
            graphics15.DrawString("ในกิจกรรมการเยี่ยมบ้านนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " " + sqldatasetting.s_name + " ปีการศึกษา " + sqldatasetting.s_year + " ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString("ได้ดำเนินการตามขั้นตอน ดังนี้", tFont, PdfBrushes.Black, new PointF(w1, x15 += 20));
            graphics15.DrawString("1.ขั้นเตรียมการ", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString("1.1 ครูที่ปรึกษา " + nameacc, tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("ประชุมเพื่อวางแผนการจัดกิจกรรมเยี่ยมบ้านนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 30, x15 += 20));
            graphics15.DrawString("1.2 ศึกษาข้อมูล ที่อยู่ของนักเรียน สภาพเส้นทาง", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("1.3 วางแผนการเดินทาง โดยจัดให้นักเรียนที่อยู่ละแวกเดียวกัน ได้รับการเยี่ยมบ้านในวันเดียวกัน", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("2.ขั้นดำเนินการ", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString("2.1 วางแผนดำเนินการ ", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("2.2 จัดเตรียมเอกสาร การเยี่ยมบ้านของนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("2.3 นัดหมายนักเรียน แจ้งผู้ปกครองนักเรียนล่วงหน้า", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("2.4 ดำเนินการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("3.ขั้นประเมินผล สรุปรายงาน", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString("3.1 สรุปรายงานผลการเยี่ยมบ้าน  ", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("3.2 นำรายงานผลการดำเนินงานเสนอฝ่ายบริหารเผยแพร่ต่อผู้ที่เกี่ยวข้อง", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("ผลการเยี่ยมบ้าน", bFont, PdfBrushes.Black, new PointF(w1, x15 += 20));
            graphics15.DrawString("ทำให้ได้รับทราบข้อมูลของนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " ปีการศึกษา " + sqldatasetting.s_year + " จำนวน " + accsum + " คน สรุปได้ดังนี้", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString("จำนวนนักเรียนที่ออกเยี่ยมบ้านทั้งหมด " + accsum + " คน", tFont, PdfBrushes.Black, new PointF(w + 20, x15 += 20));
            graphics15.DrawString("จำนวนที่ออกเยี่ยมบ้านคิดเป็นร้อยละ " + _Dayof.genpercentage(accsum, visitsum), tFont, PdfBrushes.Black, new PointF(w + 20, x15 += 20));



            PdfPage page16 = section.Pages.Add();
            PdfGraphics graphics16 = page16.Graphics;
            int x16 = 0;
            graphics16.DrawString("18", tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics16.DrawString("1.ภูมิลำเนา", bFont, PdfBrushes.Black, new PointF(w, x16 += 20));
            graphics16.DrawString("1.1 ภูมิลำเนาในเขตอำเภอ " + sqldatasetting.Districts.name_in_thai + " จำนวน " + studata.Count(x => x.s_prefecture == sqldatasetting.s_districts) + " คน แยกเป็น " + sqlsubdistricts.Count(x => x.district_id == sqldatasetting.s_districts) + " ตำบล ดังนี้", tFont, PdfBrushes.Black, new PointF(w + 20, x16 += 20));
            int t16 = 1;
            foreach (var t in tt)
            {

                graphics16.DrawString("1.1." + t16 + " ตำบล" + t.name_in_thai + " จำนวน " + studata.Count(x => x.s_district == t.id) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_district == t.id)), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
                t16 += 1;
            }
            graphics16.DrawString("1.3 ที่พักอาศัยต่างจังหวัด จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน ดังนี้ ", tFont, PdfBrushes.Black, new PointF(w + 20, x16 += 20));
            if (tttt.Count > 0)
            {
                int t1_4 = 1;
                foreach (var t in tttt)
                {

                    var provincesdata = sqlprovinces.Where(x => x.id == t.s_provinces).First();
                    graphics16.DrawString("1.3." + t1_4 + " จังหวัด" + provincesdata.name_in_thai + " จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_province != sqldatasetting.s_provinces)), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
                    //graphics12.DrawString("1.3." + t1_3 + " จังหวัด" + t.Provinces.name_in_thai + " จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_province != sqldatasetting.s_provinces)), tFont, PdfBrushes.Black, new PointF(w + 30, x15 += 20));
                    t1_4 += 1;

                }
            }
            else
            {
                graphics16.DrawString("-ไม่มีนักเรียนนอกจังหวัด", tFont, PdfBrushes.Black, new PointF(w + 40, x16 += 20));
            }

            graphics16.DrawString("2.บ้านที่พักอาศัยเป็นของ", bFont, PdfBrushes.Black, new PointF(w, x16 += 20));
            graphics16.DrawString("2.1 ตนเอง(พ่อแม่) จำนวน " + studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("2.2 บ้านเช่า จำนวน " + studata.Count(x => x.residenceof == "บ้านเช่า") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "บ้านเช่า")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("2.3 อาศัยอยู่กับบุคคลอื่น จำนวน " + studata.Count(x => x.residenceof == "อาศัยอยู่กับบุคคลอื่น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "อาศัยอยู่กับบุคคลอื่น")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));

            graphics16.DrawString("3.ลักษณะบ้าน", bFont, PdfBrushes.Black, new PointF(w, x16 += 20));
            graphics16.DrawString("3.1 บ้านไม้ชั้นเดียว จำนวน " + studata.Count(x => x.housestyle == "บ้านไม้ชั้นเดียว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "บ้านไม้ชั้นเดียว")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.2 บ้านปูนชั้นเดียว จำนวน " + studata.Count(x => x.housestyle == "บ้านปูนชั้นเดียว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "บ้านปูนชั้นเดียว")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.3 ใต้ถุนสูง จำนวน " + studata.Count(x => x.housestyle == "ใต้ถุนสูง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ใต้ถุนสูง")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.4 ไม้สองชั้น จำนวน " + studata.Count(x => x.housestyle == "ไม้สองชั้น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ไม้สองชั้น")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.5 ปูนชั้นล่างไม้ชั้นบน จำนวน " + studata.Count(x => x.housestyle == "ปูนชั้นล่างไม้ชั้นบน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ปูนชั้นล่างไม้ชั้นบน")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.6 ปูนสองชั้น จำนวน " + studata.Count(x => x.housestyle == "ปูนสองชั้น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ปูนสองชั้น")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.7 อื่นๆ จำนวน " + studata.Count(x => x.housestyle == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));


            graphics16.DrawString("4.นักเรียนพักอาศัยอยู่กับ", bFont, PdfBrushes.Black, new PointF(w, x16 += 20));
            graphics16.DrawString("4.1 อยู่กับบิดาและมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดาและมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดาและมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.2 อยู่กับบิดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.3 อยู่กับมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.4 อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.5 อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.6 พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า) จำนวน " + studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.7 อยู่กับเพื่อน/คนรู้จัก จำนวน " + studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.8 อื่นๆ จำนวน " + studata.Count(x => x.live == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));

            PdfPage page17 = section.Pages.Add();
            PdfGraphics graphics17 = page17.Graphics;
            int x17 = 0;
            graphics17.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics17.DrawString("5.สถานภาพครอบครัว", bFont, PdfBrushes.Black, new PointF(w, x17 += 20));
            graphics17.DrawString("5.1 อยู่ด้วยกัน จำนวน " + studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.2 แยกกันอยู่ จำนวน " + studata.Count(x => x.parentalstatus == "แยกกันอยู่") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "แยกกันอยู่")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.3 หย่าร้าง จำนวน " + studata.Count(x => x.parentalstatus == "หย่าร้าง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "หย่าร้าง")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.4 บิดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.5 มารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.6 ทั้งบิดาและมารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.6 อื่นๆ จำนวน " + studata.Count(x => x.parentalstatus == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.อาชีพของผู้ปกครอง", bFont, PdfBrushes.Black, new PointF(w, x17 += 20));
            graphics17.DrawString("6.1 รับจ้าง จำนวน " + studata.Count(x => x.parentoccupation == "รับจ้าง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "รับจ้าง")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.2 ค้าขาย จำนวน " + studata.Count(x => x.parentoccupation == "ค้าขาย") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "ค้าขาย")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.3 รับราชการ จำนวน " + studata.Count(x => x.parentoccupation == "รับราชการ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "รับราชการ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.4 เกษตรกร จำนวน " + studata.Count(x => x.parentoccupation == "เกษตรกร") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "เกษตรกร")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.5 ธุรกิจส่วนตัว จำนวน " + studata.Count(x => x.parentoccupation == "ธุรกิจส่วนตัว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "ธุรกิจส่วนตัว")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.6 แม่บ้าน จำนวน " + studata.Count(x => x.parentoccupation == "แม่บ้าน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "แม่บ้าน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.7 อื่นๆ จำนวน " + studata.Count(x => x.parentoccupation == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.การเดินทางมาโรงเรียน", bFont, PdfBrushes.Black, new PointF(w, x17 += 20));
            graphics17.DrawString("7.1 ผู้ปกครองมาส่ง จำนวน " + studata.Count(x => x.travelstyle == "ผู้ปกครองมาส่ง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "ผู้ปกครองมาส่ง")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.2 รถโดยสารประจำทาง จำนวน " + studata.Count(x => x.travelstyle == "รถโดยสารประจำทาง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถโดยสารประจำทาง")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.3 รถจักรยานยนต์ จำนวน " + studata.Count(x => x.travelstyle == "รถจักรยานยนต์") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถจักรยานยนต์")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.4 รถโรงเรียน จำนวน " + studata.Count(x => x.travelstyle == "รถโรงเรียน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถโรงเรียน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.5 รถยนต์ จำนวน " + studata.Count(x => x.travelstyle == "รถยนต์") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถยนต์")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.6 รถจักรยาน จำนวน " + studata.Count(x => x.travelstyle == "รถจักรยาน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถจักรยาน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.7 เดิน จำนวน " + studata.Count(x => x.travelstyle == "เดิน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "เดิน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.8 อื่นๆ จำนวน " + studata.Count(x => x.travelstyle == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));

            PdfPage page18 = section.Pages.Add();
            PdfGraphics graphics18 = page18.Graphics;
            int x18 = 0;
            graphics18.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics18.DrawString("ข้อคิดเห็นและข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(w1, x18 += 20));
            graphics18.DrawString("ผู้ปกครองได้ให้ข้อคิดเห็นและข้อเสนอแนะดังนี้", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("1.ต้องการให้โรงเรียนดูแลเรื่องพฤติกรรมของนักเรียน และเรื่องทุนการศึกษานองนักเรียน", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("2.โรงเรียนมีกิจกรรมมากกลัวนักเรียนเรียนไม่ทัน และเรื่องทุนการศึกษานองนักเรียน", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("3.มีการสื่อสารกับผู้ปกครองบ่อย ๆ ", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("4.อยากให้มีโครงการเยี่ยมบ้าน เพราะครูจะได้รู้ความเป็นอยู่ของนักเรียน", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("5.ควรดูแลนักเรียนทั้งด้านความประพฤติ ด้านคุณธรรม และด้านการเรียน", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("6.ถ้ามีกิจกรรมการแข่งขั้นภายในโรงเรียน โรงเรียนควรจัดทำเกียรติบัตรมอบให้นักเรียนทุกคนที่เข้า", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("ร่วมแข่งขัน", tFont, PdfBrushes.Black, new PointF(w1, x18 += 20));

            graphics18.DrawString("ข้อเสนอแนะเพิ่มเติมจากครูที่ปรึกษา", bFont, PdfBrushes.Black, new PointF(w1, x18 += 20));
            graphics18.DrawString("1.กิจกรรมการเยี่ยมบ้านนักเรียนควรทำอย่างต่อเนื่องทุกปี", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("2.ครูที่ปรึกษาควรติดตามนักเรียนในปีการศึกษาต่อไป", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("3.เมื่อนักเรียนในที่ปรึกษามีปัญหาในเรื่องต่าง ๆ ควรแจ้งให้รับทราบด้วย", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));


            PdfPage page19 = section.Pages.Add();
            PdfGraphics graphics19 = page19.Graphics;
            int x19 = 0;
            graphics19.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics19.DrawString("เอกสารภาคผนวก", BFont, PdfBrushes.Black, new PointF(200, x19 += 20));
            graphics19.DrawString("เอกสารที่แนบรูปเล่มรายงานมีดังนี้", bFont, PdfBrushes.Black, new PointF(w1, x19 += 20));
            graphics19.DrawString("1.รูปภาพการดำเนินงานออกเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w, x19 += 20));
            graphics19.DrawString("2.แบบรายงานข้อมูลประกอบการเยี่ยมบ้านนักเรียน", tFont, PdfBrushes.Black, new PointF(w, x19 += 20));

            ////รูปภาพรายบุคคล
            ///
            int n = 1;
            foreach (var s in studata)
            {
                PdfPage page20 = section.Pages.Add();
                PdfGraphics graphics20 = page20.Graphics;
                int x20 = 0;
                int maxWidth = 432;
                int maxHeight = 288;
                var newHeight = 0;
                var newWidth = 0;

                graphics20.DrawString("รูปภาพการดำเนินงานออกเยี่ยมบ้าน", bFont, PdfBrushes.Black, new RectangleF(xx, x20 += 20, ww1, hh1), format1);
                graphics20.DrawString("ชื่อ" + s.titleId + "" + s.s_fname + " " + s.s_lname + " " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " เลขที่ " + n, tFont, PdfBrushes.Black, new RectangleF(xx, x20 += 20, ww1, hh1), format1);
                graphics20.DrawString("ที่อยู่ บ้านเลขที่ " + s.housenumber + " หมู่ " + s.Moo + " หมู่บ้าน " + s.village + " ถนน " + s.road + " หมู่ " + s.Moo + " ซอย " + s.alley, ttFont, PdfBrushes.Black, new RectangleF(xx, x20 += 20, ww1, hh1), format1);
                graphics20.DrawString("ตำบล " + s.Subdistricts.name_in_thai + "อำเภอ " + s.Districts.name_in_thai + " จังหวัด " + s.Provinces.name_in_thai + " รหัสไปรษณีย์ " + s.s_zipcode, ttFont, PdfBrushes.Black, new RectangleF(xx, x20 += 20, ww1, hh1), format1);
                if (s.PhotoUrl1 != null)
                {
                    //รูปในบ้าน
                    try
                    {
                        string pathpic1_1 = _env.WebRootPath + "/Uploads/visit/" + HttpContext.Session.GetString("s_code") + "/" + s.PhotoUrl1;
                        FileStream imageStream1_1 = new FileStream(pathpic1_1, FileMode.Open, FileAccess.Read);
                        PdfBitmap image1_1 = new PdfBitmap(imageStream1_1);
                        //var ratio = (float)maxHeight / (float)originalHeight;
                        var ratio = (double)image1_1.Width / (double)image1_1.Height;
                        if (image1_1.Height > image1_1.Width)
                        {
                            newHeight = maxHeight;
                            newWidth = (int)(ratio * newHeight);
                        }
                        else
                        {
                            newWidth = maxWidth;
                            newHeight = (int)(newWidth / ratio);
                        }
                        graphics20.DrawImage(image1_1, new RectangleF(w1 + 20, x20 += 20, newWidth, newHeight));
                        graphics20.DrawString("รูปภาพที่ 1", tFont, PdfBrushes.Black, new PointF(240, x20 += newHeight));
                    }
                    catch
                    {
                        graphics20.DrawString("รูปภาพที่ 1 มีปัญหากรุณาตรวจสอบ", tFont, PdfBrushes.Black, new PointF(240, x20 += newHeight));
                        graphics20.DrawString("รูปภาพที่ 1", tFont, PdfBrushes.Black, new PointF(240, x20 += newHeight));
                    }

                }
                else
                {
                    graphics20.DrawString("-ไม่พบรูปภาพการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w, x20 += 20));
                }
                if (s.PhotoUrl2 != null)
                {
                    try
                    {
                        //รูปนอกบ้าน
                        string pathpic1_2 = _env.WebRootPath + "/Uploads/visit/" + HttpContext.Session.GetString("s_code") + "/" + s.PhotoUrl2;
                        FileStream imageStream1_2 = new FileStream(pathpic1_2, FileMode.Open, FileAccess.Read);
                        PdfBitmap image1_2 = new PdfBitmap(imageStream1_2);
                        var ratio = (double)image1_2.Width / (double)image1_2.Height;
                        if (image1_2.Height > image1_2.Width)
                        {
                            newHeight = maxHeight;
                            newWidth = (int)(ratio * newHeight);
                        }
                        else
                        {
                            newWidth = maxWidth;
                            newHeight = (int)(newWidth / ratio);
                        }
                        graphics20.DrawImage(image1_2, new RectangleF(w1 + 20, x20 += 20, newWidth, newHeight));
                        graphics20.DrawString("รูปภาพที่ 2", tFont, PdfBrushes.Black, new PointF(240, x20 + newHeight + 10));
                    }
                    catch
                    {
                        graphics20.DrawString("รูปภาพที่ 2 มีปัญหากรุณาตรวจสอบ", tFont, PdfBrushes.Black, new PointF(240, x20 + newHeight + 10));
                        graphics20.DrawString("รูปภาพที่ 2", tFont, PdfBrushes.Black, new PointF(240, x20 + newHeight + 10));
                    }

                }
                else
                {
                    graphics20.DrawString("-ไม่พบรูปภาพการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w, x20 += 20));
                }
                if (s.PhotoUrl3 != null)
                {
                    PdfPage page21 = section.Pages.Add();
                    PdfGraphics graphics21 = page21.Graphics;
                    int x20_3 = 0;


                    graphics21.DrawString("รูปภาพอื่นๆ", bFont, PdfBrushes.Black, new RectangleF(xx, x20_3 += 20, ww1, hh1), format1);


                    try
                    {
                        //รูปนอกบ้าน
                        string pathpic1_3 = _env.WebRootPath + "/Uploads/visit/" + HttpContext.Session.GetString("s_code") + "/" + s.PhotoUrl3;
                        FileStream imageStream1_3 = new FileStream(pathpic1_3, FileMode.Open, FileAccess.Read);
                        PdfBitmap image1_3 = new PdfBitmap(imageStream1_3);
                        var ratio = (double)image1_3.Width / (double)image1_3.Height;
                        if (image1_3.Height > image1_3.Width)
                        {
                            newHeight = maxHeight;
                            newWidth = (int)(ratio * newHeight);
                        }
                        else
                        {
                            newWidth = maxWidth;
                            newHeight = (int)(newWidth / ratio);
                        }
                        graphics21.DrawImage(image1_3, new RectangleF(w1 + 20, x20_3 += 20, newWidth, newHeight));
                        graphics21.DrawString("รูปภาพที่ 3", tFont, PdfBrushes.Black, new PointF(240, x20_3 + newHeight + 10));
                    }
                    catch
                    {
                        graphics21.DrawString("รูปภาพที่ 3 มีปัญหากรุณาตรวจสอบ", tFont, PdfBrushes.Black, new PointF(240, x20_3 + newHeight + 10));
                        graphics21.DrawString("รูปภาพที่ 3", tFont, PdfBrushes.Black, new PointF(240, x20_3 + newHeight + 10));
                    }

                }
                n += 1;
            }
            string pathpic2 = _env.WebRootPath + "/img/check.png";
            FileStream imageStream2 = new FileStream(pathpic2, FileMode.Open, FileAccess.Read);
            PdfBitmap image2 = new PdfBitmap(imageStream2);

            string pathpic3 = _env.WebRootPath + "/img/eri.png";
            FileStream imageStream3 = new FileStream(pathpic3, FileMode.Open, FileAccess.Read);
            PdfBitmap image3 = new PdfBitmap(imageStream3);
            int nn = 1;
            if (cb1 == "1")
            {
                foreach (var s in studata)
                {

                    PdfPage page20 = section.Pages.Add();
                    PdfGraphics graphics20 = page20.Graphics;
                    int x20 = 0;
                    graphics20.DrawString("แบบรายงานข้อมูลประกอบการเยี่ยมบ้านนักเรียน", bFont, PdfBrushes.Black, new PointF(140, x20 += 20));
                    graphics20.DrawString("งานระบบดูแลช่วยเหลือนักเรียน กลุ่มกิจการนักเรียน " + sqldatasetting.s_name, bFont, PdfBrushes.Black, new PointF(100, x20 += 20));
                    graphics20.DrawString("1.ข้อมูลส่วนตัว ", bFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("1.1 ชื่อ-สกุล " + s.titleId + "" + s.s_fname + " " + s.s_lname + " ชื่อเล่น " + s.nickname + " ชั้น " + s.s_floor + " ห้อง " + s.room_id + "เลขที่ " + nn, tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("1.2 วัน/เดือน/ปี เกิด " + s.birthday + " เชื้อชาติ " + s.ethnicity + " สัญชาติ " + s.nationality + " ศาสนา " + s.religion + " หมู่โลหิต " + s.blood, tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("เลขที่บัตรประชาชน " + s.Idcard + " เบอร์โทรศัทพ์ " + s.Student.s_tel, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("1.3 ชื่อ-สกุล บิดา " + s.fathername + " เลขบัตรประชาชน " + s.fatheridcard, tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("อาชีพ " + s.fatheroccupation + " รายได้ " + s.fatherincome + " บาท/เดือน วุฒิการศึกษา " + s.fatherqualification, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("ชื่อ-สกุล บิดา " + s.mothername + " เลขบัตรประชาชน " + s.motheridcard, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("อาชีพ " + s.motheroccupation + " รายได้ " + s.motherincome + " บาท/เดือน วุฒิการศึกษา " + s.motherqualification, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("สถานภาพของบิดา-มารดา(ตอบเพียง 1 ข้อ)", tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 60, x20 += 20, 15, 15));
                    if (s.parentalstatus == "อยู่ด้วยกัน") { graphics20.DrawImage(image2, new RectangleF(w1 + 62, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่ด้วยกัน", tFont, PdfBrushes.Black, new PointF(w1 + 80, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 160, x20, 15, 15));
                    if (s.parentalstatus == "แยกกันอยู่") { graphics20.DrawImage(image2, new RectangleF(w1 + 162, x20 - 2, 12, 12)); }
                    graphics20.DrawString("แยกกันอยู่", tFont, PdfBrushes.Black, new PointF(w1 + 180, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 260, x20, 15, 15));
                    if (s.parentalstatus == "หย่าร้าง") { graphics20.DrawImage(image2, new RectangleF(w1 + 262, x20 - 2, 12, 12)); }
                    graphics20.DrawString("หย่าร้าง", tFont, PdfBrushes.Black, new PointF(w1 + 280, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 360, x20, 15, 15));
                    if (s.parentalstatus == "บิดาเสียชีวิต") { graphics20.DrawImage(image2, new RectangleF(w1 + 362, x20 - 2, 12, 12)); }
                    graphics20.DrawString("บิดาเสียชีวิต", tFont, PdfBrushes.Black, new PointF(w1 + 380, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 60, x20 += 20, 15, 15));
                    if (s.parentalstatus == "มารดาเสียชีวิต") { graphics20.DrawImage(image2, new RectangleF(w1 + 62, x20 - 2, 12, 12)); }
                    graphics20.DrawString("มารดาเสียชีวิต", tFont, PdfBrushes.Black, new PointF(w1 + 80, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 160, x20, 15, 15));
                    if (s.parentalstatus == "ทั้งบิดามารดาเสียชีวิต") { graphics20.DrawImage(image2, new RectangleF(w1 + 162, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ทั้งบิดามารดาเสียชีวิต", tFont, PdfBrushes.Black, new PointF(w1 + 180, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 280, x20, 15, 15));
                    if (s.parentalstatus == "อื่นๆ") { graphics20.DrawImage(image2, new RectangleF(w1 + 282, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อื่น ระบุ " + s.parentaltext, tFont, PdfBrushes.Black, new PointF(w1 + 300, x20 - 2));
                    graphics20.DrawString("ชื่อ-สกุล ผู้ปกครอง " + s.parentname + " เบอร์โทรศัทพ์ " + s.parenttel, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 350, x20, 15, 15));
                    if (s.parentcheck == true) { graphics20.DrawImage(image2, new RectangleF(w1 + 352, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ไม่มีผู้ปกครอง", tFont, PdfBrushes.Black, new PointF(w1 + 380, x20));
                    graphics20.DrawString("เลขที่บัตรประชาชน " + s.parentidcard, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("ความสัมพันธ์ของผู้ปกครองกับนักเรียน " + s.parentrelationship + " อาชีพ " + s.parentoccupation + " การศึกษา " + s.parentqualification, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("1.3 สุขภาพ ", tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));

                    ///สุขภาพ
                    ///
                    int xh = 0;
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    xh = x20; ;
                    graphics20.DrawString("ร่างกายสมบูรณ์แข็งแรง", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    graphics20.DrawString("มีโรคประจำตัว", tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 300, x20, 15, 15));
                    graphics20.DrawString("มีภาวะทุพโภชนาการ", tFont, PdfBrushes.Black, new PointF(w1 + 320, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    graphics20.DrawString("ป่วยเป็นโรคร้ายแรง/เรื้อรัง", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    graphics20.DrawString("สมรรถภาพทางร่างการต่ำ", tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 300, x20, 15, 15));
                    graphics20.DrawString("มีความบกพร่องทางการเรียนรู้", tFont, PdfBrushes.Black, new PointF(w1 + 320, x20 - 2));
                    string[] he = s.health.ToString().Split(',');

                    foreach (var hh in he)
                    {
                        if (hh == "1") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, xh, 12, 12)); }
                        if (hh == "2") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, xh, 12, 12)); }
                        if (hh == "3") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, xh, 12, 12)); }
                        if (hh == "4") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, xh + 20, 12, 12)); }
                        if (hh == "5") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, xh + 20, 12, 12)); }
                        if (hh == "6") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, xh + 20, 12, 12)); }
                    }




                    graphics20.DrawString("1.4 ปัจจุบันนักเรียนพักอาศัยอยู่ที่ บ้านเลขที่ " + s.housenumber + " หมู่ที่ " + s.Moo + " หมู่บ้าน " + s.village, tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("ถนน " + s.road + " ซอย " + s.alley + " แขวง/ตำบล " + s.Subdistricts.name_in_thai, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("เขต/อำเภอ " + s.Districts.name_in_thai + " จังหวัด " + s.Provinces.name_in_thai + " รหัสไปรษณีย์ " + s.s_zipcode, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("นักเรียนพักอาศัยอยู่กับ (ตอบเพียง 1 ข้อ) ", tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));

                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.live == "อยู่กับบิดาและมารดา") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับบิดาและมารดา", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    if (s.live == "อยู่กับบิดา") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับบิดา", tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 300, x20, 15, 15));
                    if (s.live == "อยู่กับมารดา") { graphics20.DrawImage(image2, new RectangleF(w1 + 302, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับมารดา", tFont, PdfBrushes.Black, new PointF(w1 + 320, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับพี่/น้อง (ไม่ได้อยู่กับบิดา มารดา)", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 230, x20, 15, 15));
                    if (s.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") { graphics20.DrawImage(image2, new RectangleF(w1 + 232, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)", tFont, PdfBrushes.Black, new PointF(w1 + 250, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("พักอยู่คนเดียว (เช่าหอพัก/บ้านเช่า)", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 230, x20, 15, 15));
                    if (s.live == "อยู่กับเพื่อน/คนรู้จัก") { graphics20.DrawImage(image2, new RectangleF(w1 + 232, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับเพื่อน/คนรู้จัก", tFont, PdfBrushes.Black, new PointF(w1 + 250, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.live == "อื่นๆ") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อื่นๆ " + s.livetxt, tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));


                    graphics20.DrawString("2.สภาพแวดล้อมที่พักอาศัยและครอบครัว ", bFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("2.1 บ้านที่พักอาศัยเป็นของ ", tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 120, x20, 15, 15));
                    if (s.residenceof == "ตนเอง(พ่อแม่)") { graphics20.DrawImage(image2, new RectangleF(w1 + 122, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ตนเอง(พ่อแม่)", tFont, PdfBrushes.Black, new PointF(w1 + 140, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 220, x20, 15, 15));
                    if (s.residenceof == "บ้านเช่า") { graphics20.DrawImage(image2, new RectangleF(w1 + 222, x20 - 2, 12, 12)); }
                    graphics20.DrawString("บ้านเช่า", tFont, PdfBrushes.Black, new PointF(w1 + 240, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 320, x20, 15, 15));
                    if (s.residenceof == "อาศัยอยู่กับบุคคลอื่น") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อาศัยอยู่กับบุคคลอื่น", tFont, PdfBrushes.Black, new PointF(w1 + 340, x20 - 2));

                    graphics20.DrawString("2.2 ลักษณะบ้าน ", tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 80, x20, 15, 15));
                    if (s.housestyle == "บ้านไม้ชั้นเดียว") { graphics20.DrawImage(image2, new RectangleF(w1 + 82, x20 - 2, 12, 12)); }
                    graphics20.DrawString("บ้านไม้ชั้นเดียว", tFont, PdfBrushes.Black, new PointF(w1 + 100, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    if (s.housestyle == "บ้านปูนชั้นเดียว") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, x20 - 2, 12, 12)); }
                    graphics20.DrawString("บ้านปูนชั้นเดียว", tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 260, x20, 15, 15));
                    if (s.housestyle == "ใต้ถุนสูง") { graphics20.DrawImage(image2, new RectangleF(w1 + 262, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ใต้ถุนสูง", tFont, PdfBrushes.Black, new PointF(w1 + 280, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 320, x20, 15, 15));
                    if (s.housestyle == "ไม้สองชั้น") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ไม้สองชั้น", tFont, PdfBrushes.Black, new PointF(w1 + 340, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 380, x20, 15, 15));
                    if (s.housestyle == "ปูนชั้นล่างไม้ชั้นบน") { graphics20.DrawImage(image2, new RectangleF(w1 + 382, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ปูนชั้นล่างไม้ชั้นบน", tFont, PdfBrushes.Black, new PointF(w1 + 400, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 80, x20 += 20, 15, 15));
                    if (s.housestyle == "ปูนสองชั้น") { graphics20.DrawImage(image2, new RectangleF(w1 + 82, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ปูนสองชั้น", tFont, PdfBrushes.Black, new PointF(w1 + 100, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    if (s.housestyle == "อื่นๆ") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อื่นๆ " + s.housestyletxt, tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));


                    graphics20.DrawString("2.3 ระยะทางระหว่างบ้านไปโรงเรียน(ไป/กลับ) " + s.distance + " กิโลเมตร ใช้เวลาเดินทาง " + s.timedistance + " ชั่วโมง/นาที", tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("การเดินทางของนักเรียนไปโรงเรียน (ตอบเพียง 1 ข้อ)", tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.travelstyle == "ผู้ปกครองมาส่ง") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ผู้ปกครองมาส่ง", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 120, x20, 15, 15));
                    if (s.travelstyle == "รถโดยสารประจำทาง") { graphics20.DrawImage(image2, new RectangleF(w1 + 122, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถโดยสารประจำทาง", tFont, PdfBrushes.Black, new PointF(w1 + 140, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 230, x20, 15, 15));
                    if (s.travelstyle == "รถจักรยานยนต์") { graphics20.DrawImage(image2, new RectangleF(w1 + 232, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถจักรยานยนต์", tFont, PdfBrushes.Black, new PointF(w1 + 250, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 320, x20, 15, 15));
                    if (s.travelstyle == "รถโรงเรียน") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถโรงเรียน", tFont, PdfBrushes.Black, new PointF(w1 + 340, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.travelstyle == "รถยนต์") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถยนต์", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 120, x20, 15, 15));
                    if (s.travelstyle == "รถจักรยาน") { graphics20.DrawImage(image2, new RectangleF(w1 + 122, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถจักรยาน", tFont, PdfBrushes.Black, new PointF(w1 + 140, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 230, x20, 15, 15));
                    if (s.travelstyle == "เดิน") { graphics20.DrawImage(image2, new RectangleF(w1 + 232, x20 - 2, 12, 12)); }
                    graphics20.DrawString("เดิน", tFont, PdfBrushes.Black, new PointF(w1 + 250, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 320, x20, 15, 15));
                    if (s.travelstyle == "อื่นๆ") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อื่นๆ " + s.travelstyletxt, tFont, PdfBrushes.Black, new PointF(w1 + 340, x20 - 2));
                    graphics20.DrawString("ค่าเดินทาง(ไป-กลับ) " + s.pricetypetravel + " บาท", tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));



                    ///หน้า 2
                    ///
                    PdfPage page21 = section.Pages.Add();
                    PdfGraphics graphics21 = page21.Graphics;
                    int x21 = 0;
                    graphics21.DrawString("2.4 สภาพแวดล้อมของบ้าน", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.environment == "ดี") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ดี", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 120, x21, 15, 15));
                    if (s.environment == "พอใช้") { graphics21.DrawImage(image2, new RectangleF(w1 + 122, x21 - 2, 12, 12)); }
                    graphics21.DrawString("พอใช้", tFont, PdfBrushes.Black, new PointF(w1 + 140, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 230, x21, 15, 15));
                    if (s.environment == "ไม่ดี") { graphics21.DrawImage(image2, new RectangleF(w1 + 232, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่ดี", tFont, PdfBrushes.Black, new PointF(w1 + 250, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 320, x21, 15, 15));
                    if (s.environment == "ควรปรับปรุง") { graphics21.DrawImage(image2, new RectangleF(w1 + 322, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ควรปรับปรุง " + s.travelstyletxt, tFont, PdfBrushes.Black, new PointF(w1 + 340, x21 - 2));
                    graphics21.DrawString("2.5 สมาชิกในครอบครัวนักเรียนสนิทสนมกับใครมากที่สุด", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.intimate == "พ่อ") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("พ่อ", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 120, x21, 15, 15));
                    if (s.intimate == "แม่") { graphics21.DrawImage(image2, new RectangleF(w1 + 122, x21 - 2, 12, 12)); }
                    graphics21.DrawString("แม่", tFont, PdfBrushes.Black, new PointF(w1 + 140, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 230, x21, 15, 15));
                    if (s.intimate == "พี่สาว") { graphics21.DrawImage(image2, new RectangleF(w1 + 232, x21 - 2, 12, 12)); }
                    graphics21.DrawString("พี่สาว", tFont, PdfBrushes.Black, new PointF(w1 + 250, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 320, x21, 15, 15));
                    if (s.intimate == "พี่ชาย") { graphics21.DrawImage(image2, new RectangleF(w1 + 322, x21 - 2, 12, 12)); }
                    graphics21.DrawString("พี่ชาย ", tFont, PdfBrushes.Black, new PointF(w1 + 340, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.intimate == "น้องสาว") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("น้องสาว", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 120, x21, 15, 15));
                    if (s.intimate == "น้องชาย") { graphics21.DrawImage(image2, new RectangleF(w1 + 122, x21 - 2, 12, 12)); }
                    graphics21.DrawString("น้องชาย", tFont, PdfBrushes.Black, new PointF(w1 + 140, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 230, x21, 15, 15));
                    if (s.intimate == "อื่นๆ") { graphics21.DrawImage(image2, new RectangleF(w1 + 232, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อื่นๆ " + s.intimatetxt, tFont, PdfBrushes.Black, new PointF(w1 + 250, x21 - 2));
                    graphics21.DrawString("2.6 วิธีการที่ผู้ปกครองอบรมเลี้ยงดูนักเรียน", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.nurture == "อบอุ่น/มีเหตุผล/ให้เวลา") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อบอุ่น/มีเหตุผล/ให้เวลา", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 150, x21, 15, 15));
                    if (s.nurture == "เข้มงวดกวดขัน") { graphics21.DrawImage(image2, new RectangleF(w1 + 152, x21 - 2, 12, 12)); }
                    graphics21.DrawString("เข้มงวดกวดขัน", tFont, PdfBrushes.Black, new PointF(w1 + 170, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 250, x21, 15, 15));
                    if (s.nurture == "ตามใจ") { graphics21.DrawImage(image2, new RectangleF(w1 + 252, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ตามใจ", tFont, PdfBrushes.Black, new PointF(w1 + 270, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 340, x21, 15, 15));
                    if (s.nurture == "ใช้เหตุผล") { graphics21.DrawImage(image2, new RectangleF(w1 + 342, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ใช้เหตุผล ", tFont, PdfBrushes.Black, new PointF(w1 + 360, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.nurture == "ปล่อยปละละเลย") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ปล่อยปละละเลย", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 140, x21, 15, 15));
                    if (s.nurture == "อื่นๆ") { graphics21.DrawImage(image2, new RectangleF(w1 + 142, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อื่นๆ " + s.nurturetxt, tFont, PdfBrushes.Black, new PointF(w1 + 160, x21 - 2));


                    graphics21.DrawString("2.7 การสนับสนุนด้านการเรียน (สอนการบ้าน/ให้เรียนพิเศษ/จัดหาสื่อ เครื่องมือเพื่อการเรียนรู้", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.support == "มี") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("มี", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 120, x21, 15, 15));
                    if (s.support == "ไม่มี(ระบุ)") { graphics21.DrawImage(image2, new RectangleF(w1 + 122, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่มี(ระบุ) " + s.supporttxt, tFont, PdfBrushes.Black, new PointF(w1 + 140, x21 - 2));

                    graphics21.DrawString("2.8 ทุนการศึกษาที่เคยได้รับ", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.capital == "ได้รับทุนโครงการ") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ได้รับทุนโครงการ " + s.capitaltxt + " จำนวนเงิน " + s.capitalprice + " บาท", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.capital == "ไม่เคยได้รับทุนการศึกษา") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่เคยได้รับทุนการศึกษา", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));

                    graphics21.DrawString("2.9 นักเรียนในความปกครองของท่านมีความสามารถพิเศษด้านใด", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.talent == "ไม่มีความสามารถพิเศษ") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่มีความสามารถพิเศษ", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 150, x21, 15, 15));
                    if (s.talent == "คณิตศาสตร์/วิทยาศาสตร์") { graphics21.DrawImage(image2, new RectangleF(w1 + 152, x21 - 2, 12, 12)); }
                    graphics21.DrawString("คณิตศาสตร์/วิทยาศาสตร์", tFont, PdfBrushes.Black, new PointF(w1 + 170, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 280, x21, 15, 15));
                    if (s.talent == "ด้านภาษา") { graphics21.DrawImage(image2, new RectangleF(w1 + 282, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ด้านภาษา", tFont, PdfBrushes.Black, new PointF(w1 + 300, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 350, x21, 15, 15));
                    if (s.talent == "ด้านดนตรี-นาฏศิลป์") { graphics21.DrawImage(image2, new RectangleF(w1 + 352, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ด้านดนตรี-นาฏศิลป์ ", tFont, PdfBrushes.Black, new PointF(w1 + 370, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.talent == "ด้านคอมพิวเตอร์") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ด้านคอมพิวเตอร์", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 140, x21, 15, 15));
                    if (s.talent == "ด้านกีฬา") { graphics21.DrawImage(image2, new RectangleF(w1 + 142, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ด้านกีฬา ", tFont, PdfBrushes.Black, new PointF(w1 + 160, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 200, x21, 15, 15));
                    if (s.talent == "อื่นๆ") { graphics21.DrawImage(image2, new RectangleF(w1 + 202, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อื่นๆ " + s.talenttxt, tFont, PdfBrushes.Black, new PointF(w1 + 220, x21 - 2));

                    graphics21.DrawString("2.10 ลักษณะการดำเนินชีวิตและกิจกรรมเมื่อนักเรียนอยู่ที่บ้านในเวลาว่าง", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.sparetime == "งานอดิเรก") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("งานอดิเรก", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 150, x21, 15, 15));
                    if (s.sparetime == "เล่นเกมส์") { graphics21.DrawImage(image2, new RectangleF(w1 + 152, x21 - 2, 12, 12)); }
                    graphics21.DrawString("เล่นเกมส์", tFont, PdfBrushes.Black, new PointF(w1 + 170, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 280, x21, 15, 15));
                    if (s.sparetime == "ดู TV") { graphics21.DrawImage(image2, new RectangleF(w1 + 282, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ดู TV", tFont, PdfBrushes.Black, new PointF(w1 + 300, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 350, x21, 15, 15));
                    if (s.sparetime == "หารายได้พิเศษ") { graphics21.DrawImage(image2, new RectangleF(w1 + 352, x21 - 2, 12, 12)); }
                    graphics21.DrawString("หารายได้พิเศษ", tFont, PdfBrushes.Black, new PointF(w1 + 370, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.sparetime == "เล่นกีฬา") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("เล่นกีฬา", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 100, x21, 15, 15));
                    if (s.sparetime == "ช่วยพ่อแม่ทำงาน") { graphics21.DrawImage(image2, new RectangleF(w1 + 102, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ช่วยพ่อแม่ทำงาน ", tFont, PdfBrushes.Black, new PointF(w1 + 120, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 200, x21, 15, 15));
                    if (s.sparetime == "ไม่ได้ช่วยพ่อแม่ทำงาน") { graphics21.DrawImage(image2, new RectangleF(w1 + 202, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่ได้ช่วยพ่อแม่ทำงาน ", tFont, PdfBrushes.Black, new PointF(w1 + 220, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.sparetime == "อื่นๆ") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อื่นๆ " + s.sparetimetxt, tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));

                    graphics21.DrawString("3.ข้อมูลทั่วไป", bFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawString("ความรับผิดชอบงานที่บ้าน " + s.housework, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));
                    graphics21.DrawString("ความรับผิดชอบด้านการเรียน " + s.academic, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));
                    graphics21.DrawString("ความประทับใจของพ่อแม่ " + s.impressed, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));
                    graphics21.DrawString("นักเรียนมีความสามารถพิเศษคือ " + s.talent1, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));
                    graphics21.DrawString("ต้องการให้โรงเรียนช่วยเหลือ " + s.help, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));


                    nn += 1;

                    //  this.AddFooter(section, "@Copyright 2007");
                }
            }

            //Save the document.

            //this.AddDocumentFooter(document, "@Copyright 2022");
            MemoryStream stream = new MemoryStream();

            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "รายงานการเยี่ยมบ้าน.pdf";
            fileStreamResult.FileDownloadName = namepdf;
            document.Close(true);
            return fileStreamResult;
            return View();
        }
        [SessionCheck]

        public async Task<IActionResult> printvisit4(string datepickerstart1, string cb1, string s_floor, int room_id)
        {
            // Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            int w = 65;
            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Provinces).Include(x => x.Districts).Include(x => x.Subdistricts).FirstOrDefaultAsync();
            var studata = await _context.visit.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == s_floor && x.room_id == room_id && x.year == datepickerstart1).OrderBy(x => x.s_code).Include(x => x.Student).Include(x => x.Provinces).Include(x => x.Districts).Include(x => x.Subdistricts).ToListAsync();
            var sqlacc = await _context.account.Where(x => x.s_floor == s_floor && x.room_id == room_id && x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToListAsync();
            var sqlstu = await _context.student.Where(x => x.s_floor == s_floor && x.room_id == room_id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
            var sqlsubdistricts = await _context.subdistricts.ToListAsync();
            var sqlprovinces = await _context.provinces.ToListAsync();
            int accsum = sqlstu.Count();
            decimal visitsum = studata.Count();

            if (datepickerstart1 == null)
            {
                Notify("กรุณาเลือกปีการศึกษาก่อน", notificationType: NotificationType.error);
                return View();
            }
            else
            {
                if (studata.Count(x => x.year == datepickerstart1) == 0)
                {
                    Notify("ไม่พบข้อมูลการเยี่ยมบ้านปีการศึกษา " + datepickerstart1, notificationType: NotificationType.error);
                    ViewBag.datetimesatrt1 = datepickerstart1;
                    return View();
                }

            }

            //ตราครุต
            string pathpic11 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream11 = new FileStream(pathpic11, FileMode.Open, FileAccess.Read);
            PdfBitmap image11 = new PdfBitmap(imageStream11);

            string pathpic1 = _env.WebRootPath + "/Uploads/logo/" + sqldatasetting.PhotoUrl;
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //ตั้งค่ากระดาษ
            PdfDocument document = new PdfDocument();
            document.PageSettings.Size = PdfPageSize.A4;



            // PdfPageSettings setting = new PdfPageSettings(new SizeF(900,400), PdfPageOrientation.Landscape, 20f, 50f, 20f, 50f);
            // document.PageSettings = setting;



            string pathpdf = _env.WebRootPath + "/Uploads/t1.pdf";
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";



            Stream fontStreampdf = new FileStream(System.IO.Path.Combine(pathpdf), FileMode.Open, FileAccess.Read);
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 14, PdfFontStyle.Regular);

            int xx = 10;

            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 200;
            int ww3 = 250;
            PdfPage page1 = document.Pages.Add(); PdfPage page2 = document.Pages.Add(); PdfPage page3 = document.Pages.Add(); PdfPage page4 = document.Pages.Add();
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;
            //หน้าปก
            PdfGraphics graphics1 = page1.Graphics;
            graphics1.DrawImage(image1, new RectangleF(w + 170, 0, 60, 70));
            graphics1.DrawString("รายงานผลการเยี่ยมบ้านนักเรียน", BFont, PdfBrushes.Black, new RectangleF(xx, 70, ww1, hh1), format1);
            graphics1.DrawString("ปีการศึกษา " + sqldatasetting.s_year, BFont, PdfBrushes.Black, new RectangleF(xx, 90, ww1, hh1), format1);
            graphics1.DrawString("ชั้นมัธยมศึกษาปีที่ " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, BFont, PdfBrushes.Black, new RectangleF(xx, 110, ww1, hh1), format1);
            graphics1.DrawString("โดย", BFont, PdfBrushes.Black, new RectangleF(xx, 230, ww1, hh1), format1);


            int w1 = 30;
            int x = 170;
            int y = 250;
            int z = 0;
            string nameacc = "";
            foreach (var acc in sqlacc)
            {
                if (z > 0)
                {
                    nameacc += " และ ";
                }
                nameacc += acc.Fullname;

                //graphics1.DrawString(acc.Fullname, BFont, PdfBrushes.Black, new PointF(x + 40, y += 20));
                graphics1.DrawString(acc.Fullname, BFont, PdfBrushes.Black, new RectangleF(xx, y += 20, ww1, hh1), format1);
                graphics1.DrawString("ครูที่ปรึกษา", BFont, PdfBrushes.Black, new RectangleF(xx, y += 20, ww1, hh1), format1);

                z += 1;
            }
            graphics1.DrawString("งานระบบดูแลช่วยเหลือนักเรียน", BFont, PdfBrushes.Black, new RectangleF(xx, 670, ww1, hh1), format1);
            graphics1.DrawString(sqldatasetting.s_name, BFont, PdfBrushes.Black, new RectangleF(xx, 690, ww1, hh1), format1);
            graphics1.DrawString(sqldatasetting.Affiliation, BFont, PdfBrushes.Black, new RectangleF(xx, 710, ww1, hh1), format1);


            ///คำนำ
            ///
            // PdfPage page2 = pa.Add();

            int x2 = 0;
            //หน้าที่ 2 บันทึกข้อความ
            PdfGraphics graphics2 = page2.Graphics;
            graphics2.DrawImage(image11, new RectangleF(w1, 0, 60, 60));
            //Draw the text
            graphics2.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics2.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w1, 65));
            graphics2.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics2.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w1, 85));
            graphics2.DrawString("วันที่       เดือน                           พ.ศ.", tFont, PdfBrushes.Black, new PointF(240, 85));
            graphics2.DrawString("เรื่อง รายงานผลการออกเยี่ยมบ้านนักเรียน ปีการศึกษา " + sqldatasetting.s_year, bFont, PdfBrushes.Black, new PointF(w1, 105));
            graphics2.DrawString("เรียน ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(w1, 135));

            graphics2.DrawString("ตามที่" + sqldatasetting.s_name + " แต่งตั้งข้าพเจ้า " + nameacc, tFont, PdfBrushes.Black, new PointF(w1 + 60, 155));
            //int accsum = sqlstu.Count();
            graphics2.DrawString("เป็นครูที่ปรึกษา ชั้น " + sqlacc.FirstOrDefault().s_floor + "/" + sqlacc.FirstOrDefault().room_id + " มีนักเรียนในที่ปรึกษาจำนวน " + accsum + " คน และตามที่งานระบบช่วยเหลือนักเรียนมี", tFont, PdfBrushes.Black, new PointF(w1, 175));
            graphics2.DrawString("โครงการเยี่ยมบ้านนักเรียน โดยกำหนดให้ครูที่ปรึกษา ให้ปฏิบัติกิจกรรมเยี่ยมบ้านนักเรียนในความปกครอง", tFont, PdfBrushes.Black, new PointF(w1, 195));
            graphics2.DrawString("โดยมีจุดมุ่งหมายเพื่อสร้างความสัมพันธ์และความเข้าใจที่ดี ระหว่างผู้ปกครอง กับครูและโรงเรียน และเพื่อ", tFont, PdfBrushes.Black, new PointF(w1, 215));
            graphics2.DrawString("รวมพลังขับเคลื่อนระบบดูแลช่วยเหลือนักเรียนให้มีประสิทธิภาพและยั่งยืนต่อไป ทำให้ครูที่ปรึกษานำข้อมูลที่ได้", tFont, PdfBrushes.Black, new PointF(w1, 235));
            graphics2.DrawString("รับทราบจากการออกเยี่ยมบ้านนักเรียนนำมาดูแล ช่วยเหลือ ส่งเสริม สนับสนุน พัฒนาผู้เรียนตาม", tFont, PdfBrushes.Black, new PointF(w1, 255));
            graphics2.DrawString("ระบบการดูแลช่วยเหลือนักเรียนนั้น", tFont, PdfBrushes.Black, new PointF(w1, 275));
            graphics2.DrawString("บัดนี้ การออกเยี่ยมบ้านนักเรียนในที่ปรึกษา ตามโครงการเยี่ยมบ้านนักเรียนดังกว่าว ได้ดำเนินการ", tFont, PdfBrushes.Black, new PointF(w1 + 60, 295));
            graphics2.DrawString("เสร็จเรียบร้อยแล้ว จึงรายงานผลการดำเนินการเยี่ยมบ้านนักเรียน ดังรายละเอียดที่แนบมาพร้อมนี้", tFont, PdfBrushes.Black, new PointF(w1, 315));
            graphics2.DrawString("จึงเรียนมาเพื่อโปรดทราบ", tFont, PdfBrushes.Black, new PointF(w1 + 60, 335));
            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(xx, 380, ww2, hh1), format1);
            graphics2.DrawString("(" + sqlacc[0].Fullname + ")", tFont, PdfBrushes.Black, new RectangleF(xx, 400, ww2, hh1), format1);
            graphics2.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(xx, 420, ww2, hh1), format1);
            if (sqlacc.Count > 1)
            {
                graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(260, 380, ww2, hh1), format1);
                graphics2.DrawString("(" + sqlacc[1].Fullname + ")", tFont, PdfBrushes.Black, new RectangleF(260, 400, ww2, hh1), format1);
                graphics2.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(260, 420, ww2, hh1), format1);
            }
            int x1 = 500;
            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(xx, 450, ww2, hh1), format1);
            graphics2.DrawString("  (                                               )", tFont, PdfBrushes.Black, new RectangleF(xx, 470, ww2, hh1), format1);
            graphics2.DrawString("หัวหน้าระดับ " + sqlacc.FirstOrDefault().s_floor, tFont, PdfBrushes.Black, new RectangleF(xx, 490, ww2, hh1), format1);

            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(260, 450, ww3, hh1), format1);
            graphics2.DrawString("  (                                              )", tFont, PdfBrushes.Black, new RectangleF(260, 470, ww3, hh1), format1);
            graphics2.DrawString("หัวหน้างานระบบดูแลช่วยเหลือนักเรียน", tFont, PdfBrushes.Black, new RectangleF(260, 490, ww3, hh1), format1);

            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(xx, 520, ww2, hh1), format1);
            graphics2.DrawString("(" + sqldatasetting.name1 + ")", tFont, PdfBrushes.Black, new RectangleF(xx, 540, ww2, hh1), format1);
            graphics2.DrawString(sqldatasetting.titlename1, tFont, PdfBrushes.Black, new RectangleF(xx, 560, ww2, hh1), format1);

            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(260, 520, ww3, hh1), format1);
            graphics2.DrawString("(" + sqldatasetting.name2 + ")", tFont, PdfBrushes.Black, new RectangleF(260, 540, ww3, hh1), format1);
            graphics2.DrawString(sqldatasetting.titlename2, tFont, PdfBrushes.Black, new RectangleF(260, 560, ww3, hh1), format1);


            graphics2.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new RectangleF(xx, 700, ww1, hh1), format1);
            graphics2.DrawString("(" + sqldatasetting.nameboss + ")", tFont, PdfBrushes.Black, new RectangleF(xx, 720, ww1, hh1), format1);
            graphics2.DrawString("ผู้อำนวยการ" + sqldatasetting.s_name, tFont, PdfBrushes.Black, new RectangleF(xx, 740, ww1, hh1), format1);




            ///หน้า 3 คำนำ
            ///
            // PdfPage page3 = p.Add();
            PdfGraphics graphics3 = page3.Graphics;
            graphics3.DrawString("ก", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics3.DrawString("คำนำ", BFont, PdfBrushes.Black, new PointF(230, 20));
            graphics3.DrawString("รายงานการเยี่ยมบ้านนักเรียน มีจุดมุ่งหมายเพื่อรวบรวมผลการปฏิบัติงานของครูที่ปรึกษาสายชั้น", tFont, PdfBrushes.Black, new PointF(w1 + 60, 50));
            graphics3.DrawString(sqlacc[0].s_floor + "/" + sqlacc[0].room_id + " ประจำปีการศึกษา " + sqldatasetting.s_year + " เพื่อใช้เป็นแนวทางในการพัฒนางานในครั้งต่อๆไป", tFont, PdfBrushes.Black, new PointF(w1, 70));
            graphics3.DrawString("รายงานการเยี่ยมบ้านเล่มนี้ ประกอบด้วย ข้อเสนอแนะ/ความคิดเห็นของผู้อำนวยการ ", tFont, PdfBrushes.Black, new PointF(w1 + 60, 90));
            graphics3.DrawString("รองผู้อำนวยการกลุ่มบริหารทั่วไป หัวหน้ากิจการนักเรียน หัวหน้างานระบบดูแลช่วยเหลือนักเรียน", tFont, PdfBrushes.Black, new PointF(w1, 110));
            graphics3.DrawString("และหัวหน้าสายชั้น " + sqldatasetting.s_name + " เหตุผลของการเยี่ยมบ้าน วัตถุประสงค์ เป้าหมาย แนวคิดหลัก", tFont, PdfBrushes.Black, new PointF(w1, 130));
            graphics3.DrawString("ผลการดำเนินงานการเยี่ยมบ้านนักเรียน อุปสรรค/ปัญหา/ข้อเสนอแนะ ในการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w1, 150));
            graphics3.DrawString("รายชื่อนักเรียนพร้อมที่อยู่ของนักเรียน " + sqlacc[0].s_floor + "/" + sqlacc[0].room_id + " รวมทั้งภาคผนวก ซึ่งประกอบด้วย", tFont, PdfBrushes.Black, new PointF(w1, 170));
            graphics3.DrawString("ประมวลภาพถ่าย ประกอบการเยี่ยมบ้าน แบบบันทึกการเยี่ยมบ้าน แบบสัมภาษณ์ผู้ปกครองและความรู้สึก", tFont, PdfBrushes.Black, new PointF(w1, 190));
            graphics3.DrawString("ก่อนครูไปเยี่ยมบ้านและหลังไปเยี่ยมบ้านของนักเรียน สรุปข้อมูลการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w1, 210));
            graphics3.DrawString("ผู้จัดทำหวังว่า รายงานการเยี่ยมบ้านนักเรียนฉบับนี้ คงเป็นประโยชน์แก่ครูหรือผู้ที่สนใจที่จะใช้", tFont, PdfBrushes.Black, new PointF(w1 + 60, 230));
            graphics3.DrawString("เป็นแนวทางในการปฏิบัติงานต่อไป", tFont, PdfBrushes.Black, new PointF(w1, 250));
            graphics3.DrawString("ผู้จัดทำ", tFont, PdfBrushes.Black, new RectangleF(260, 360, ww3, hh1), format1);
            graphics3.DrawString("(" + sqlacc[0].Fullname + ")", tFont, PdfBrushes.Black, new RectangleF(260, 400, ww3, hh1), format1);
            graphics3.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(260, 420, ww3, hh1), format1);
            if (sqlacc.Count > 1)
            {
                graphics3.DrawString("(" + sqlacc[1].Fullname + ")", tFont, PdfBrushes.Black, new RectangleF(260, 470, ww3, hh1), format1);
                graphics3.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new RectangleF(260, 490, ww3, hh1), format1);
            }

            ///หน้า 4 สารบัญ
            ///
           // PdfPage page4 = section.Pages.Add();
            PdfGraphics graphics4 = page4.Graphics;
            graphics4.DrawString("ข", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics4.DrawString("สารบัญ", BFont, PdfBrushes.Black, new PointF(220, 20));
            graphics4.DrawString("หน้า", tFont, PdfBrushes.Black, new PointF(420, 30));
            graphics4.DrawString("บันทึกข้อความ", tFont, PdfBrushes.Black, new PointF(w1, 50));
            graphics4.DrawString("คำนำ", tFont, PdfBrushes.Black, new PointF(w1, 70));
            graphics4.DrawString("ก", tFont, PdfBrushes.Black, new PointF(420, 70));
            graphics4.DrawString("สารบัญ", tFont, PdfBrushes.Black, new PointF(w1, 90));
            graphics4.DrawString("ข", tFont, PdfBrushes.Black, new PointF(420, 90));
            graphics4.DrawString("บทที่ 1", tFont, PdfBrushes.Black, new PointF(w1, 110));
            graphics4.DrawString("1", tFont, PdfBrushes.Black, new PointF(420, 110));
            graphics4.DrawString("บทที่ 2", tFont, PdfBrushes.Black, new PointF(w1, 130));
            graphics4.DrawString("3", tFont, PdfBrushes.Black, new PointF(420, 130));
            graphics4.DrawString("บทที่ 3", tFont, PdfBrushes.Black, new PointF(w1, 150));
            graphics4.DrawString("12", tFont, PdfBrushes.Black, new PointF(420, 150));
            graphics4.DrawString("บทที่ 4", tFont, PdfBrushes.Black, new PointF(w1, 170));
            graphics4.DrawString("13", tFont, PdfBrushes.Black, new PointF(420, 170));
            graphics4.DrawString("บทที่ 5", tFont, PdfBrushes.Black, new PointF(w1, 190));
            graphics4.DrawString("17", tFont, PdfBrushes.Black, new PointF(420, 190));
            graphics4.DrawString("เอกสารภาคผนวก", tFont, PdfBrushes.Black, new PointF(w1, 210));
            graphics4.DrawString("18", tFont, PdfBrushes.Black, new PointF(420, 210));



            PdfLoadedDocument doc = new PdfLoadedDocument(fontStreampdf);

            document.Append(doc);
            PdfSection section = document.Sections.Add();
            PdfPage page = section.Pages.Add();
            PdfGraphics graphics10 = page.Graphics;
            //  document.Pages.Insert(12, page);
            graphics10.DrawString("12", tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics10.DrawString("บทที่ 3", bFont, PdfBrushes.Black, new PointF(240, 20));
            graphics10.DrawString("วิธีดำเนินการ", bFont, PdfBrushes.Black, new PointF(220, 40));
            graphics10.DrawString("การดำเนินงานระบบดูแลช่วยเหลือนักเรียน ในกิจกรรมการเยี่ยมบ้านนักเรียน ชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, tFont, PdfBrushes.Black, new PointF(w + 30, 60));
            graphics10.DrawString(sqldatasetting.s_name + " ปีการศึกษา " + sqldatasetting.s_year + " จำนวน " + accsum + " คน ได้ดำเนินการ ดังนี้", tFont, PdfBrushes.Black, new PointF(w, 80));
            graphics10.DrawString("1.ขั้นเตรียมการ", tFont, PdfBrushes.Black, new PointF(w + 30, 100));
            graphics10.DrawString("1.1 ครูที่ปรึกษา " + nameacc + " วางแผนการเยี่ยมบ้านนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 40, 120));
            graphics10.DrawString("1.2 ศึกษาข้อมูล ที่อยู่นักเรียน สภาพเส้นทาง", tFont, PdfBrushes.Black, new PointF(w + 40, 140));
            graphics10.DrawString("1.3 วางแผนการเดินทาง โดยจัดนักเรียนที่อยู่พื้นที่เดียวกันได้รับการเยี่ยมบ้านวันเดียวกัน", tFont, PdfBrushes.Black, new PointF(w + 40, 160));
            graphics10.DrawString("2.ขั้นดำเนินการ", tFont, PdfBrushes.Black, new PointF(w + 30, 180));
            graphics10.DrawString("2.1 วางแผนดำเนินการ", tFont, PdfBrushes.Black, new PointF(w + 40, 200));
            graphics10.DrawString("2.2 จัดเตรียมเอกสารเยี่ยมบ้านนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 40, 220));
            graphics10.DrawString("2.3 นัดหมายนักเรียน แจ้งผู้ปกครองนักเรียนล่วงหน้า", tFont, PdfBrushes.Black, new PointF(w + 40, 240));
            graphics10.DrawString("2.4 ดำเนินการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w + 40, 260));
            graphics10.DrawString("3.ขั้นสรุปรายงาน", tFont, PdfBrushes.Black, new PointF(w + 30, 280));
            graphics10.DrawString("3.1 สรุปรายงานผลการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w + 40, 300));
            graphics10.DrawString("4.นำรายงานผลการดำเนินงานเสนอฝ่ายบริหารและเผยแพร่ต่อผู้เกี่ยวข้อง", tFont, PdfBrushes.Black, new PointF(w + 30, 320));



            PdfPage page11 = section.Pages.Add();
            PdfGraphics graphics11 = page11.Graphics;
            graphics11.DrawString("13", tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics11.DrawString("บทที่ 4", bFont, PdfBrushes.Black, new PointF(240, 20));
            graphics11.DrawString("ผลการดำเนินการ", bFont, PdfBrushes.Black, new PointF(220, 40));
            graphics11.DrawString("การเยี่ยมบ้านนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " จำนวน " + accsum + " คน จากการไปเยี่ยมบ้านของครูที่ปรึกษา ปรากฏผล", tFont, PdfBrushes.Black, new PointF(w + 30, 60));
            graphics11.DrawString("ดังตาราง", tFont, PdfBrushes.Black, new PointF(w, 80));
            graphics11.DrawString("ตารางที่  1 แสดงที่อยู่ ลักษณะที่พักอาศัย และการพักอาศัย ของนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, tFont, PdfBrushes.Black, new PointF(w, 100));
            //  PdfPage page2 = document.Pages.Add();
            ///ตาราง
            ///
            //Create a new PDF light table instance.
            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            System.Data.DataTable dataTable = new System.Data.DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("เลขที่");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("ที่อยู่");
            dataTable.Columns.Add("ลักษณะที่พักอาศัย");
            dataTable.Columns.Add("อาศัยอยู่กับ");
            int no = 1;
            foreach (var datastu in sqlstu)
            {
                var address = studata.Where(x => x.s_code == datastu.s_code).FirstOrDefault();
                var add = "";
                var tel = "";
                var parent = "";
                if (address != null)
                {
                    add = "บ้านเลขที่ " + address.housenumber + " หมู่ที่ " + address.Moo + " หมู่บ้าน " + address.village + " ถนน " + address.road + " ซอย " + address.alley + " ต." + address.Subdistricts.name_in_thai + " อ." + address.Districts.name_in_thai + " จ." + address.Provinces.name_in_thai;

                    if (address.live == "อื่นๆ")
                    {
                        tel = address.live + "(" + address.livetxt + ")";
                    }
                    else
                    {
                        tel = address.live;
                    }
                    parent = address.housestyle;
                }
                else
                {
                    add = "ยังไม่ได้เยี่ยมบ้าน";
                    tel = "-";
                    parent = "-";
                }

                dataTable.Rows.Add(new object[] { no, datastu.titleId + "" + datastu.s_fname + " " + datastu.s_lname, add, parent, tel });
                no += 1;
            }

            //Assign data source.
            table.DataSource = dataTable;
            //Create PDF light table build style settings instance.
            PdfCellStyle headerStyle = new PdfCellStyle(ttFont, PdfBrushes.Black, PdfPens.DarkBlue);
            headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(255, 64, 64));
            headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = ttFont;
            defStyle.BackgroundBrush = PdfBrushes.White;
            // defStyle.BordetrPen = borderPen;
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
            PdfStringFormat format2 = new PdfStringFormat();
            PdfStringFormat format3 = new PdfStringFormat();
            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;
            format2.LineAlignment = PdfVerticalAlignment.Top;
            format3.Alignment = PdfTextAlignment.Center;
            format3.LineAlignment = PdfVerticalAlignment.Top;
            //Set the line Alignment
            // format2.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[0].Width = 30;
            table.Columns[3].Width = 70;
            table.Columns[4].Width = 70;
            table.Columns[0].StringFormat = format3;
            table.Columns[1].StringFormat = format2;
            table.Columns[2].StringFormat = format2;
            table.Columns[3].StringFormat = format2;
            table.Columns[4].StringFormat = format3;
            table.Draw(page11, new PointF(30, 120));


            PdfPage page12 = section.Pages.Add();
            PdfGraphics graphics12 = page12.Graphics;
            int x12 = 0;
            graphics12.DrawString("14", tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics12.DrawString("จากตารางที่ 1 สรุปได้ดังนี้", tFont, PdfBrushes.Black, new PointF(w, x12 += 20));
            graphics12.DrawString("1.ภูมิลำเนา", bFont, PdfBrushes.Black, new PointF(w, x12 += 20));
            graphics12.DrawString("1.1 ภูมิลำเนาในเขตอำเภอ " + sqldatasetting.Districts.name_in_thai + " จำนวน " + studata.Count(x => x.s_prefecture == sqldatasetting.s_districts) + " คน แยกเป็น " + sqlsubdistricts.Count(x => x.district_id == sqldatasetting.s_districts) + " ตำบล ดังนี้", tFont, PdfBrushes.Black, new PointF(w + 20, x12 += 20));
            //ตำบล
            var tt = sqlsubdistricts.Where(x => x.district_id == sqldatasetting.s_districts).ToList();
            int t1 = 1;
            foreach (var t in tt)
            {
                graphics12.DrawString("1.1." + t1 + " ตำบล" + t.name_in_thai + " จำนวน " + studata.Count(x => x.s_district == t.id) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_district == t.id)), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                t1 += 1;
            }
            graphics12.DrawString("1.2 ภูมิลำเนานอกเขตอำเภอ " + sqldatasetting.Districts.name_in_thai + " จำนวน " + studata.Count(x => x.s_prefecture != sqldatasetting.s_districts) + " คน ดังนี้ ", tFont, PdfBrushes.Black, new PointF(w + 20, x12 += 20));
            var ttt = studata.Where(x => x.s_prefecture != sqldatasetting.s_districts).GroupBy(x => x.s_prefecture).Select(x => new { s_prefecture = x.Key, Count = x.Count() > 1 }).ToList();
            if (ttt.Count > 0)
            {
                int t1_2 = 1;
                foreach (var t in ttt)
                {

                    var prefecturedata = sqlsubdistricts.Where(x => x.id == t.s_prefecture).First();
                    graphics12.DrawString("1.2." + t1_2 + " ตำบล" + prefecturedata.name_in_thai + " จำนวน " + studata.Count(x => x.s_district == prefecturedata.id) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_district == prefecturedata.id)), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                    t1_2 += 1;

                }
            }
            else
            {
                graphics12.DrawString("-ไม่มีนักเรียนนอกเขต", tFont, PdfBrushes.Black, new PointF(w + 40, x12 += 20));
            }
            int t1_3 = 1;
            var tttt = studata.Where(x => x.s_province != sqldatasetting.s_provinces).GroupBy(x => x.s_province).Select(x => new { s_provinces = x.Key, Count = x.Count() > 1 }).ToList();
            graphics12.DrawString("1.3 ที่พักอาศัยต่างจังหวัด จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน ดังนี้ ", tFont, PdfBrushes.Black, new PointF(w + 20, x12 += 20));
            if (tttt.Count > 0)
            {
                // var vv = await tttt.Where(x => x.Count == true).ToListAsync();
                foreach (var t in tttt)
                {

                    var provincesdata = sqlprovinces.Where(x => x.id == t.s_provinces).First();
                    graphics12.DrawString("1.3." + t1_3 + " จังหวัด" + provincesdata.name_in_thai + " จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_province != sqldatasetting.s_provinces)), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                    t1_3 += 1;

                }
            }
            else
            {
                graphics12.DrawString("-ไม่มีนักเรียนนอกจังหวัด", tFont, PdfBrushes.Black, new PointF(w + 40, x12 += 20));
            }
            graphics12.DrawString("2.บ้านที่พักอาศัยเป็นของ", bFont, PdfBrushes.Black, new PointF(w, x12 += 20));
            graphics12.DrawString("2.1 ตนเอง(พ่อแม่) จำนวน " + studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("2.2 บ้านเช่า จำนวน " + studata.Count(x => x.residenceof == "บ้านเช่า") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "บ้านเช่า")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("2.3 อาศัยอยู่กับบุคคลอื่น จำนวน " + studata.Count(x => x.residenceof == "อาศัยอยู่กับบุคคลอื่น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "อาศัยอยู่กับบุคคลอื่น")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));

            graphics12.DrawString("3.ลักษณะบ้าน", bFont, PdfBrushes.Black, new PointF(w, x12 += 20));
            graphics12.DrawString("3.1 บ้านไม้ชั้นเดียว จำนวน " + studata.Count(x => x.housestyle == "บ้านไม้ชั้นเดียว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "บ้านไม้ชั้นเดียว")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.2 บ้านปูนชั้นเดียว จำนวน " + studata.Count(x => x.housestyle == "บ้านปูนชั้นเดียว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "บ้านปูนชั้นเดียว")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.3 ใต้ถุนสูง จำนวน " + studata.Count(x => x.housestyle == "ใต้ถุนสูง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ใต้ถุนสูง")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.4 ไม้สองชั้น จำนวน " + studata.Count(x => x.housestyle == "ไม้สองชั้น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ไม้สองชั้น")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.5 ปูนชั้นล่างไม้ชั้นบน จำนวน " + studata.Count(x => x.housestyle == "ปูนชั้นล่างไม้ชั้นบน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ปูนชั้นล่างไม้ชั้นบน")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.6 ปูนสองชั้น จำนวน " + studata.Count(x => x.housestyle == "ปูนสองชั้น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ปูนสองชั้น")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            graphics12.DrawString("3.7 อื่นๆ จำนวน " + studata.Count(x => x.housestyle == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));

            int pagesetion = 14;

            if (t1_3 < 2)
            {
                graphics12.DrawString("4.นักเรียนพักอาศัยอยู่กับ", bFont, PdfBrushes.Black, new PointF(w, x12 += 20));
                graphics12.DrawString("4.1 อยู่กับบิดาและมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดาและมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดาและมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.2 อยู่กับบิดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.3 อยู่กับมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.4 อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.5 อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.6 พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า) จำนวน " + studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.7 อยู่กับเพื่อน/คนรู้จัก จำนวน " + studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
                graphics12.DrawString("4.8 อื่นๆ จำนวน " + studata.Count(x => x.live == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x12 += 20));
            }
            else
            {
                PdfPage page23 = section.Pages.Add();
                PdfGraphics graphics23 = page23.Graphics;
                int x23 = 0;
                graphics23.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
                graphics23.DrawString("4.นักเรียนพักอาศัยอยู่กับ", bFont, PdfBrushes.Black, new PointF(w, x23 += 20));
                graphics23.DrawString("4.1 อยู่กับบิดาและมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดาและมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดาและมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.2 อยู่กับบิดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.3 อยู่กับมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.4 อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.5 อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.6 พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า) จำนวน " + studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.7 อยู่กับเพื่อน/คนรู้จัก จำนวน " + studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                graphics23.DrawString("4.8 อื่นๆ จำนวน " + studata.Count(x => x.live == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x23 += 20));
                // pagesetion += 1;
            }





            PdfPage page13 = section.Pages.Add();
            PdfGraphics graphics13 = page13.Graphics;
            int x13 = 0;

            graphics13.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics13.DrawString("ตาราง 2 แสดงสถานะภาพครอบครัวนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, tFont, PdfBrushes.Black, new PointF(w, x13 += 20));
            ///ตาราง
            ///
            //Create a new PDF light table instance.
            PdfLightTable table13 = new PdfLightTable();
            //Create a DataTable.
            System.Data.DataTable dataTable13 = new System.Data.DataTable();
            //Add columns to the DataTable
            dataTable13.Columns.Add("เลขที่");
            dataTable13.Columns.Add("ชื่อ-สกุล");
            dataTable13.Columns.Add("สถานภาพบิดา-มารดา");
            dataTable13.Columns.Add("อาชีพผู้ปกครอง");
            dataTable13.Columns.Add("มาโรงเรียน");
            int no13 = 1;
            foreach (var datastu in sqlstu)
            {
                var address = studata.Where(x => x.s_code == datastu.s_code).FirstOrDefault();
                var add = "";
                var tel = "";
                var parent = "";
                if (address != null)
                {
                    if (address.parentalstatus == "อื่นๆ")
                    {
                        add = "อื่นๆ(" + address.parentaltext + ")";
                    }
                    else
                    {
                        add = address.parentalstatus;
                    }
                    tel = address.parentoccupation;
                    parent = address.travelstyle;
                }
                else
                {
                    add = "ยังไม่ได้เยี่ยมบ้าน";
                    tel = "-";
                    parent = "-";
                }

                dataTable13.Rows.Add(new object[] { no13, datastu.titleId + "" + datastu.s_fname + " " + datastu.s_lname, add, tel, parent });
                no13 += 1;
            }

            //Assign data source.
            table13.DataSource = dataTable13;
            table13.Style.HeaderStyle = headerStyle;
            //Show the header row
            table13.Style.ShowHeader = true;
            table13.Style.DefaultStyle = defStyle;
            //Repeate header in all the pages
            table13.Style.RepeatHeader = true;
            //Set header data from column caption
            table13.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;

            table13.Columns[0].Width = 30;
            table13.Columns[2].Width = 100;
            table13.Columns[3].Width = 120;
            table13.Columns[4].Width = 100;
            table13.Columns[0].StringFormat = format3;
            table13.Columns[1].StringFormat = format2;
            table13.Columns[2].StringFormat = format2;
            table13.Columns[3].StringFormat = format2;
            table13.Columns[4].StringFormat = format2;
            table13.Draw(page13, new PointF(30, 50));


            PdfPage page14 = section.Pages.Add();
            PdfGraphics graphics14 = page14.Graphics;
            int x14 = 0;

            graphics14.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics14.DrawString("จากตารางที่ 2 สรุปได้ดังนี้", tFont, PdfBrushes.Black, new PointF(w, x14 += 20));
            graphics14.DrawString("1.สถานภาพครอบครัว", bFont, PdfBrushes.Black, new PointF(w, x14 += 20));
            graphics14.DrawString("1.1 อยู่ด้วยกัน จำนวน " + studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.2 แยกกันอยู่ จำนวน " + studata.Count(x => x.parentalstatus == "แยกกันอยู่") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "แยกกันอยู่")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.3 หย่าร้าง จำนวน " + studata.Count(x => x.parentalstatus == "หย่าร้าง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "หย่าร้าง")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.4 บิดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.5 มารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.6 ทั้งบิดาและมารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("1.6 อื่นๆ จำนวน " + studata.Count(x => x.parentalstatus == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.อาชีพของผู้ปกครอง", bFont, PdfBrushes.Black, new PointF(w, x14 += 20));
            graphics14.DrawString("2.1 รับจ้าง จำนวน " + studata.Count(x => x.parentoccupation == "รับจ้าง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "รับจ้าง")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.2 ค้าขาย จำนวน " + studata.Count(x => x.parentoccupation == "ค้าขาย") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "ค้าขาย")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.3 รับราชการ จำนวน " + studata.Count(x => x.parentoccupation == "รับราชการ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "รับราชการ")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.4 เกษตรกร จำนวน " + studata.Count(x => x.parentoccupation == "เกษตรกร") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "เกษตรกร")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.5 ธุรกิจส่วนตัว จำนวน " + studata.Count(x => x.parentoccupation == "ธุรกิจส่วนตัว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "ธุรกิจส่วนตัว")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.6 แม่บ้าน จำนวน " + studata.Count(x => x.parentoccupation == "แม่บ้าน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "แม่บ้าน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("2.7 อื่นๆ จำนวน " + studata.Count(x => x.parentoccupation == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.การเดินทางมาโรงเรียน", bFont, PdfBrushes.Black, new PointF(w, x14 += 20));
            graphics14.DrawString("3.1 ผู้ปกครองมาส่ง จำนวน " + studata.Count(x => x.travelstyle == "ผู้ปกครองมาส่ง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "ผู้ปกครองมาส่ง")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.2 รถโดยสารประจำทาง จำนวน " + studata.Count(x => x.travelstyle == "รถโดยสารประจำทาง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถโดยสารประจำทาง")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.3 รถจักรยานยนต์ จำนวน " + studata.Count(x => x.travelstyle == "รถจักรยานยนต์") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถจักรยานยนต์")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.4 รถโรงเรียน จำนวน " + studata.Count(x => x.travelstyle == "รถโรงเรียน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถโรงเรียน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.5 รถยนต์ จำนวน " + studata.Count(x => x.travelstyle == "รถยนต์") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถยนต์")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.6 รถจักรยาน จำนวน " + studata.Count(x => x.travelstyle == "รถจักรยาน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถจักรยาน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.7 เดิน จำนวน " + studata.Count(x => x.travelstyle == "เดิน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "เดิน")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));
            graphics14.DrawString("3.8 อื่นๆ จำนวน " + studata.Count(x => x.travelstyle == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x14 += 20));


            PdfPage page15 = section.Pages.Add();
            PdfGraphics graphics15 = page15.Graphics;
            int x15 = 0;

            graphics15.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics15.DrawString("บทที่ 5", bFont, PdfBrushes.Black, new PointF(240, x15 += 20));
            graphics15.DrawString("สรุปอภิปราบผลและข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(190, x15 += 20));
            graphics15.DrawString("การดำเนินงานระบบดูแลช่วยเหลือนักเรียนในกิจกรรมการเยี่ยมบ้านนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString(sqldatasetting.s_name + " ปีการศึกษา " + sqldatasetting.s_year + " ครูที่ปรึกษาได้ดำเนินการ โดยมีวัตถุประสงค์คือ 1. เพื่อให้โรงเรียนมีระบบ", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("การดูแลช่วยเหลือนักเรียนเป็นไปอย่างมีระบบและมีประสิทธิภาพ 2. เพื่อให้ครูที่ปรึกษา ผู้ปกครอง ชุมชน", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("องค์กร และหน่วยงานที่เกี่ยวข้อง มีส่วนร่วมในการดูแลช่วยเหลือนักเรียน และ 3. เพื่อให้นักเรียนได้รับการดูแล", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("ช่วยเหลือและส่งเสริมพัฒนาเต็มตามศักยภาพ เป็นคนที่สมบูรณ์ ทั้งด้านร่างกาย อารมณ์ สังคม และสติปัญญา", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("กลุ่มประชากรคือ นักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " " + sqldatasetting.s_name + " ปีการศึกษา " + sqldatasetting.s_year + " จำนวน " + accsum + " คน", tFont, PdfBrushes.Black, new PointF(20, x15 += 20));
            graphics15.DrawString("ขั้นตอนในการดำเนินการ", bFont, PdfBrushes.Black, new PointF(w1, x15 += 20));
            graphics15.DrawString("ในกิจกรรมการเยี่ยมบ้านนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " " + sqldatasetting.s_name + " ปีการศึกษา " + sqldatasetting.s_year + " ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString("ได้ดำเนินการตามขั้นตอน ดังนี้", tFont, PdfBrushes.Black, new PointF(w1, x15 += 20));
            graphics15.DrawString("1.ขั้นเตรียมการ", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString("1.1 ครูที่ปรึกษา " + nameacc, tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("ประชุมเพื่อวางแผนการจัดกิจกรรมเยี่ยมบ้านนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 30, x15 += 20));
            graphics15.DrawString("1.2 ศึกษาข้อมูล ที่อยู่ของนักเรียน สภาพเส้นทาง", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("1.3 วางแผนการเดินทาง โดยจัดให้นักเรียนที่อยู่ละแวกเดียวกัน ได้รับการเยี่ยมบ้านในวันเดียวกัน", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("2.ขั้นดำเนินการ", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString("2.1 วางแผนดำเนินการ ", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("2.2 จัดเตรียมเอกสาร การเยี่ยมบ้านของนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("2.3 นัดหมายนักเรียน แจ้งผู้ปกครองนักเรียนล่วงหน้า", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("2.4 ดำเนินการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("3.ขั้นประเมินผล สรุปรายงาน", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));
            graphics15.DrawString("3.1 สรุปรายงานผลการเยี่ยมบ้าน  ", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("3.2 นำรายงานผลการดำเนินงานเสนอฝ่ายบริหารเผยแพร่ต่อผู้ที่เกี่ยวข้อง", tFont, PdfBrushes.Black, new PointF(w + 10, x15 += 20));
            graphics15.DrawString("ผลการเยี่ยมบ้าน", bFont, PdfBrushes.Black, new PointF(w1, x15 += 20));
            graphics15.DrawString("ทำให้ได้รับทราบข้อมูลของนักเรียนชั้น " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " ปีการศึกษา " + sqldatasetting.s_year + " จำนวน " + accsum + " คน สรุปได้ดังนี้", tFont, PdfBrushes.Black, new PointF(w, x15 += 20));

            graphics15.DrawString("จำนวนนักเรียนที่ออกเยี่ยมบ้านทั้งหมด " + visitsum + " คน", tFont, PdfBrushes.Black, new PointF(w + 20, x15 += 20));
            graphics15.DrawString("จำนวนที่ออกเยี่ยมบ้านคิดเป็นร้อยละ " + _Dayof.genpercentage(accsum, visitsum), tFont, PdfBrushes.Black, new PointF(w + 20, x15 += 20));
            graphics15.DrawString("จำนวนนักเรียนชายที่ออกเยี่ยมบ้าน " + sqlstu.Count(x => x.s_sex == "ช") + " คน ", tFont, PdfBrushes.Black, new PointF(w + 20, x15 += 20));
            graphics15.DrawString("จำนวนนักเรียนหญิงที่ออกเยี่ยมบ้าน " + sqlstu.Count(x => x.s_sex == "ญ") + " คน ", tFont, PdfBrushes.Black, new PointF(w + 20, x15 += 20));



            PdfPage page16 = section.Pages.Add();
            PdfGraphics graphics16 = page16.Graphics;
            int x16 = 0;
            graphics16.DrawString("18", tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics16.DrawString("1.ภูมิลำเนา", bFont, PdfBrushes.Black, new PointF(w, x16 += 20));
            graphics16.DrawString("1.1 ภูมิลำเนาในเขตอำเภอ " + sqldatasetting.Districts.name_in_thai + " จำนวน " + studata.Count(x => x.s_prefecture == sqldatasetting.s_districts) + " คน แยกเป็น " + sqlsubdistricts.Count(x => x.district_id == sqldatasetting.s_districts) + " ตำบล ดังนี้", tFont, PdfBrushes.Black, new PointF(w + 20, x16 += 20));
            int t16 = 1;
            foreach (var t in tt)
            {

                graphics16.DrawString("1.1." + t16 + " ตำบล" + t.name_in_thai + " จำนวน " + studata.Count(x => x.s_district == t.id) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_district == t.id)), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
                t16 += 1;
            }
            graphics16.DrawString("1.3 ที่พักอาศัยต่างจังหวัด จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน ดังนี้ ", tFont, PdfBrushes.Black, new PointF(w + 20, x16 += 20));
            if (tttt.Count > 0)
            {
                int t1_4 = 1;
                foreach (var t in tttt)
                {

                    var provincesdata = sqlprovinces.Where(x => x.id == t.s_provinces).First();
                    graphics16.DrawString("1.3." + t1_4 + " จังหวัด" + provincesdata.name_in_thai + " จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_province != sqldatasetting.s_provinces)), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
                    //graphics12.DrawString("1.3." + t1_3 + " จังหวัด" + t.Provinces.name_in_thai + " จำนวน " + studata.Count(x => x.s_province != sqldatasetting.s_provinces) + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.s_province != sqldatasetting.s_provinces)), tFont, PdfBrushes.Black, new PointF(w + 30, x15 += 20));
                    t1_4 += 1;

                }
            }
            else
            {
                graphics16.DrawString("-ไม่มีนักเรียนนอกจังหวัด", tFont, PdfBrushes.Black, new PointF(w + 40, x16 += 20));
            }

            graphics16.DrawString("2.บ้านที่พักอาศัยเป็นของ", bFont, PdfBrushes.Black, new PointF(w, x16 += 20));
            graphics16.DrawString("2.1 ตนเอง(พ่อแม่) จำนวน " + studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("2.2 บ้านเช่า จำนวน " + studata.Count(x => x.residenceof == "บ้านเช่า") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "บ้านเช่า")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("2.3 อาศัยอยู่กับบุคคลอื่น จำนวน " + studata.Count(x => x.residenceof == "อาศัยอยู่กับบุคคลอื่น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.residenceof == "อาศัยอยู่กับบุคคลอื่น")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));

            graphics16.DrawString("3.ลักษณะบ้าน", bFont, PdfBrushes.Black, new PointF(w, x16 += 20));
            graphics16.DrawString("3.1 บ้านไม้ชั้นเดียว จำนวน " + studata.Count(x => x.housestyle == "บ้านไม้ชั้นเดียว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "บ้านไม้ชั้นเดียว")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.2 บ้านปูนชั้นเดียว จำนวน " + studata.Count(x => x.housestyle == "บ้านปูนชั้นเดียว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "บ้านปูนชั้นเดียว")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.3 ใต้ถุนสูง จำนวน " + studata.Count(x => x.housestyle == "ใต้ถุนสูง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ใต้ถุนสูง")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.4 ไม้สองชั้น จำนวน " + studata.Count(x => x.housestyle == "ไม้สองชั้น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ไม้สองชั้น")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.5 ปูนชั้นล่างไม้ชั้นบน จำนวน " + studata.Count(x => x.housestyle == "ปูนชั้นล่างไม้ชั้นบน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ปูนชั้นล่างไม้ชั้นบน")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.6 ปูนสองชั้น จำนวน " + studata.Count(x => x.housestyle == "ปูนสองชั้น") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "ปูนสองชั้น")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("3.7 อื่นๆ จำนวน " + studata.Count(x => x.housestyle == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.housestyle == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));


            graphics16.DrawString("4.นักเรียนพักอาศัยอยู่กับ", bFont, PdfBrushes.Black, new PointF(w, x16 += 20));
            graphics16.DrawString("4.1 อยู่กับบิดาและมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดาและมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดาและมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.2 อยู่กับบิดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับบิดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.3 อยู่กับมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับมารดา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับมารดา")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.4 อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.5 อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.6 พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า) จำนวน " + studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.7 อยู่กับเพื่อน/คนรู้จัก จำนวน " + studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));
            graphics16.DrawString("4.8 อื่นๆ จำนวน " + studata.Count(x => x.live == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.live == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x16 += 20));

            PdfPage page17 = section.Pages.Add();
            PdfGraphics graphics17 = page17.Graphics;
            int x17 = 0;
            graphics17.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics17.DrawString("5.สถานภาพครอบครัว", bFont, PdfBrushes.Black, new PointF(w, x17 += 20));
            graphics17.DrawString("5.1 อยู่ด้วยกัน จำนวน " + studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.2 แยกกันอยู่ จำนวน " + studata.Count(x => x.parentalstatus == "แยกกันอยู่") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "แยกกันอยู่")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.3 หย่าร้าง จำนวน " + studata.Count(x => x.parentalstatus == "หย่าร้าง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "หย่าร้าง")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.4 บิดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.5 มารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.6 ทั้งบิดาและมารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("5.6 อื่นๆ จำนวน " + studata.Count(x => x.parentalstatus == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentalstatus == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.อาชีพของผู้ปกครอง", bFont, PdfBrushes.Black, new PointF(w, x17 += 20));
            graphics17.DrawString("6.1 รับจ้าง จำนวน " + studata.Count(x => x.parentoccupation == "รับจ้าง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "รับจ้าง")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.2 ค้าขาย จำนวน " + studata.Count(x => x.parentoccupation == "ค้าขาย") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "ค้าขาย")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.3 รับราชการ จำนวน " + studata.Count(x => x.parentoccupation == "รับราชการ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "รับราชการ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.4 เกษตรกร จำนวน " + studata.Count(x => x.parentoccupation == "เกษตรกร") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "เกษตรกร")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.5 ธุรกิจส่วนตัว จำนวน " + studata.Count(x => x.parentoccupation == "ธุรกิจส่วนตัว") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "ธุรกิจส่วนตัว")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.6 แม่บ้าน จำนวน " + studata.Count(x => x.parentoccupation == "แม่บ้าน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "แม่บ้าน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("6.7 อื่นๆ จำนวน " + studata.Count(x => x.parentoccupation == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.parentoccupation == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.การเดินทางมาโรงเรียน", bFont, PdfBrushes.Black, new PointF(w, x17 += 20));
            graphics17.DrawString("7.1 ผู้ปกครองมาส่ง จำนวน " + studata.Count(x => x.travelstyle == "ผู้ปกครองมาส่ง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "ผู้ปกครองมาส่ง")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.2 รถโดยสารประจำทาง จำนวน " + studata.Count(x => x.travelstyle == "รถโดยสารประจำทาง") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถโดยสารประจำทาง")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.3 รถจักรยานยนต์ จำนวน " + studata.Count(x => x.travelstyle == "รถจักรยานยนต์") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถจักรยานยนต์")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.4 รถโรงเรียน จำนวน " + studata.Count(x => x.travelstyle == "รถโรงเรียน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถโรงเรียน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.5 รถยนต์ จำนวน " + studata.Count(x => x.travelstyle == "รถยนต์") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถยนต์")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.6 รถจักรยาน จำนวน " + studata.Count(x => x.travelstyle == "รถจักรยาน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "รถจักรยาน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.7 เดิน จำนวน " + studata.Count(x => x.travelstyle == "เดิน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "เดิน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("7.8 อื่นๆ จำนวน " + studata.Count(x => x.travelstyle == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.travelstyle == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));

            graphics17.DrawString("8.วิธีการที่ผู้ปกครองอบรมเลี้ยงดูนักเรียน", bFont, PdfBrushes.Black, new PointF(w, x17 += 20));
            graphics17.DrawString("8.1 อบอุ่น/มีเหตุผล/ให้เวลา " + studata.Count(x => x.nurture == "อบอุ่น/มีเหตุผล/ให้เวลา") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.nurture == "อบอุ่น/มีเหตุผล/ให้เวลา")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("8.2 เข้มงวดกวดขัน " + studata.Count(x => x.nurture == "เข้มงวดกวดขัน") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.nurture == "เข้มงวดกวดขัน")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("8.3 ตามใจ " + studata.Count(x => x.nurture == "ตามใจ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.nurture == "ตามใจ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("8.4 ใช้เหตุผล " + studata.Count(x => x.nurture == "ใช้เหตุผล") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.nurture == "ใช้เหตุผล")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("8.5 ปล่อยปละละเลย " + studata.Count(x => x.nurture == "ปล่อยปละละเลย") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.nurture == "ปล่อยปละละเลย")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));
            graphics17.DrawString("8.6 อื่นๆ จำนวน " + studata.Count(x => x.nurture == "อื่นๆ") + " คน คิดเป็นร้อยละ " + _Dayof.genpercentage(visitsum, studata.Count(x => x.nurture == "อื่นๆ")), tFont, PdfBrushes.Black, new PointF(w + 30, x17 += 20));




            PdfPage page18 = section.Pages.Add();
            PdfGraphics graphics18 = page18.Graphics;
            int x18 = 0;
            graphics18.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics18.DrawString("ข้อคิดเห็นและข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(w1, x18 += 20));
            graphics18.DrawString("ผู้ปกครองได้ให้ข้อคิดเห็นและข้อเสนอแนะดังนี้", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("1.ต้องการให้โรงเรียนดูแลเรื่องพฤติกรรมของนักเรียน และเรื่องทุนการศึกษานองนักเรียน", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("2.โรงเรียนมีกิจกรรมมากกลัวนักเรียนเรียนไม่ทัน และเรื่องทุนการศึกษานองนักเรียน", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("3.มีการสื่อสารกับผู้ปกครองบ่อย ๆ ", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("4.อยากให้มีโครงการเยี่ยมบ้าน เพราะครูจะได้รู้ความเป็นอยู่ของนักเรียน", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("5.ควรดูแลนักเรียนทั้งด้านความประพฤติ ด้านคุณธรรม และด้านการเรียน", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("6.ถ้ามีกิจกรรมการแข่งขั้นภายในโรงเรียน โรงเรียนควรจัดทำเกียรติบัตรมอบให้นักเรียนทุกคนที่เข้า", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("ร่วมแข่งขัน", tFont, PdfBrushes.Black, new PointF(w1, x18 += 20));

            graphics18.DrawString("ข้อเสนอแนะเพิ่มเติมจากครูที่ปรึกษา", bFont, PdfBrushes.Black, new PointF(w1, x18 += 20));
            graphics18.DrawString("1.กิจกรรมการเยี่ยมบ้านนักเรียนควรทำอย่างต่อเนื่องทุกปี", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("2.ครูที่ปรึกษาควรติดตามนักเรียนในปีการศึกษาต่อไป", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));
            graphics18.DrawString("3.เมื่อนักเรียนในที่ปรึกษามีปัญหาในเรื่องต่าง ๆ ควรแจ้งให้รับทราบด้วย", tFont, PdfBrushes.Black, new PointF(w, x18 += 20));


            PdfPage page19 = section.Pages.Add();
            PdfGraphics graphics19 = page19.Graphics;
            int x19 = 0;
            graphics19.DrawString((pagesetion += 1).ToString(), tFont, PdfBrushes.Black, new PointF(250, 0));
            graphics19.DrawString("เอกสารภาคผนวก", BFont, PdfBrushes.Black, new PointF(200, x19 += 20));
            graphics19.DrawString("เอกสารที่แนบรูปเล่มรายงานมีดังนี้", bFont, PdfBrushes.Black, new PointF(w1, x19 += 20));
            graphics19.DrawString("1.รูปภาพการดำเนินงานออกเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w, x19 += 20));
            graphics19.DrawString("2.แบบรายงานข้อมูลประกอบการเยี่ยมบ้านนักเรียน", tFont, PdfBrushes.Black, new PointF(w, x19 += 20));

            ////รูปภาพรายบุคคล
            ///
            int n = 1;
            foreach (var s in studata)
            {
                PdfPage page20 = section.Pages.Add();
                PdfGraphics graphics20 = page20.Graphics;
                int x20 = 0;
                int maxWidth = 432;
                int maxHeight = 288;
                var newHeight = 0;
                var newWidth = 0;

                graphics20.DrawString("รูปภาพการดำเนินงานออกเยี่ยมบ้าน", bFont, PdfBrushes.Black, new RectangleF(xx, x20 += 20, ww1, hh1), format1);
                graphics20.DrawString("ชื่อ" + s.titleId + "" + s.s_fname + " " + s.s_lname + " " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id + " เลขที่ " + n, tFont, PdfBrushes.Black, new RectangleF(xx, x20 += 20, ww1, hh1), format1);
                graphics20.DrawString("ที่อยู่ บ้านเลขที่ " + s.housenumber + " หมู่ " + s.Moo + " หมู่บ้าน " + s.village + " ถนน " + s.road + " หมู่ " + s.Moo + " ซอย " + s.alley, ttFont, PdfBrushes.Black, new RectangleF(xx, x20 += 20, ww1, hh1), format1);
                graphics20.DrawString("ตำบล " + s.Subdistricts.name_in_thai + "อำเภอ " + s.Districts.name_in_thai + " จังหวัด " + s.Provinces.name_in_thai + " รหัสไปรษณีย์ " + s.s_zipcode, ttFont, PdfBrushes.Black, new RectangleF(xx, x20 += 20, ww1, hh1), format1);
                if (s.PhotoUrl1 != null)
                {
                    //รูปในบ้าน
                    try
                    {
                        string pathpic1_1 = _env.WebRootPath + "/Uploads/visit/" + HttpContext.Session.GetString("s_code") + "/" + s.PhotoUrl1;
                        FileStream imageStream1_1 = new FileStream(pathpic1_1, FileMode.Open, FileAccess.Read);
                        PdfBitmap image1_1 = new PdfBitmap(imageStream1_1);
                        //var ratio = (float)maxHeight / (float)originalHeight;
                        var ratio = (double)image1_1.Width / (double)image1_1.Height;
                        if (image1_1.Height > image1_1.Width)
                        {
                            newHeight = maxHeight;
                            newWidth = (int)(ratio * newHeight);
                        }
                        else
                        {
                            newWidth = maxWidth;
                            newHeight = (int)(newWidth / ratio);
                        }
                        graphics20.DrawImage(image1_1, new RectangleF(w1 + 20, x20 += 20, newWidth, newHeight));
                        graphics20.DrawString("รูปภาพที่ 1", tFont, PdfBrushes.Black, new PointF(240, x20 += newHeight));
                    }
                    catch
                    {
                        graphics20.DrawString("รูปภาพที่ 1 มีปัญหากรุณาตรวจสอบ", tFont, PdfBrushes.Black, new PointF(240, x20 += newHeight));
                        graphics20.DrawString("รูปภาพที่ 1", tFont, PdfBrushes.Black, new PointF(240, x20 += newHeight));
                    }

                }
                else
                {
                    graphics20.DrawString("-ไม่พบรูปภาพการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w, x20 += 20));
                }
                if (s.PhotoUrl2 != null)
                {
                    try
                    {
                        //รูปนอกบ้าน
                        string pathpic1_2 = _env.WebRootPath + "/Uploads/visit/" + HttpContext.Session.GetString("s_code") + "/" + s.PhotoUrl2;
                        FileStream imageStream1_2 = new FileStream(pathpic1_2, FileMode.Open, FileAccess.Read);
                        PdfBitmap image1_2 = new PdfBitmap(imageStream1_2);
                        var ratio = (double)image1_2.Width / (double)image1_2.Height;
                        if (image1_2.Height > image1_2.Width)
                        {
                            newHeight = maxHeight;
                            newWidth = (int)(ratio * newHeight);
                        }
                        else
                        {
                            newWidth = maxWidth;
                            newHeight = (int)(newWidth / ratio);
                        }
                        graphics20.DrawImage(image1_2, new RectangleF(w1 + 20, x20 += 20, newWidth, newHeight));
                        graphics20.DrawString("รูปภาพที่ 2", tFont, PdfBrushes.Black, new PointF(240, x20 + newHeight + 10));
                    }
                    catch
                    {
                        graphics20.DrawString("รูปภาพที่ 2 มีปัญหากรุณาตรวจสอบ", tFont, PdfBrushes.Black, new PointF(240, x20 + newHeight + 10));
                        graphics20.DrawString("รูปภาพที่ 2", tFont, PdfBrushes.Black, new PointF(240, x20 + newHeight + 10));
                    }

                }
                else
                {
                    graphics20.DrawString("-ไม่พบรูปภาพการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w, x20 += 20));
                }



                if (s.PhotoUrl3 != null)
                {
                    PdfPage page21 = section.Pages.Add();
                    PdfGraphics graphics21 = page21.Graphics;
                    int x20_3 = 0;


                    graphics21.DrawString("รูปภาพอื่นๆ", bFont, PdfBrushes.Black, new RectangleF(xx, x20_3 += 20, ww1, hh1), format1);


                    try
                    {
                        //รูปนอกบ้าน
                        string pathpic1_3 = _env.WebRootPath + "/Uploads/visit/" + HttpContext.Session.GetString("s_code") + "/" + s.PhotoUrl3;
                        FileStream imageStream1_3 = new FileStream(pathpic1_3, FileMode.Open, FileAccess.Read);
                        PdfBitmap image1_3 = new PdfBitmap(imageStream1_3);
                        var ratio = (double)image1_3.Width / (double)image1_3.Height;
                        if (image1_3.Height > image1_3.Width)
                        {
                            newHeight = maxHeight;
                            newWidth = (int)(ratio * newHeight);
                        }
                        else
                        {
                            newWidth = maxWidth;
                            newHeight = (int)(newWidth / ratio);
                        }
                        graphics21.DrawImage(image1_3, new RectangleF(w1 + 20, x20_3 += 20, newWidth, newHeight));
                        graphics21.DrawString("รูปภาพที่ 3", tFont, PdfBrushes.Black, new PointF(240, x20_3 + newHeight + 10));
                    }
                    catch
                    {
                        graphics21.DrawString("รูปภาพที่ 3 มีปัญหากรุณาตรวจสอบ", tFont, PdfBrushes.Black, new PointF(240, x20_3 + newHeight + 10));
                        graphics21.DrawString("รูปภาพที่ 3", tFont, PdfBrushes.Black, new PointF(240, x20_3 + newHeight + 10));
                    }

                }

                n += 1;
            }
            string pathpic2 = _env.WebRootPath + "/img/check.png";
            FileStream imageStream2 = new FileStream(pathpic2, FileMode.Open, FileAccess.Read);
            PdfBitmap image2 = new PdfBitmap(imageStream2);

            string pathpic3 = _env.WebRootPath + "/img/eri.png";
            FileStream imageStream3 = new FileStream(pathpic3, FileMode.Open, FileAccess.Read);
            PdfBitmap image3 = new PdfBitmap(imageStream3);
            int nn = 1;
            if (cb1 == "1")
            {
                foreach (var s in studata)
                {

                    PdfPage page20 = section.Pages.Add();
                    PdfGraphics graphics20 = page20.Graphics;
                    int x20 = 0;
                    graphics20.DrawString("แบบรายงานข้อมูลประกอบการเยี่ยมบ้านนักเรียน", bFont, PdfBrushes.Black, new PointF(140, x20 += 20));
                    graphics20.DrawString("งานระบบดูแลช่วยเหลือนักเรียน กลุ่มกิจการนักเรียน " + sqldatasetting.s_name, bFont, PdfBrushes.Black, new PointF(100, x20 += 20));
                    graphics20.DrawString("1.ข้อมูลส่วนตัว ", bFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("1.1 ชื่อ-สกุล " + s.titleId + "" + s.s_fname + " " + s.s_lname + " ชื่อเล่น " + s.nickname + " ชั้น " + s.s_floor + " ห้อง " + s.room_id + "เลขที่ " + nn, tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("1.2 วัน/เดือน/ปี เกิด " + s.birthday + " เชื้อชาติ " + s.ethnicity + " สัญชาติ " + s.nationality + " ศาสนา " + s.religion + " หมู่โลหิต " + s.blood, tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("เลขที่บัตรประชาชน " + s.Idcard + " เบอร์โทรศัทพ์ " + s.Student.s_tel, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("1.3 ชื่อ-สกุล บิดา " + s.fathername + " เลขบัตรประชาชน " + s.fatheridcard, tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("อาชีพ " + s.fatheroccupation + " รายได้ " + s.fatherincome + " บาท/เดือน วุฒิการศึกษา " + s.fatherqualification, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("ชื่อ-สกุล บิดา " + s.mothername + " เลขบัตรประชาชน " + s.motheridcard, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("อาชีพ " + s.motheroccupation + " รายได้ " + s.motherincome + " บาท/เดือน วุฒิการศึกษา " + s.motherqualification, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("สถานภาพของบิดา-มารดา(ตอบเพียง 1 ข้อ)", tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 60, x20 += 20, 15, 15));
                    if (s.parentalstatus == "อยู่ด้วยกัน") { graphics20.DrawImage(image2, new RectangleF(w1 + 62, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่ด้วยกัน", tFont, PdfBrushes.Black, new PointF(w1 + 80, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 160, x20, 15, 15));
                    if (s.parentalstatus == "แยกกันอยู่") { graphics20.DrawImage(image2, new RectangleF(w1 + 162, x20 - 2, 12, 12)); }
                    graphics20.DrawString("แยกกันอยู่", tFont, PdfBrushes.Black, new PointF(w1 + 180, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 260, x20, 15, 15));
                    if (s.parentalstatus == "หย่าร้าง") { graphics20.DrawImage(image2, new RectangleF(w1 + 262, x20 - 2, 12, 12)); }
                    graphics20.DrawString("หย่าร้าง", tFont, PdfBrushes.Black, new PointF(w1 + 280, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 360, x20, 15, 15));
                    if (s.parentalstatus == "บิดาเสียชีวิต") { graphics20.DrawImage(image2, new RectangleF(w1 + 362, x20 - 2, 12, 12)); }
                    graphics20.DrawString("บิดาเสียชีวิต", tFont, PdfBrushes.Black, new PointF(w1 + 380, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 60, x20 += 20, 15, 15));
                    if (s.parentalstatus == "มารดาเสียชีวิต") { graphics20.DrawImage(image2, new RectangleF(w1 + 62, x20 - 2, 12, 12)); }
                    graphics20.DrawString("มารดาเสียชีวิต", tFont, PdfBrushes.Black, new PointF(w1 + 80, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 160, x20, 15, 15));
                    if (s.parentalstatus == "ทั้งบิดามารดาเสียชีวิต") { graphics20.DrawImage(image2, new RectangleF(w1 + 162, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ทั้งบิดามารดาเสียชีวิต", tFont, PdfBrushes.Black, new PointF(w1 + 180, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 280, x20, 15, 15));
                    if (s.parentalstatus == "อื่นๆ") { graphics20.DrawImage(image2, new RectangleF(w1 + 282, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อื่น ระบุ " + s.parentaltext, tFont, PdfBrushes.Black, new PointF(w1 + 300, x20 - 2));
                    graphics20.DrawString("ชื่อ-สกุล ผู้ปกครอง " + s.parentname + " เบอร์โทรศัทพ์ " + s.parenttel, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 350, x20, 15, 15));
                    if (s.parentcheck == true) { graphics20.DrawImage(image2, new RectangleF(w1 + 352, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ไม่มีผู้ปกครอง", tFont, PdfBrushes.Black, new PointF(w1 + 380, x20));
                    graphics20.DrawString("เลขที่บัตรประชาชน " + s.parentidcard, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("ความสัมพันธ์ของผู้ปกครองกับนักเรียน " + s.parentrelationship + " อาชีพ " + s.parentoccupation + " การศึกษา " + s.parentqualification, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("1.3 สุขภาพ ", tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));

                    ///สุขภาพ
                    ///
                    int xh = 0;
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    xh = x20;
                    graphics20.DrawString("ร่างกายสมบูรณ์แข็งแรง", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    graphics20.DrawString("มีโรคประจำตัว", tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 300, x20, 15, 15));
                    graphics20.DrawString("มีภาวะทุพโภชนาการ", tFont, PdfBrushes.Black, new PointF(w1 + 320, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    graphics20.DrawString("ป่วยเป็นโรคร้ายแรง/เรื้อรัง", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    graphics20.DrawString("สมรรถภาพทางร่างการต่ำ", tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 300, x20, 15, 15));
                    graphics20.DrawString("มีความบกพร่องทางการเรียนรู้", tFont, PdfBrushes.Black, new PointF(w1 + 320, x20 - 2));


                    string[] he = s.health.ToString().Split(',');

                    foreach (var hh in he)
                    {
                        if (hh == "1") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, xh, 12, 12)); }
                        if (hh == "2") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, xh, 12, 12)); }
                        if (hh == "3") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, xh, 12, 12)); }
                        if (hh == "4") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, xh + 20, 12, 12)); }
                        if (hh == "5") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, xh + 20, 12, 12)); }
                        if (hh == "6") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, xh + 20, 12, 12)); }
                    }



                    graphics20.DrawString("1.4 ปัจจุบันนักเรียนพักอาศัยอยู่ที่ บ้านเลขที่ " + s.housenumber + " หมู่ที่ " + s.Moo + " หมู่บ้าน " + s.village, tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("ถนน " + s.road + " ซอย " + s.alley + " แขวง/ตำบล " + s.Subdistricts.name_in_thai, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("เขต/อำเภอ " + s.Districts.name_in_thai + " จังหวัด " + s.Provinces.name_in_thai + " รหัสไปรษณีย์ " + s.s_zipcode, tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawString("นักเรียนพักอาศัยอยู่กับ (ตอบเพียง 1 ข้อ) ", tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));

                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.live == "อยู่กับบิดาและมารดา") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับบิดาและมารดา", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    if (s.live == "อยู่กับบิดา") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับบิดา", tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 300, x20, 15, 15));
                    if (s.live == "อยู่กับมารดา") { graphics20.DrawImage(image2, new RectangleF(w1 + 302, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับมารดา", tFont, PdfBrushes.Black, new PointF(w1 + 320, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับพี่/น้อง (ไม่ได้อยู่กับบิดา มารดา)", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 230, x20, 15, 15));
                    if (s.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") { graphics20.DrawImage(image2, new RectangleF(w1 + 232, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)", tFont, PdfBrushes.Black, new PointF(w1 + 250, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("พักอยู่คนเดียว (เช่าหอพัก/บ้านเช่า)", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 230, x20, 15, 15));
                    if (s.live == "อยู่กับเพื่อน/คนรู้จัก") { graphics20.DrawImage(image2, new RectangleF(w1 + 232, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อยู่กับเพื่อน/คนรู้จัก", tFont, PdfBrushes.Black, new PointF(w1 + 250, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.live == "อื่นๆ") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อื่นๆ " + s.livetxt, tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));


                    graphics20.DrawString("2.สภาพแวดล้อมที่พักอาศัยและครอบครัว ", bFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("2.1 บ้านที่พักอาศัยเป็นของ ", tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 120, x20, 15, 15));
                    if (s.residenceof == "ตนเอง(พ่อแม่)") { graphics20.DrawImage(image2, new RectangleF(w1 + 122, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ตนเอง(พ่อแม่)", tFont, PdfBrushes.Black, new PointF(w1 + 140, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 220, x20, 15, 15));
                    if (s.residenceof == "บ้านเช่า") { graphics20.DrawImage(image2, new RectangleF(w1 + 222, x20 - 2, 12, 12)); }
                    graphics20.DrawString("บ้านเช่า", tFont, PdfBrushes.Black, new PointF(w1 + 240, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 320, x20, 15, 15));
                    if (s.residenceof == "อาศัยอยู่กับบุคคลอื่น") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อาศัยอยู่กับบุคคลอื่น", tFont, PdfBrushes.Black, new PointF(w1 + 340, x20 - 2));

                    graphics20.DrawString("2.2 ลักษณะบ้าน ", tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 80, x20, 15, 15));
                    if (s.housestyle == "บ้านไม้ชั้นเดียว") { graphics20.DrawImage(image2, new RectangleF(w1 + 82, x20 - 2, 12, 12)); }
                    graphics20.DrawString("บ้านไม้ชั้นเดียว", tFont, PdfBrushes.Black, new PointF(w1 + 100, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    if (s.housestyle == "บ้านปูนชั้นเดียว") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, x20 - 2, 12, 12)); }
                    graphics20.DrawString("บ้านปูนชั้นเดียว", tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 260, x20, 15, 15));
                    if (s.housestyle == "ใต้ถุนสูง") { graphics20.DrawImage(image2, new RectangleF(w1 + 262, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ใต้ถุนสูง", tFont, PdfBrushes.Black, new PointF(w1 + 280, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 320, x20, 15, 15));
                    if (s.housestyle == "ไม้สองชั้น") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ไม้สองชั้น", tFont, PdfBrushes.Black, new PointF(w1 + 340, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 380, x20, 15, 15));
                    if (s.housestyle == "ปูนชั้นล่างไม้ชั้นบน") { graphics20.DrawImage(image2, new RectangleF(w1 + 382, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ปูนชั้นล่างไม้ชั้นบน", tFont, PdfBrushes.Black, new PointF(w1 + 400, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 80, x20 += 20, 15, 15));
                    if (s.housestyle == "ปูนสองชั้น") { graphics20.DrawImage(image2, new RectangleF(w1 + 82, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ปูนสองชั้น", tFont, PdfBrushes.Black, new PointF(w1 + 100, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 170, x20, 15, 15));
                    if (s.housestyle == "อื่นๆ") { graphics20.DrawImage(image2, new RectangleF(w1 + 172, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อื่นๆ " + s.housestyletxt, tFont, PdfBrushes.Black, new PointF(w1 + 190, x20 - 2));


                    graphics20.DrawString("2.3 ระยะทางระหว่างบ้านไปโรงเรียน(ไป/กลับ) " + s.distance + " กิโลเมตร ใช้เวลาเดินทาง " + s.timedistance + " ชั่วโมง/นาที", tFont, PdfBrushes.Black, new PointF(w1, x20 += 20));
                    graphics20.DrawString("การเดินทางของนักเรียนไปโรงเรียน (ตอบเพียง 1 ข้อ)", tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.travelstyle == "ผู้ปกครองมาส่ง") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("ผู้ปกครองมาส่ง", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 120, x20, 15, 15));
                    if (s.travelstyle == "รถโดยสารประจำทาง") { graphics20.DrawImage(image2, new RectangleF(w1 + 122, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถโดยสารประจำทาง", tFont, PdfBrushes.Black, new PointF(w1 + 140, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 230, x20, 15, 15));
                    if (s.travelstyle == "รถจักรยานยนต์") { graphics20.DrawImage(image2, new RectangleF(w1 + 232, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถจักรยานยนต์", tFont, PdfBrushes.Black, new PointF(w1 + 250, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 320, x20, 15, 15));
                    if (s.travelstyle == "รถโรงเรียน") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถโรงเรียน", tFont, PdfBrushes.Black, new PointF(w1 + 340, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 30, x20 += 20, 15, 15));
                    if (s.travelstyle == "รถยนต์") { graphics20.DrawImage(image2, new RectangleF(w1 + 32, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถยนต์", tFont, PdfBrushes.Black, new PointF(w1 + 50, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 120, x20, 15, 15));
                    if (s.travelstyle == "รถจักรยาน") { graphics20.DrawImage(image2, new RectangleF(w1 + 122, x20 - 2, 12, 12)); }
                    graphics20.DrawString("รถจักรยาน", tFont, PdfBrushes.Black, new PointF(w1 + 140, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 230, x20, 15, 15));
                    if (s.travelstyle == "เดิน") { graphics20.DrawImage(image2, new RectangleF(w1 + 232, x20 - 2, 12, 12)); }
                    graphics20.DrawString("เดิน", tFont, PdfBrushes.Black, new PointF(w1 + 250, x20 - 2));
                    graphics20.DrawImage(image3, new RectangleF(w1 + 320, x20, 15, 15));
                    if (s.travelstyle == "อื่นๆ") { graphics20.DrawImage(image2, new RectangleF(w1 + 322, x20 - 2, 12, 12)); }
                    graphics20.DrawString("อื่นๆ " + s.travelstyletxt, tFont, PdfBrushes.Black, new PointF(w1 + 340, x20 - 2));
                    graphics20.DrawString("ค่าเดินทาง(ไป-กลับ) " + s.pricetypetravel + " บาท", tFont, PdfBrushes.Black, new PointF(w1 + 20, x20 += 20));



                    ///หน้า 2
                    ///
                    PdfPage page21 = section.Pages.Add();
                    PdfGraphics graphics21 = page21.Graphics;
                    int x21 = 0;
                    graphics21.DrawString("2.4 สภาพแวดล้อมของบ้าน", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.environment == "ดี") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ดี", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 120, x21, 15, 15));
                    if (s.environment == "พอใช้") { graphics21.DrawImage(image2, new RectangleF(w1 + 122, x21 - 2, 12, 12)); }
                    graphics21.DrawString("พอใช้", tFont, PdfBrushes.Black, new PointF(w1 + 140, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 230, x21, 15, 15));
                    if (s.environment == "ไม่ดี") { graphics21.DrawImage(image2, new RectangleF(w1 + 232, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่ดี", tFont, PdfBrushes.Black, new PointF(w1 + 250, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 320, x21, 15, 15));
                    if (s.environment == "ควรปรับปรุง") { graphics21.DrawImage(image2, new RectangleF(w1 + 322, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ควรปรับปรุง " + s.travelstyletxt, tFont, PdfBrushes.Black, new PointF(w1 + 340, x21 - 2));
                    graphics21.DrawString("2.5 สมาชิกในครอบครัวนักเรียนสนิทสนมกับใครมากที่สุด", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.intimate == "พ่อ") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("พ่อ", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 120, x21, 15, 15));
                    if (s.intimate == "แม่") { graphics21.DrawImage(image2, new RectangleF(w1 + 122, x21 - 2, 12, 12)); }
                    graphics21.DrawString("แม่", tFont, PdfBrushes.Black, new PointF(w1 + 140, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 230, x21, 15, 15));
                    if (s.intimate == "พี่สาว") { graphics21.DrawImage(image2, new RectangleF(w1 + 232, x21 - 2, 12, 12)); }
                    graphics21.DrawString("พี่สาว", tFont, PdfBrushes.Black, new PointF(w1 + 250, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 320, x21, 15, 15));
                    if (s.intimate == "พี่ชาย") { graphics21.DrawImage(image2, new RectangleF(w1 + 322, x21 - 2, 12, 12)); }
                    graphics21.DrawString("พี่ชาย ", tFont, PdfBrushes.Black, new PointF(w1 + 340, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.intimate == "น้องสาว") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("น้องสาว", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 120, x21, 15, 15));
                    if (s.intimate == "น้องชาย") { graphics21.DrawImage(image2, new RectangleF(w1 + 122, x21 - 2, 12, 12)); }
                    graphics21.DrawString("น้องชาย", tFont, PdfBrushes.Black, new PointF(w1 + 140, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 230, x21, 15, 15));
                    if (s.intimate == "อื่นๆ") { graphics21.DrawImage(image2, new RectangleF(w1 + 232, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อื่นๆ " + s.intimatetxt, tFont, PdfBrushes.Black, new PointF(w1 + 250, x21 - 2));
                    graphics21.DrawString("2.6 วิธีการที่ผู้ปกครองอบรมเลี้ยงดูนักเรียน", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.nurture == "อบอุ่น/มีเหตุผล/ให้เวลา") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อบอุ่น/มีเหตุผล/ให้เวลา", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 150, x21, 15, 15));
                    if (s.nurture == "เข้มงวดกวดขัน") { graphics21.DrawImage(image2, new RectangleF(w1 + 152, x21 - 2, 12, 12)); }
                    graphics21.DrawString("เข้มงวดกวดขัน", tFont, PdfBrushes.Black, new PointF(w1 + 170, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 250, x21, 15, 15));
                    if (s.nurture == "ตามใจ") { graphics21.DrawImage(image2, new RectangleF(w1 + 252, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ตามใจ", tFont, PdfBrushes.Black, new PointF(w1 + 270, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 340, x21, 15, 15));
                    if (s.nurture == "ใช้เหตุผล") { graphics21.DrawImage(image2, new RectangleF(w1 + 342, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ใช้เหตุผล ", tFont, PdfBrushes.Black, new PointF(w1 + 360, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.nurture == "ปล่อยปละละเลย") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ปล่อยปละละเลย", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 140, x21, 15, 15));
                    if (s.nurture == "อื่นๆ") { graphics21.DrawImage(image2, new RectangleF(w1 + 142, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อื่นๆ " + s.nurturetxt, tFont, PdfBrushes.Black, new PointF(w1 + 160, x21 - 2));


                    graphics21.DrawString("2.7 การสนับสนุนด้านการเรียน (สอนการบ้าน/ให้เรียนพิเศษ/จัดหาสื่อ เครื่องมือเพื่อการเรียนรู้", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.support == "มี") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("มี", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 120, x21, 15, 15));
                    if (s.support == "ไม่มี(ระบุ)") { graphics21.DrawImage(image2, new RectangleF(w1 + 122, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่มี(ระบุ) " + s.supporttxt, tFont, PdfBrushes.Black, new PointF(w1 + 140, x21 - 2));

                    graphics21.DrawString("2.8 ทุนการศึกษาที่เคยได้รับ", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.capital == "ได้รับทุนโครงการ") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ได้รับทุนโครงการ " + s.capitaltxt + " จำนวนเงิน " + s.capitalprice + " บาท", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.capital == "ไม่เคยได้รับทุนการศึกษา") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่เคยได้รับทุนการศึกษา", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));

                    graphics21.DrawString("2.9 นักเรียนในความปกครองของท่านมีความสามารถพิเศษด้านใด", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.talent == "ไม่มีความสามารถพิเศษ") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่มีความสามารถพิเศษ", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 150, x21, 15, 15));
                    if (s.talent == "คณิตศาสตร์/วิทยาศาสตร์") { graphics21.DrawImage(image2, new RectangleF(w1 + 152, x21 - 2, 12, 12)); }
                    graphics21.DrawString("คณิตศาสตร์/วิทยาศาสตร์", tFont, PdfBrushes.Black, new PointF(w1 + 170, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 280, x21, 15, 15));
                    if (s.talent == "ด้านภาษา") { graphics21.DrawImage(image2, new RectangleF(w1 + 282, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ด้านภาษา", tFont, PdfBrushes.Black, new PointF(w1 + 300, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 350, x21, 15, 15));
                    if (s.talent == "ด้านดนตรี-นาฏศิลป์") { graphics21.DrawImage(image2, new RectangleF(w1 + 352, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ด้านดนตรี-นาฏศิลป์ ", tFont, PdfBrushes.Black, new PointF(w1 + 370, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.talent == "ด้านคอมพิวเตอร์") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ด้านคอมพิวเตอร์", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 140, x21, 15, 15));
                    if (s.talent == "ด้านกีฬา") { graphics21.DrawImage(image2, new RectangleF(w1 + 142, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ด้านกีฬา ", tFont, PdfBrushes.Black, new PointF(w1 + 160, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 200, x21, 15, 15));
                    if (s.talent == "อื่นๆ") { graphics21.DrawImage(image2, new RectangleF(w1 + 202, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อื่นๆ " + s.talenttxt, tFont, PdfBrushes.Black, new PointF(w1 + 220, x21 - 2));

                    graphics21.DrawString("2.10 ลักษณะการดำเนินชีวิตและกิจกรรมเมื่อนักเรียนอยู่ที่บ้านในเวลาว่าง", tFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.sparetime == "งานอดิเรก") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("งานอดิเรก", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 150, x21, 15, 15));
                    if (s.sparetime == "เล่นเกมส์") { graphics21.DrawImage(image2, new RectangleF(w1 + 152, x21 - 2, 12, 12)); }
                    graphics21.DrawString("เล่นเกมส์", tFont, PdfBrushes.Black, new PointF(w1 + 170, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 280, x21, 15, 15));
                    if (s.sparetime == "ดู TV") { graphics21.DrawImage(image2, new RectangleF(w1 + 282, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ดู TV", tFont, PdfBrushes.Black, new PointF(w1 + 300, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 350, x21, 15, 15));
                    if (s.sparetime == "หารายได้พิเศษ") { graphics21.DrawImage(image2, new RectangleF(w1 + 352, x21 - 2, 12, 12)); }
                    graphics21.DrawString("หารายได้พิเศษ", tFont, PdfBrushes.Black, new PointF(w1 + 370, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.sparetime == "เล่นกีฬา") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("เล่นกีฬา", tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 100, x21, 15, 15));
                    if (s.sparetime == "ช่วยพ่อแม่ทำงาน") { graphics21.DrawImage(image2, new RectangleF(w1 + 102, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ช่วยพ่อแม่ทำงาน ", tFont, PdfBrushes.Black, new PointF(w1 + 120, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 200, x21, 15, 15));
                    if (s.sparetime == "ไม่ได้ช่วยพ่อแม่ทำงาน") { graphics21.DrawImage(image2, new RectangleF(w1 + 202, x21 - 2, 12, 12)); }
                    graphics21.DrawString("ไม่ได้ช่วยพ่อแม่ทำงาน ", tFont, PdfBrushes.Black, new PointF(w1 + 220, x21 - 2));
                    graphics21.DrawImage(image3, new RectangleF(w1 + 30, x21 += 20, 15, 15));
                    if (s.sparetime == "อื่นๆ") { graphics21.DrawImage(image2, new RectangleF(w1 + 32, x21 - 2, 12, 12)); }
                    graphics21.DrawString("อื่นๆ " + s.sparetimetxt, tFont, PdfBrushes.Black, new PointF(w1 + 50, x21 - 2));

                    graphics21.DrawString("3.ข้อมูลทั่วไป", bFont, PdfBrushes.Black, new PointF(w1, x21 += 20));
                    graphics21.DrawString("ความรับผิดชอบงานที่บ้าน " + s.housework, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));
                    graphics21.DrawString("ความรับผิดชอบด้านการเรียน " + s.academic, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));
                    graphics21.DrawString("ความประทับใจของพ่อแม่ " + s.impressed, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));
                    graphics21.DrawString("นักเรียนมีความสามารถพิเศษคือ " + s.talent1, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));
                    graphics21.DrawString("ต้องการให้โรงเรียนช่วยเหลือ " + s.help, tFont, PdfBrushes.Black, new PointF(w1 + 20, x21 += 20));


                    nn += 1;

                    //  this.AddFooter(section, "@Copyright 2007");
                }
            }

            //Save the document.

            //this.AddDocumentFooter(document, "@Copyright 2022");
            MemoryStream stream = new MemoryStream();

            document.Save(stream);
            //Set the position as '0'.
            stream.Position = 0;
            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "รายงานการเยี่ยมบ้าน.pdf";
            fileStreamResult.FileDownloadName = namepdf;
            document.Close(true);
            return fileStreamResult;
            return View();
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> printvisit1(string datepickerstart, string datepickerend)
        {
            //   Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            //Create a new PDF document
            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);

            string pathpic = _env.WebRootPath + "/Uploads/logo/" + HttpContext.Session.GetString("logo");
            FileStream imageStream = new FileStream(pathpic, FileMode.Open, FileAccess.Read);
            PdfBitmap image = new PdfBitmap(imageStream);

            string pathpic2 = _env.WebRootPath + "/img/check.png";
            FileStream imageStream2 = new FileStream(pathpic2, FileMode.Open, FileAccess.Read);
            PdfBitmap image2 = new PdfBitmap(imageStream2);

            string pathpic3 = _env.WebRootPath + "/img/eri.png";
            FileStream imageStream3 = new FileStream(pathpic3, FileMode.Open, FileAccess.Read);
            PdfBitmap image3 = new PdfBitmap(imageStream3);

            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Provinces).Include(x => x.Districts).Include(x => x.Subdistricts).FirstOrDefaultAsync();
            string pathpic1 = _env.WebRootPath + "/Uploads/logo/" + sqldatasetting.PhotoUrl;
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //ตราครุต
            string pathpic11 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream11 = new FileStream(pathpic11, FileMode.Open, FileAccess.Read);
            PdfBitmap image11 = new PdfBitmap(imageStream11);

            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Italic);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 14, PdfFontStyle.Italic);
            int w = 35;
            var studata = await _context.visit.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id")).OrderBy(x => x.s_code).Include(x => x.Student).Include(x => x.Provinces).Include(x => x.Districts).Include(x => x.Subdistricts).ToListAsync();
            var sqlacc = await _context.account.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.g_Code == 2).ToListAsync();
            var sqlstu = await _context.student.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.studentcol == HttpContext.Session.GetString("s_code")).ToListAsync();
            /* foreach(var i in studata)
             {

                 //รูปภาพ
                 string pathpic1 = "";
                 if (i.Student.PhotoUrl == "")
                 {
                     pathpic1 = _env.WebRootPath + "/Uploads/student/no.png";
                 }
                 else
                 {
                     pathpic1 = _env.WebRootPath + "/Uploads/student/" + i.Student.PhotoUrl;
                 }

                 FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
                 PdfBitmap image1 = new PdfBitmap(imageStream1);

                 PdfPage page2 = document.Pages.Add();
                 PdfGraphics graphics1 = page2.Graphics;




                 this.AddDocumentFooter(document, "@Copyright 2022");

             }*/
            //จำนวนหน้า
            PdfPage page1 = document.Pages.Add();
            PdfPage page2 = document.Pages.Add();
            PdfPage page3 = document.Pages.Add();
            PdfPage page4 = document.Pages.Add();
            PdfPage page5 = document.Pages.Add();
            PdfPage page6 = document.Pages.Add();
            PdfPage page7 = document.Pages.Add(); PdfPage page8 = document.Pages.Add(); PdfPage page9 = document.Pages.Add();
            PdfPage page10 = document.Pages.Add(); PdfPage page11 = document.Pages.Add(); PdfPage page12 = document.Pages.Add();
            /// PdfPage page13 = document.Pages.Add(); PdfPage page14 = document.Pages.Add(); PdfPage page15 = document.Pages.Add();
            //หน้าปก
            PdfGraphics graphics1 = page1.Graphics;
            graphics1.DrawImage(image1, new RectangleF(w + 200, 0, 60, 70));
            graphics1.DrawString("รายงานผลการเยี่ยมบ้านนักเรียน", BFont, PdfBrushes.Black, new PointF(170, 70));
            graphics1.DrawString("ปีการศึกษา " + sqldatasetting.s_year, BFont, PdfBrushes.Black, new PointF(210, 90));
            graphics1.DrawString("ชั้นมัธยมศึกษาปีที่ " + studata.FirstOrDefault().s_floor + "/" + studata.FirstOrDefault().room_id, BFont, PdfBrushes.Black, new PointF(190, 110));
            graphics1.DrawString("โดย", BFont, PdfBrushes.Black, new PointF(250, 230));

            int x = 170;
            int y = 250;
            int z = 0;
            string nameacc = "";
            foreach (var acc in sqlacc)
            {
                if (z > 0)
                {
                    nameacc += "และ";
                }
                nameacc += acc.Fullname;

                graphics1.DrawString(acc.Fullname, BFont, PdfBrushes.Black, new PointF(x + 40, y));
                graphics1.DrawString("ครูที่ปรึกษา", BFont, PdfBrushes.Black, new PointF(230, y + 20));
                y += 40;
                z += 1;
            }
            graphics1.DrawString("งานระบบดูแลช่วยเหลือนักเรียน", BFont, PdfBrushes.Black, new PointF(180, 670));
            graphics1.DrawString("กลุ่มบริหารทั่วไป " + sqldatasetting.s_name, BFont, PdfBrushes.Black, new PointF(160, 690));
            graphics1.DrawString(sqldatasetting.Affiliation, BFont, PdfBrushes.Black, new PointF(120, 710));


            //หน้าที่ 2 บันทึกข้อความ
            PdfGraphics graphics2 = page2.Graphics;
            graphics2.DrawImage(image11, new RectangleF(w, 0, 60, 60));
            //Draw the text
            graphics2.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics2.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
            graphics2.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics2.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics2.DrawString("วันที่       เดือน                           พ.ศ.", tFont, PdfBrushes.Black, new PointF(240, 85));
            graphics2.DrawString("เรื่อง รายงานผลการออกเยี่ยมบ้านนักเรียน ปีการศึกษา " + sqldatasetting.s_year, bFont, PdfBrushes.Black, new PointF(w, 105));
            graphics1.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));
            graphics1.DrawString("เรียน ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(w, 135));

            graphics2.DrawString("ตามที่" + sqldatasetting.s_name + " แต่งตั้งข้าพเจ้า " + nameacc + " เป็นครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 60, 155));
            int accsum = sqlstu.Count();
            graphics2.DrawString("สายชั้น " + sqlacc.FirstOrDefault().s_floor + "/" + sqlacc.FirstOrDefault().room_id + " มีนักเรียนในที่ปรึกษาจำนวน " + accsum + " คน และตามที่งานระบบช่วยเหลือนักเรียนมี", tFont, PdfBrushes.Black, new PointF(w, 175));
            graphics2.DrawString("โครงการเยี่ยมบ้านนักเรียน โดยกำหนดให้ครูที่ปรึกษา ให้ปฏิบัติกิจกรรมเยี่ยมบ้านนักเรียนในความปกครอง", tFont, PdfBrushes.Black, new PointF(w, 195));
            graphics2.DrawString("โดยมีจุดมุ่งหมายเพื่อสร้างความสัมพันธ์และความเข้าใจที่ดี ระหว่างผู้ปกครอง กับครูและโรงเรียน และเพื่อ", tFont, PdfBrushes.Black, new PointF(w, 215));
            graphics2.DrawString("รวมพลังขับเคลื่อนระบบดูแลช่วยเหลือนักเรียนให้มีประสิทธิภาพและยั่งยืนต่อไป ทำให้ครูที่ปรึกษานำข้อมูลที่ได้", tFont, PdfBrushes.Black, new PointF(w, 235));
            graphics2.DrawString("รับทราบจากการออกเยี่ยมบ้านนักเรียนนำมาดูแล ช่วยเหลือ ส่งเสริม สนับสนุน พัฒนาผู้เรียนตาม", tFont, PdfBrushes.Black, new PointF(w, 255));
            graphics2.DrawString("ระบบการดูแลช่วยเหลือนักเรียนนั้น", tFont, PdfBrushes.Black, new PointF(w, 275));
            graphics2.DrawString("บัดนี้ การออกเยี่ยมบ้านนักเรียนในที่ปรึกษา ตามโครงการเยี่ยมบ้านนักเรียนดังกว่าว ได้ดำเนินการ", tFont, PdfBrushes.Black, new PointF(w + 60, 295));
            graphics2.DrawString("เสร็จเรียบร้อยแล้ว จึงรายงานผลการดำเนินการเยี่ยมบ้านนักเรียน ดังรายละเอียดที่แนบมาพร้อมนี้", tFont, PdfBrushes.Black, new PointF(w, 315));
            graphics2.DrawString("จึงเรียนมาเพื่อโปรดทราบ", tFont, PdfBrushes.Black, new PointF(w + 60, 335));
            graphics2.DrawString("(" + sqlacc[0].Fullname + ")", tFont, PdfBrushes.Black, new PointF(w + 250, 400));
            graphics2.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 270, 420));
            if (sqlacc.Count > 1)
            {
                graphics2.DrawString("(" + sqlacc[1].Fullname + ")", tFont, PdfBrushes.Black, new PointF(w + 250, 470));
                graphics2.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 270, 490));
            }


            ///หน้า 3 คำนำ
            ///
            PdfGraphics graphics3 = page3.Graphics;
            graphics3.DrawString("ก", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics3.DrawString("คำนำ", BFont, PdfBrushes.Black, new PointF(230, 20));
            graphics3.DrawString("รายงานการเยี่ยมบ้านนักเรียน มีจุดมุ่งหมายเพื่อรวบรวมผลการปฏิบัติงานของครูที่ปรึกษาสายชั้น", tFont, PdfBrushes.Black, new PointF(w + 60, 50));
            graphics3.DrawString(sqlacc[0].s_floor + "/" + sqlacc[0].room_id + " ประจำปีการศึกษา " + sqldatasetting.s_year + " เพื่อใช้เป็นแนวทางในการพัฒนางานในครั้งต่อๆไป", tFont, PdfBrushes.Black, new PointF(w, 70));
            graphics3.DrawString("รายงานการเยี่ยมบ้านเล่มนี้ ประกอบด้วย ข้อเสนอแนะ/ความคิดเห็นของผู้อำนวยการ ", tFont, PdfBrushes.Black, new PointF(w + 60, 90));
            graphics3.DrawString("รองผู้อำนวยการกลุ่มบริหารทั่วไป หัวหน้ากิจการนักเรียน หัวหน้างานระบบดูแลช่วยเหลือนักเรียน", tFont, PdfBrushes.Black, new PointF(w, 110));
            graphics3.DrawString("และหัวหน้าสายชั้น " + sqldatasetting.s_name + " เหตุผลของการเยี่ยมบ้าน วัตถุประสงค์ เป้าหมาย แนวคิดหลัก", tFont, PdfBrushes.Black, new PointF(w, 130));
            graphics3.DrawString("ผลการดำเนินงานการเยี่ยมบ้านนักเรียน อุปสรรค/ปัญหา/ข้อเสนอแนะ ในการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w, 150));
            graphics3.DrawString("รายชื่อนักเรียนพร้อมที่อยู่ของนักเรียน " + sqlacc[0].s_floor + "/" + sqlacc[0].room_id + " รวมทั้งภาคผนวก ซึ่งประกอบด้วย", tFont, PdfBrushes.Black, new PointF(w, 170));
            graphics3.DrawString("ประมวลภาพถ่าย ประกอบการเยี่ยมบ้าน แบบบันทึกการเยี่ยมบ้าน แบบสัมภาษณ์ผู้ปกครองและความรู้สึก", tFont, PdfBrushes.Black, new PointF(w, 190));
            graphics3.DrawString("ก่อนครูไปเยี่ยมบ้านและหลังไปเยี่ยมบ้านของนักเรียน สรุปข้อมูลการเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w, 210));
            graphics3.DrawString("ผู้จัดทำหวังว่า รายงานการเยี่ยมบ้านนักเรียนฉบับนี้ คงเป็นประโยชน์แก่ครูหรือผู้ที่สนใจที่จะใช้", tFont, PdfBrushes.Black, new PointF(w + 60, 230));
            graphics3.DrawString("เป็นแนวทางในการปฏิบัติงานต่อไป", tFont, PdfBrushes.Black, new PointF(w, 250));
            graphics3.DrawString("ผู้จัดทำ", tFont, PdfBrushes.Black, new PointF(w + 280, 360));
            graphics3.DrawString("(" + sqlacc[0].Fullname + ")", tFont, PdfBrushes.Black, new PointF(w + 250, 400));
            graphics3.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 270, 420));
            if (sqlacc.Count > 1)
            {
                graphics3.DrawString("(" + sqlacc[1].Fullname + ")", tFont, PdfBrushes.Black, new PointF(w + 250, 470));
                graphics3.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 270, 490));
            }

            ///หน้า 4 สารบัญ
            ///
            PdfGraphics graphics4 = page4.Graphics;
            graphics4.DrawString("ข", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics4.DrawString("สารบัญ", BFont, PdfBrushes.Black, new PointF(220, 20));
            graphics4.DrawString("หน้า", tFont, PdfBrushes.Black, new PointF(420, 30));
            graphics4.DrawString("บันทึกข้อความ", tFont, PdfBrushes.Black, new PointF(w, 50));
            graphics4.DrawString("คำนำ", tFont, PdfBrushes.Black, new PointF(w, 70));
            graphics4.DrawString("ก", tFont, PdfBrushes.Black, new PointF(420, 70));
            graphics4.DrawString("สารบัญ", tFont, PdfBrushes.Black, new PointF(w, 90));
            graphics4.DrawString("ข", tFont, PdfBrushes.Black, new PointF(420, 90));
            graphics4.DrawString("แสดงความคิดเห็น/ข้อเสนอแนะ/ หัวหน้าสายชั้น", tFont, PdfBrushes.Black, new PointF(w, 110));
            graphics4.DrawString("1", tFont, PdfBrushes.Black, new PointF(420, 110));
            graphics4.DrawString("แสดงความคิดเห็น/ข้อเสนอแนะ/ หัวหน้างานระบบดูแลช่วยเหลือนักเรียน", tFont, PdfBrushes.Black, new PointF(w, 130));
            graphics4.DrawString("2", tFont, PdfBrushes.Black, new PointF(420, 130));
            graphics4.DrawString("แสดงความคิดเห็น/ข้อเสนอแนะ/ หัวหน้างานกิจการนักเรียน", tFont, PdfBrushes.Black, new PointF(w, 150));
            graphics4.DrawString("3", tFont, PdfBrushes.Black, new PointF(420, 150));
            graphics4.DrawString("แสดงความคิดเห็น/ข้อเสนอแนะ/ รองผู้อำนวยการกลุ่มบริหารทั่วไป", tFont, PdfBrushes.Black, new PointF(w, 170));
            graphics4.DrawString("4", tFont, PdfBrushes.Black, new PointF(420, 170));
            graphics4.DrawString("แสดงความคิดเห็น/ข้อเสนอแนะ/ ผู้อำนวยการ" + sqldatasetting.s_name, tFont, PdfBrushes.Black, new PointF(w, 190));
            graphics4.DrawString("5", tFont, PdfBrushes.Black, new PointF(420, 190));
            graphics4.DrawString("รายงานการเยี่ยมบ้านนักเรียน" + sqldatasetting.s_name, tFont, PdfBrushes.Black, new PointF(w, 210));
            graphics4.DrawString("6", tFont, PdfBrushes.Black, new PointF(420, 210));




            ///หน้า 5 
            ///
            PdfGraphics graphics5 = page5.Graphics;
            graphics5.DrawString("1", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics5.DrawString("ความคิดเห็น/ข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(180, 30));
            graphics5.DrawString("หัวหน้าสายชั้น " + sqlacc[0].s_floor + " " + sqldatasetting.s_name, bFont, PdfBrushes.Black, new PointF(160, 50));
            int b = 70;
            for (int a = 0; a <= 12; a++)
            {
                graphics5.DrawString("........................................................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(0, b));
                b += 20;
            }
            graphics5.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new PointF(310, 400));
            graphics5.DrawString("(                                            )", tFont, PdfBrushes.Black, new PointF(320, 420));
            graphics5.DrawString("หัวหน้าสายชั้น " + sqlacc[0].s_floor, tFont, PdfBrushes.Black, new PointF(350, 440));
            graphics5.DrawString(sqldatasetting.s_name, tFont, PdfBrushes.Black, new PointF(340, 460));
            graphics5.DrawString("วันที่..........เดือน.......................พ.ศ............", tFont, PdfBrushes.Black, new PointF(290, 480));

            ///หน้า 6 
            ///
            PdfGraphics graphics6 = page6.Graphics;
            graphics6.DrawString("2", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics6.DrawString("ความคิดเห็น/ข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(180, 30));
            graphics6.DrawString("หัวหน้างานระบบดูแลช่วยเหลือนักเรียน " + " " + sqldatasetting.s_name, bFont, PdfBrushes.Black, new PointF(120, 50));
            int b6 = 70;
            for (int a = 0; a <= 12; a++)
            {
                graphics6.DrawString("........................................................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(0, b6));
                b6 += 20;
            }
            graphics6.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new PointF(310, 400));
            graphics6.DrawString("(                                            )", tFont, PdfBrushes.Black, new PointF(320, 420));
            graphics6.DrawString("หัวหน้างานระบบดูแลช่วยเหลือนักเรียน", tFont, PdfBrushes.Black, new PointF(310, 440));
            graphics6.DrawString(sqldatasetting.s_name, tFont, PdfBrushes.Black, new PointF(340, 460));
            graphics6.DrawString("วันที่..........เดือน.......................พ.ศ............", tFont, PdfBrushes.Black, new PointF(290, 480));

            ///หน้า 7 
            ///
            PdfGraphics graphics7 = page7.Graphics;
            graphics7.DrawString("3", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics7.DrawString("ความคิดเห็น/ข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(180, 30));
            graphics7.DrawString("หัวหน้างานกิจการนักเรียน " + " " + sqldatasetting.s_name, bFont, PdfBrushes.Black, new PointF(120, 50));
            int b7 = 70;
            for (int a = 0; a <= 12; a++)
            {
                graphics7.DrawString("........................................................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(0, b7));
                b7 += 20;
            }
            graphics7.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new PointF(310, 400));
            graphics7.DrawString("(" + sqldatasetting.name1 + ")", tFont, PdfBrushes.Black, new PointF(340, 420));
            graphics7.DrawString("หัวหน้างานกิจการนักเรียน", tFont, PdfBrushes.Black, new PointF(330, 440));
            graphics7.DrawString(sqldatasetting.s_name, tFont, PdfBrushes.Black, new PointF(340, 460));
            graphics7.DrawString("วันที่..........เดือน.......................พ.ศ............", tFont, PdfBrushes.Black, new PointF(290, 480));

            ///หน้า 8 
            ///
            PdfGraphics graphics8 = page8.Graphics;
            graphics8.DrawString("4", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics8.DrawString("ความคิดเห็น/ข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(180, 30));
            graphics8.DrawString("รองผู้อำนวยการกลุ่มบริหารทั่วไป " + " " + sqldatasetting.s_name, bFont, PdfBrushes.Black, new PointF(130, 50));
            int b8 = 70;
            for (int a = 0; a <= 12; a++)
            {
                graphics8.DrawString("........................................................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(0, b8));
                b8 += 20;
            }
            graphics8.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new PointF(310, 400));
            graphics8.DrawString("(" + sqldatasetting.name2 + ")", tFont, PdfBrushes.Black, new PointF(340, 420));
            graphics8.DrawString("รองผู้อำนวยการกลุ่มบริหารทั่วไป", tFont, PdfBrushes.Black, new PointF(330, 440));
            graphics8.DrawString(sqldatasetting.s_name, tFont, PdfBrushes.Black, new PointF(340, 460));
            graphics8.DrawString("วันที่..........เดือน.......................พ.ศ............", tFont, PdfBrushes.Black, new PointF(290, 480));

            ///หน้า 9
            ///
            PdfGraphics graphics9 = page9.Graphics;
            graphics9.DrawString("5", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics9.DrawString("ความคิดเห็น/ข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(180, 30));
            graphics9.DrawString("ผู้อำนวยการ " + " " + sqldatasetting.s_name, bFont, PdfBrushes.Black, new PointF(170, 50));
            int b9 = 70;
            for (int a = 0; a <= 12; a++)
            {
                graphics9.DrawString("........................................................................................................................................................................................................", tFont, PdfBrushes.Black, new PointF(0, b9));
                b9 += 20;
            }
            graphics9.DrawString("ลงชื่อ......................................................", tFont, PdfBrushes.Black, new PointF(310, 400));
            graphics9.DrawString("(" + sqldatasetting.nameboss + ")", tFont, PdfBrushes.Black, new PointF(340, 420));
            graphics9.DrawString("ผู้อำนวยการ" + sqldatasetting.s_name, tFont, PdfBrushes.Black, new PointF(310, 440));
            // graphics9.DrawString(, tFont, PdfBrushes.Black, new PointF(340, 460));
            graphics9.DrawString("วันที่..........เดือน.......................พ.ศ............", tFont, PdfBrushes.Black, new PointF(290, 460));



            ///หน้า 10
            ///
            PdfGraphics graphics10 = page10.Graphics;
            graphics10.DrawString("6", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics10.DrawString("บทที่ 1", bFont, PdfBrushes.Black, new PointF(190, 30));
            graphics10.DrawString("บทนำ", bFont, PdfBrushes.Black, new PointF(190, 50));
            graphics10.DrawString("ที่มาและความสำคัญของระบบดูแลช่วยเหลือนักเรียน", bFont, PdfBrushes.Black, new PointF(w, 70));
            graphics10.DrawString("ด้วยพระราชบัญญัติการศึกษาแห่งชาติ พุทธศักราช 2542 ได้กำหนดความมุ่งหมายและหลักการจัด", tFont, PdfBrushes.Black, new PointF(w + 30, 90));
            graphics10.DrawString("การศึกษาต้องเป็นไปเพื่อพัฒนาคนไทยให้เป็นมนุษย์ที่สมบูรณ์ทั้งร่างกาย จิตใจ สติปัญญา ความรู้และคุณธรรม", tFont, PdfBrushes.Black, new PointF(w, 110));
            graphics10.DrawString("มีจริยธรรมและวัฒนธรรมในการดำรงชีวิต สามารถอยู่ร่วมกับผู้อื่นได้อย่างมีความสุข และแนวการจัดการศึกษา", tFont, PdfBrushes.Black, new PointF(w, 130));
            graphics10.DrawString("ยังได้ให้ความสำคัญแก่ผู้เรียนทุกคน โดยยึดหลักว่าทุกคนมีความสามารถเรียนรู้และพัฒนาตนเองได้และถือว่า", tFont, PdfBrushes.Black, new PointF(w, 150));
            graphics10.DrawString("ผู้เรียนมีความสำคัญต้องส่งเสริมให้ผู้เรียนพัฒนาตามธรรมชาติและเต็มตามศักยภาพ ในการจัดการศึกษาต้องเน้น", tFont, PdfBrushes.Black, new PointF(w, 170));
            graphics10.DrawString("ผู้ปกครองนักเรียนและครู ได้ทราบรายละเอียดเกี่ยวกับตัวนักเรียนในด้านการเรียน อุปนิสัย", tFont, PdfBrushes.Black, new PointF(w, 190));
            graphics10.DrawString("การคบเพื่อน การเล่น โดยเฉพาะอย่างยิ่ง ได้เห็นชีวิต ความเป็นอยู่ที่แท้จริงของนักเรียน ขณะอยู่ที่บ้าน และเพื่อเป็น", tFont, PdfBrushes.Black, new PointF(w, 210));
            graphics10.DrawString("แนวทางสร้างความร่วมมือที่ดีในการช่วยเหลือป้องกันแก้ไข และพัฒนานักเรียน ที่ิอยู่ในความปกครอง ให้เป็นคนดี ", tFont, PdfBrushes.Black, new PointF(w, 230));
            graphics10.DrawString("มีคุณธรรม จริยธรรมของสังคมต่อไป", tFont, PdfBrushes.Black, new PointF(w, 250));
            graphics10.DrawString("2.วัตถุประสงค์ในการเยี่ยมบ้านนักเรียน", bFont, PdfBrushes.Black, new PointF(w, 270));
            graphics10.DrawString("1.เพื่อสร้างความสัมพันธ์ที่ดีระหว่างบ้านกับโรงเรียน ผู้ปกครองกับครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 30, 290));
            graphics10.DrawString("2.เพื่อให้ผู้ปกครองได้ทราบถึงพฤติกรรมของบุตรหลานของตนเองในขณะที่อยู่โรงเรียน", tFont, PdfBrushes.Black, new PointF(w + 30, 310));
            graphics10.DrawString("3.เพื่อให้ครูที่ปรึกษา ได้ทราบถึงพฤติกรรมอันพึงและไม่พึงประสงค์ของนักเรียนในขณะที่อยู่บ้าน", tFont, PdfBrushes.Black, new PointF(w + 30, 330));
            graphics10.DrawString("4.เพื่อให้ครูได้เห็นสภาพชีวิตความเป็นอยู่ที่แท้จริงของนักเรียนและผู้ปกครอง", tFont, PdfBrushes.Black, new PointF(w + 30, 350));
            graphics10.DrawString("5.เพื่อนำข้อมูลที่ได้จากการเยี่ยมบ้านนักเรียนมาคัดกรอง ช่วยเหลือนักเรียนที่มีปัญหาทางด้านต่างๆ", tFont, PdfBrushes.Black, new PointF(w + 30, 370));
            graphics10.DrawString("6.เพื่อนำข้อมูลที่ได้จากการเยี่ยมบ้านนักเรียน หรือข้อมูลการสัมภาษณ์ผู้ปกครองนักเรียนมาส่งเสริม ", tFont, PdfBrushes.Black, new PointF(w + 30, 390));
            graphics10.DrawString("ความสามารถของนักเรียนที่มีความสามารถตามศักยภาพ", tFont, PdfBrushes.Black, new PointF(w + 40, 410));

            graphics10.DrawString("3.เป้าหมาย", bFont, PdfBrushes.Black, new PointF(w, 430));
            graphics10.DrawString("1.ผู้ปกครองจำนวน " + accsum + " คน และครูที่ปรึกษามีความสัมพันธ์ที่ดีต่อกัน มีความเข้าใจ", tFont, PdfBrushes.Black, new PointF(w + 30, 450));
            graphics10.DrawString("และมีความร่วมมือกัน ในการดูแลช่วยเหลือนักเรียนที่อยู่ในความปกครอง", tFont, PdfBrushes.Black, new PointF(w, 470));
            graphics10.DrawString("1.ผู้ปกครองจำนวน " + accsum + " คน ได้รับการเยี่ยมบ้านและได้รับการช่วยเหลือ และส่งเสริม ", tFont, PdfBrushes.Black, new PointF(w + 30, 490));
            graphics10.DrawString("ตามลักษณะความสามารถของแต่ละบุคคล", tFont, PdfBrushes.Black, new PointF(w, 510));
            graphics10.DrawString("4.แนวคิดหลัก", bFont, PdfBrushes.Black, new PointF(w, 530));
            graphics10.DrawString("รายงานการเยี่ยมบ้านนักเรียน เป็นการสรุปผลการปฏิบัติงานของครูที่ปรึกษาในการรวบรวมข้อมูล ข้อปัญหา", tFont, PdfBrushes.Black, new PointF(w + 30, 550));
            graphics10.DrawString("ต่างๆ และอุปสรรคที่พบตั้งแต่เริ่มต้นออกเยี่ยมบ้านจนบรรลุผลสำเร็จ รวมทั้งใช้เป็นแนวทาง", tFont, PdfBrushes.Black, new PointF(w, 570));
            graphics10.DrawString("ในการปฏิบัติงาน ปรับปรุง แก้ไขและพัฒนาในปีต่อๆไป", tFont, PdfBrushes.Black, new PointF(w, 590));


            ///หน้า 10
            ///
            PdfGraphics graphics11 = page11.Graphics;
            graphics11.DrawString("7", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics11.DrawString("5.ผลการดำเนินงานการเยี่ยมบ้านนักเรียน", bFont, PdfBrushes.Black, new PointF(w, 30));
            graphics11.DrawString("จากการดำเนินการเยี่ยมบ้านนักเรียนจำนวน " + accsum + " คน บังเกิดผลดีต่อครู ผู้ปกครองและนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 30, 50));
            graphics11.DrawString("ดังต่อไปนี้", tFont, PdfBrushes.Black, new PointF(w, 70));
            graphics11.DrawString("ผลดีต่อครู", bFont, PdfBrushes.Black, new PointF(w + 30, 90));
            graphics11.DrawString("1.ได้รู้จักนักเรียนเป็นรายบุคคล", tFont, PdfBrushes.Black, new PointF(w + 30, 110));
            graphics11.DrawString("2.ได้เห็นสภาพชีวิต ความเป็นิยู่ที่แท้จริง ของนักเรียนในความปกครอง", tFont, PdfBrushes.Black, new PointF(w + 30, 130));
            graphics11.DrawString("3.สร้างสัมพันธภาพที่ดีกับผู้ปกครองและนักเรียน ", tFont, PdfBrushes.Black, new PointF(w + 30, 150));
            graphics11.DrawString("4.ได้รับทราบปัญหาที่แท้จริงของนักเรียน ", tFont, PdfBrushes.Black, new PointF(w + 30, 170));
            graphics11.DrawString("ผลดีต่อผู้ปกครอง", bFont, PdfBrushes.Black, new PointF(w + 30, 190));
            graphics11.DrawString("1.ได้ทราบพฤติกรรมของนักเรียนขณะที่อยู่โรงเรียน", tFont, PdfBrushes.Black, new PointF(w + 30, 210));
            graphics11.DrawString("2.สามารถติดต่อสอบถามหรือปรึกษาปัญหาของบุตรหลานกับครู", tFont, PdfBrushes.Black, new PointF(w + 30, 230));
            graphics11.DrawString("3.สามารถสอบถามข้อสงสัยในกิจกรรมต่างๆ ของโรงเรียน", tFont, PdfBrushes.Black, new PointF(w + 30, 250));
            graphics11.DrawString("4.มีความมั่นใจในการดูแลนักเรียนจากครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 30, 270));
            graphics11.DrawString("5.มีความสัมพันธ์ที่ดีระหว่างครูและผู้ปกครอง", tFont, PdfBrushes.Black, new PointF(w + 30, 290));
            graphics11.DrawString("ผลดีต่อนักเรียน", bFont, PdfBrushes.Black, new PointF(w + 30, 310));
            graphics11.DrawString("1.นักเรียนที่มีความสามารถด้านต่างๆ ได้รับการส่งเสริมและพัฒนาตามศักยภาพ", tFont, PdfBrushes.Black, new PointF(w + 30, 330));
            graphics11.DrawString("2.นักเรียนได้รับการดูแลช่วยเหลือจากครูที่ปรึกษาตรงกับความต้องการ ", tFont, PdfBrushes.Black, new PointF(w + 30, 350));
            graphics11.DrawString("3.เป็นการสร้างสัมพันธ์ที่ดีระหว่างนักเรียนกับครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 30, 370));
            graphics11.DrawString("6.ปัญหา/อุปสรรค/ข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(w, 390));
            graphics11.DrawString("ปัญหา/อุปสรรค", bFont, PdfBrushes.Black, new PointF(w + 20, 410));
            graphics11.DrawString("จากการออกเยี่ยมบ้านพบปัญหาดังต่อไปนี้", tFont, PdfBrushes.Black, new PointF(w + 30, 430));
            graphics11.DrawString("1.ไม่พพผู้ปกครองในวันที่ออกไปเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w + 30, 450));
            graphics11.DrawString("2.การคมนาคมที่ไปบ้านนักเรียนบางหมู่บ้านไม่สะดวก", tFont, PdfBrushes.Black, new PointF(w + 30, 470));
            graphics11.DrawString("3.การสื่อสารสัญญาณโทรศัทพ์ไม่ดี", tFont, PdfBrushes.Black, new PointF(w + 30, 490));
            graphics11.DrawString("4.นักเรียนเขียนแผนที่บ้านของนักเรียนเข้าใจยาก", tFont, PdfBrushes.Black, new PointF(w + 30, 510));
            graphics11.DrawString("5.เบอร์โทรศัทพ์ที่ให้ไว้บางครั้งไม่มีคนรับสายในการสอบถามเส้นทางและที่ตั้งของบ้านนักเรียน", tFont, PdfBrushes.Black, new PointF(w + 30, 530));
            graphics11.DrawString("ข้อเสนอแนะ", bFont, PdfBrushes.Black, new PointF(w + 20, 550));
            graphics11.DrawString("1.ควรมีการวางแผนนัดเวลากับนักเรียนผู้ปกครองก่อนออกไปเยี่ยมบ้าน", tFont, PdfBrushes.Black, new PointF(w + 30, 570));
            graphics11.DrawString("2.ควรมีการวางแผนการเดินทางก่อนเดินทางไปพบผู้ปกครอง", tFont, PdfBrushes.Black, new PointF(w + 30, 590));
            graphics11.DrawString("3.ควรมีการเตรียมเอกสารที่เกี่ยวข้องกับข้อมูลนักเรียนให้พร้อมก่อนออกเดินทาง", tFont, PdfBrushes.Black, new PointF(w + 30, 610));
            graphics11.DrawString("5.สรุปผล", bFont, PdfBrushes.Black, new PointF(w, 630));
            graphics11.DrawString("การออกเยี่ยมบ้านนักเรียน มีเป้าหมายหลักคือ ต้องการทราบพฤติกรรมเกี่ยวกับนักเรียน ได้เห็นชีวิต", tFont, PdfBrushes.Black, new PointF(w + 30, 650));
            graphics11.DrawString("ความเป็นอยู่ ทราบปัญหาของนักเรียน เพื่อที่จะได้นำมาร่วมมือกันแก้ไขปัญหา", tFont, PdfBrushes.Black, new PointF(w, 670));


            ///หน้า 11
            ///
            PdfGraphics graphics12 = page12.Graphics;
            graphics12.DrawString("8", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics12.DrawString("รายชื่อนักเรียน " + sqlacc[0].s_floor + "/" + sqlacc[0].room_id, bFont, PdfBrushes.Black, new PointF(190, 30));
            graphics12.DrawString("ที่ได้รับการเยี่ยมบ้าน ปีการศึกษา " + sqldatasetting.s_year, bFont, PdfBrushes.Black, new PointF(170, 50));

            ///ตาราง
            ///
            //Create a new PDF light table instance.
            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            System.Data.DataTable dataTable = new System.Data.DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("ที่อยู่");
            dataTable.Columns.Add("ผู้ปกครอง");
            dataTable.Columns.Add("เบอร์ติดต่อ");
            int no = 1;
            foreach (var datastu in sqlstu)
            {
                var address = studata.Where(x => x.s_code == datastu.s_code).FirstOrDefault();
                var add = "";
                var tel = "";
                var parent = "";
                if (address != null)
                {
                    add = "บ้านเลขที่ " + address.housenumber + " หมู่ที่ " + address.Moo + " หมู่บ้าน " + address.village + " ถนน " + address.road + " ซอย " + address.alley + " ต." + address.Subdistricts.name_in_thai + " อ." + address.Districts.name_in_thai + " จ." + address.Provinces.name_in_thai;
                    tel = datastu.s_tel;
                    parent = address.parentname;
                }
                else
                {
                    add = "ยังไม่ได้เยี่ยมบ้าน";
                    tel = "-";
                    parent = "-";
                }

                dataTable.Rows.Add(new object[] { no, datastu.titleId + "" + datastu.s_fname + " " + datastu.s_lname, add, parent, tel });
                no += 1;
            }

            //Assign data source.
            table.DataSource = dataTable;
            //Create PDF light table build style settings instance.
            PdfCellStyle headerStyle = new PdfCellStyle(ttFont, PdfBrushes.Black, PdfPens.DarkBlue);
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
            PdfStringFormat format2 = new PdfStringFormat();
            PdfStringFormat format3 = new PdfStringFormat();
            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;
            format2.LineAlignment = PdfVerticalAlignment.Top;
            format3.Alignment = PdfTextAlignment.Center;
            format3.LineAlignment = PdfVerticalAlignment.Top;
            //Set the line Alignment
            // format2.LineAlignment = PdfVerticalAlignment.Middle;
            table.Columns[0].Width = 30;
            table.Columns[4].Width = 70;
            table.Columns[0].StringFormat = format3;
            table.Columns[1].StringFormat = format2;
            table.Columns[2].StringFormat = format2;
            table.Columns[3].StringFormat = format2;
            table.Columns[4].StringFormat = format3;
            table.Draw(page12, new PointF(0, 70));



            PdfDocumentPageCollection docPages = document.Pages;
            //  docPages.Add();


            ///หน้า 12
            ///
            PdfGraphics graphics13 = docPages.Add().Graphics;
            int sumaccvisit = studata.Count();
            graphics13.DrawString("9", tFont, PdfBrushes.Black, new PointF(240, 0));
            graphics13.DrawString("แบบสรุปผลการเยี่ยมบ้านนักเรียน", bFont, PdfBrushes.Black, new PointF(180, 30));
            graphics13.DrawString(sqlacc[0].s_floor + "/" + sqlacc[0].room_id, bFont, PdfBrushes.Black, new PointF(230, 50));
            graphics13.DrawString("1.จำนวนนักเรียน ", bFont, PdfBrushes.Black, new PointF(w, 70));
            graphics13.DrawString("1.1 จำนวนนักเรียนทั้งหมด " + accsum + " คน จำนวนนักเรียนที่เยี่ยมบ้าน " + sumaccvisit + " คน", tFont, PdfBrushes.Black, new PointF(w + 30, 90));
            graphics13.DrawString("คิดเป็นร้อยละ " + ((sumaccvisit * 100) / accsum).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 40, 110));
            graphics13.DrawString("2.ภูมิลำเนานักเรียน ", bFont, PdfBrushes.Black, new PointF(w, 130));
            graphics13.DrawString("2.1 อาศัยอยู่ในอำเภอ " + sqldatasetting.Districts.name_in_thai + " จำนวน " + studata.Count(x => x.s_prefecture == sqldatasetting.s_districts) + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.s_prefecture == sqldatasetting.s_districts) * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 150));
            graphics13.DrawString("2.2 อาศัยอยู่นอกอำเภอ " + sqldatasetting.Districts.name_in_thai + " จำนวน " + studata.Count(x => x.s_prefecture != sqldatasetting.s_districts) + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.s_prefecture != sqldatasetting.s_districts) * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 170));
            graphics13.DrawString("3.สถานภาพของบิดามารดา ", bFont, PdfBrushes.Black, new PointF(w, 190));
            graphics13.DrawString("3.1 อยู่ด้วยกัน จำนวน " + studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.parentalstatus == "อยู่ด้วยกัน") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 210));
            graphics13.DrawString("3.2 แยกกันอยู่ จำนวน " + studata.Count(x => x.parentalstatus == "แยกกันอยู่") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.parentalstatus == "แยกกันอยู่") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 230));
            graphics13.DrawString("3.3 หย่าร้าง จำนวน " + studata.Count(x => x.parentalstatus == "หย่าร้าง") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.parentalstatus == "หย่าร้าง") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 250));
            graphics13.DrawString("3.4 บิดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.parentalstatus == "บิดาเสียชีวิต") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 270));
            graphics13.DrawString("3.5 มารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.parentalstatus == "มารดาเสียชีวิต") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 290));
            graphics13.DrawString("3.6 ทั้งบิดาและมารดาเสียชีวิต จำนวน " + studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.parentalstatus == "ทั้งบิดาและมารดาเสียชีวิต") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 310));
            graphics13.DrawString("3.7 อื่นๆ จำนวน " + studata.Count(x => x.parentalstatus == "อื่นๆ") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.parentalstatus == "อื่นๆ") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 330));
            graphics13.DrawString("4.บุคคลที่นักเรียนอาศัยอยู่ด้วย ", bFont, PdfBrushes.Black, new PointF(w, 350));
            graphics13.DrawString("4.1 อยู่กับบิดาและมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดาและมารดา") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.live == "อยู่กับบิดาและมารดา") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 370));
            graphics13.DrawString("4.2 อยู่กับบิดา จำนวน " + studata.Count(x => x.live == "อยู่กับบิดา") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.live == "อยู่กับบิดา") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 390));
            graphics13.DrawString("4.3 อยู่กับมารดา จำนวน " + studata.Count(x => x.live == "อยู่กับมารดา") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.live == "อยู่กับมารดา") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 410));
            graphics13.DrawString("4.4 อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.live == "อยู่กับพี่น้อง/น้อง(ไม่ได้อยู่กับบิดา มารดา)") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 430));
            graphics13.DrawString("4.5 อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา) จำนวน " + studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.live == "อยู่กับญาติผู้ใหญ่/ผู้ปกครอง(ที่ไม่ใช่บิดา มารดา)") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 450));
            graphics13.DrawString("4.6 พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า) จำนวน " + studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.live == "พักอาศัยอยู่คนเดียว(เช่าหอพัก/บ้านเช่า)") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 470));
            graphics13.DrawString("4.7 อยู่กับเพื่อน/คนรู้จัก จำนวน " + studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.live == "อยู่กับเพื่อน/คนรู้จัก") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 490));
            graphics13.DrawString("4.8 อื่นๆ จำนวน " + studata.Count(x => x.live == "อื่นๆ") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.live == "อื่นๆ") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 510));
            graphics13.DrawString("5.ที่อยู่อาศัย ", bFont, PdfBrushes.Black, new PointF(w, 530));
            graphics13.DrawString("5.1 ตนเอง(พ่อแม่) จำนวน " + studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)") + " คน คิดเป็นร้อยละ " + ((studata.Count(x => x.residenceof == "ตนเอง(พ่อแม่)") * 100) / sumaccvisit).ToString("#,###.00"), tFont, PdfBrushes.Black, new PointF(w + 30, 550));

            // PdfPageNumberField pageNumber = new PdfPageNumberField(ttFont);
            // pageNumber.NumberStyle = PdfNumberStyle.Numeric;

            // pageNumber.Draw(page12.Graphics);



            //this.AddDocumentFooter(document, "@Copyright 2022");
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "รายงานการเยี่ยมบ้าน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
            return View();
        }
        [SessionCheck]
        public IActionResult reportsdq()
        {
            ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
            ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
            return View();
        }
        List<level> Getlevel1(string s_code)
        {
            List<level> data = _context.level.Where(z => z.s_code == s_code).ToList();
            return data;
        }
        public List<room> Getlrrom1(string s_code, string levelId)
        {
            List<room> data = _context.room.Where(z => z.s_code == s_code && z.level_id == levelId).ToList();
            return data;
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> reportsdq(string datepickerstart1, int term, string s_floor, int room_id, string type)
        {
            var sql = await _context.sdq.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.year == datepickerstart1 && x.s_floor == s_floor && x.room_id == room_id).ToListAsync();
            var sqlacc = await _context.account.Where(x => x.s_floor == s_floor && x.room_id == room_id && x.g_Code == 2 && x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
            var sqlstu = await _context.student.Where(x => x.s_floor == s_floor && x.room_id == room_id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
            var sdqdata = sql.Where(x => x.s_floor == s_floor && x.room_id == room_id && x.ss_code == HttpContext.Session.GetString("s_code")).ToList();
            if (type == "1")
            {
                if (sql.Count() == 0)
                {
                    Notify("ไม่พบข้อมูลปีการศึกษา " + datepickerstart1 + " เทอม " + term + " สายชั้น " + s_floor + " ห้อง " + room_id, "ตรวจสอบ", notificationType: NotificationType.error);
                    ViewBag.datetimesatrt1 = datepickerstart1;
                    ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
                    ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
                    return View("reportsdq");
                }
                if (sqlstu.Count != sql.Count(x => x.type == "1"))
                {
                    Notify("นักเรียนกรอกข้อมูลยังไม่ครบ ปีการศึกษา " + datepickerstart1 + " เทอม " + term + " สายชั้น " + s_floor + " ห้อง " + room_id, "ตรวจสอบ", notificationType: NotificationType.error);
                    ViewBag.datetimesatrt1 = datepickerstart1;
                    ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
                    ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
                    return View("reportsdq");
                }
                if (sqlstu.Count != sql.Count(x => x.type == "2"))
                {
                    Notify("ผู้ปกครองกรอกข้อมูลยังไม่ครบ ปีการศึกษา " + datepickerstart1 + " เทอม " + term + " สายชั้น " + s_floor + " ห้อง " + room_id, "ตรวจสอบ", notificationType: NotificationType.error);
                    ViewBag.datetimesatrt1 = datepickerstart1;
                    ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
                    ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
                    return View("reportsdq");
                }
                if (sqlstu.Count != sql.Count(x => x.type == "3"))
                {
                    Notify("ครูที่ปรึกษากรอกข้อมูลยังไม่ครบ ปีการศึกษา " + datepickerstart1 + " เทอม " + term + " สายชั้น " + s_floor + " ห้อง " + room_id, "ตรวจสอบ", notificationType: NotificationType.error);
                    ViewBag.datetimesatrt1 = datepickerstart1;
                    ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
                    ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
                    return View("reportsdq");
                }
            }

            //  Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(genpdfkey);
            //Create a new PDF document
            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);

            string pathpic = _env.WebRootPath + "/Uploads/logo/" + HttpContext.Session.GetString("logo");
            FileStream imageStream = new FileStream(pathpic, FileMode.Open, FileAccess.Read);
            PdfBitmap image = new PdfBitmap(imageStream);

            string pathpic2 = _env.WebRootPath + "/img/check.png";
            FileStream imageStream2 = new FileStream(pathpic2, FileMode.Open, FileAccess.Read);
            PdfBitmap image2 = new PdfBitmap(imageStream2);

            string pathpic3 = _env.WebRootPath + "/img/eri.png";
            FileStream imageStream3 = new FileStream(pathpic3, FileMode.Open, FileAccess.Read);
            PdfBitmap image3 = new PdfBitmap(imageStream3);

            var sqldatasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Provinces).Include(x => x.Districts).Include(x => x.Subdistricts).FirstOrDefaultAsync();
            string pathpic1 = _env.WebRootPath + "/Uploads/logo/" + sqldatasetting.PhotoUrl;
            FileStream imageStream1 = new FileStream(pathpic1, FileMode.Open, FileAccess.Read);
            PdfBitmap image1 = new PdfBitmap(imageStream1);

            //ตราครุต
            string pathpic11 = _env.WebRootPath + "/img/t1.png";
            FileStream imageStream11 = new FileStream(pathpic11, FileMode.Open, FileAccess.Read);
            PdfBitmap image11 = new PdfBitmap(imageStream11);

            //เส้นใต้
            string pathpic12 = _env.WebRootPath + "/img/1234.png";
            FileStream imageStream12 = new FileStream(pathpic12, FileMode.Open, FileAccess.Read);
            PdfBitmap image12 = new PdfBitmap(imageStream12);



            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
            PdfTrueTypeFont ttFont = new PdfTrueTypeFont(fontStream, 14, PdfFontStyle.Regular);
            PdfTrueTypeFont tttFont = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Regular);
            int w = 35;


            ///เริ่มสร้างรายงาน
            PdfPage page1 = document.Pages.Add(); PdfPage page2 = document.Pages.Add(); //PdfPage page3 = document.Pages.Add();
                                                                                        // PdfPage page3 = document.Pages.Add();
                                                                                        //หน้าปก

            ///จัดตัวหนังสือตรงกลาง
            ///
            int xx = 10;

            int ww1 = 500;
            int hh1 = 100;
            int ww2 = 200;
            int ww3 = 250;
            PdfStringFormat format1 = new PdfStringFormat();
            format1.Alignment = PdfTextAlignment.Center;


            PdfGraphics graphics1 = page1.Graphics;
            graphics1.DrawImage(image1, new RectangleF(w + 190, 0, 60, 70));
            graphics1.DrawString("รายงาน SDQ", BFont, PdfBrushes.Black, new RectangleF(xx, 70, ww1, hh1), format1);
            graphics1.DrawString("ปีการศึกษา " + datepickerstart1, BFont, PdfBrushes.Black, new RectangleF(xx, 90, ww1, hh1), format1);
            graphics1.DrawString("ชั้นมัธยมศึกษาปีที่ " + s_floor + "/" + room_id, BFont, PdfBrushes.Black, new RectangleF(xx, 110, ww1, hh1), format1);
            graphics1.DrawString("โดย", BFont, PdfBrushes.Black, new RectangleF(xx, 230, ww1, hh1), format1);

            int w1 = 30;
            int x = 170;
            int y = 250;
            int z = 0;
            string nameacc = "";
            foreach (var acc in sqlacc)
            {
                if (z > 0)
                {
                    nameacc += "และ";
                }
                nameacc += acc.Fullname;

                graphics1.DrawString(acc.Fullname, BFont, PdfBrushes.Black, new RectangleF(xx, y += 20, ww1, hh1), format1);
                graphics1.DrawString("ครูที่ปรึกษา", BFont, PdfBrushes.Black, new RectangleF(xx, y += 20, ww1, hh1), format1);
                y += 40;
                z += 1;
            }
            graphics1.DrawString("งานระบบดูแลช่วยเหลือนักเรียน", BFont, PdfBrushes.Black, new RectangleF(xx, 670, ww1, hh1), format1);
            graphics1.DrawString("กลุ่มบริหารทั่วไป " + sqldatasetting.s_name, BFont, PdfBrushes.Black, new RectangleF(xx, 690, ww1, hh1), format1);
            graphics1.DrawString(sqldatasetting.Affiliation, BFont, PdfBrushes.Black, new RectangleF(xx, 710, ww1, hh1), format1);

            //บันทึกข้อความ
            //หน้าที่ 2 บันทึกข้อความ
            PdfGraphics graphics2 = page2.Graphics;
            graphics2.DrawImage(image11, new RectangleF(w, 0, 60, 60));
            //Draw the text
            graphics2.DrawString("บันทึกข้อความ", BFont, PdfBrushes.Black, new PointF(220, 8));
            graphics2.DrawString("ส่วนราชการ", bFont, PdfBrushes.Black, new PointF(w, 65));
            graphics2.DrawString(HttpContext.Session.GetString("s_name"), tFont, PdfBrushes.Black, new PointF(95, 65));
            graphics2.DrawString("ที่ ", bFont, PdfBrushes.Black, new PointF(w, 85));
            graphics2.DrawString("วันที่       เดือน                           พ.ศ.", tFont, PdfBrushes.Black, new PointF(240, 85));
            graphics2.DrawString("เรื่อง ส่งรายงานสรุปผลการคัดกรองและช่วยเหลือนักเรียนเป็นรายบุคคล ปีการศึกษา " + sqldatasetting.s_year, bFont, PdfBrushes.Black, new PointF(w, 105));

            graphics2.DrawString("___________________________________________________________________________", bFont, PdfBrushes.Black, new PointF(w, 115));


            graphics2.DrawString("เรียน ผู้อำนวยการ" + HttpContext.Session.GetString("s_name"), bFont, PdfBrushes.Black, new PointF(w, 135));

            graphics2.DrawString("ตามที่" + sqldatasetting.s_name + " แต่งตั้งข้าพเจ้า " + nameacc, tFont, PdfBrushes.Black, new PointF(w + 30, 155));
            int accsum = sqlstu.Count();
            graphics2.DrawString("เป็นครูที่ปรึกษาสายชั้น " + s_floor + "/" + room_id + " มีนักเรียนในที่ปรึกษาจำนวน " + accsum + " คน และตามที่งานระบบช่วยเหลือนักเรียน", tFont, PdfBrushes.Black, new PointF(w, 175));
            graphics2.DrawString("มีการให้ครูที่ปรึกษาดำเนินการจัดทำแบบคัดกรองและช่วยเหลือ นักเรียนเป็นรายบุคคล โดยใช้แบบคัดกรองนักเรียน", tFont, PdfBrushes.Black, new PointF(w, 195));
            graphics2.DrawString("เป็นรายบุคคล ประจำปีการศึกษา " + sqldatasetting.s_year + " โดยจัดกิจกรรมดูแลช่วยเหลือนักเรียน การแก้ปัญหาหลายรูปแบบส่งผล", tFont, PdfBrushes.Black, new PointF(w, 215));
            graphics2.DrawString("ให้นักเรียนมีพฤติกรรมโดยภาพรวม ดี", tFont, PdfBrushes.Black, new PointF(w, 235));
            graphics2.DrawString("บัดนี้ ข้าพเจ้าได้ดำเนินการเป็นที่เรียบร้อยแล้ว จึงรายงานสรุปผลการคัดกรอง และการช่วยเหลือ", tFont, PdfBrushes.Black, new PointF(w + 30, 255));
            graphics2.DrawString("นักเรียนเป็นรายบุคคล ชั้น " + s_floor + "/" + room_id + " ดังเอกสารที่แนบมาด้วย", tFont, PdfBrushes.Black, new PointF(w, 275));
            graphics2.DrawString("", tFont, PdfBrushes.Black, new PointF(w + 40, 295));
            //graphics2.DrawString("เสร็จเรียบร้อยแล้ว จึงรายงานผลการดำเนินการเยี่ยมบ้านนักเรียน ดังรายละเอียดที่แนบมาพร้อมนี้", tFont, PdfBrushes.Black, new PointF(w, 315));
            graphics2.DrawString("จึงเรียนมาเพื่อโปรดทราบ", tFont, PdfBrushes.Black, new PointF(w + 30, 315));
            graphics2.DrawString("(" + sqlacc[0].Fullname + ")", tFont, PdfBrushes.Black, new PointF(w + 250, 400));
            graphics2.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 270, 420));
            if (sqlacc.Count > 1)
            {
                graphics2.DrawString("(" + sqlacc[1].Fullname + ")", tFont, PdfBrushes.Black, new PointF(w + 250, 470));
                graphics2.DrawString("ครูที่ปรึกษา", tFont, PdfBrushes.Black, new PointF(w + 270, 490));
            }
            int sumstu = sqlstu.Count();
            //สรุป
            //หน้าที่ 2 บันทึกข้อความ
            // PdfGraphics graphics3 = page3.Graphics;
            //  graphics3.DrawString("สรุปรายงานระบบดูแลช่วยเหลือนักเรียน SDQ", BFont, PdfBrushes.Black, new PointF(100, 8));
            // graphics3.DrawString("1.นักเรียนประเมินตนเอง", bFont, PdfBrushes.Black, new PointF(w, 40));
            //  graphics3.DrawImage(image12, new RectangleF(10 , 60, 480, 260));

            // graphics3.DrawString(sumstu+" คน", tFont, PdfBrushes.Black, new PointF(w+10, 140));
            //  graphics3.DrawString(sumstu + " คน", tFont, PdfBrushes.Black, new PointF(w + 10, 280));
            PdfCellStyle headerStyle = new PdfCellStyle(ttFont, PdfBrushes.Black, PdfPens.DarkBlue);
            headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(160, 160, 160));
            headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = ttFont;
            defStyle.BackgroundBrush = PdfBrushes.White;
            // defStyle.BordetrPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            PdfCellStyle defStyle1 = new PdfCellStyle();
            defStyle1.Font = tttFont;
            defStyle1.BackgroundBrush = PdfBrushes.White;
            // defStyle.BordetrPen = borderPen;
            defStyle1.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            //Set layout properties
            PdfLayoutFormat format = new PdfLayoutFormat();
            format.Layout = PdfLayoutType.Paginate;
            // table.Style.DefaultStyle = defStyle;
            PdfStringFormat format2 = new PdfStringFormat();
            PdfStringFormat format3 = new PdfStringFormat();
            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;
            format2.LineAlignment = PdfVerticalAlignment.Top;
            format3.Alignment = PdfTextAlignment.Center;
            format3.LineAlignment = PdfVerticalAlignment.Top;
            PdfSection section = document.Sections.Add();
            decimal sumg1 = 0, sumg2 = 0, sumg3 = 0, sumg4 = 0, sumg5 = 0, sumg = 0;
            int d1_1 = 0, d1_2 = 0, d1_3 = 0, d1_4 = 0, d1_5 = 0, d1_6 = 0, d2_5 = 0, d2_2 = 0, d2_3 = 0, d3_1 = 0, d3_2 = 0, d3_3 = 0, d4_1 = 0, d4_2 = 0, d4_3 = 0, d5_1 = 0, d5_2 = 0, d5_3 = 0;

            ////สรุปกราฟ
            ///
            for (int j = 1; j <= 3; j++)
            {

                PdfPage page11 = section.Pages.Add();
                PdfGraphics graphics20 = page11.Graphics;



                graphics20.DrawString("การแปรผลคะแนน SDQ ระบบดูแล ช่วยเหลือนักเรียน", bFont, PdfBrushes.Black, new PointF(160, 0));
                if (j == 1)
                {
                    graphics20.DrawString("นักเรียนประเมินตนเอง", tFont, PdfBrushes.Black, new PointF(210, 20));
                }
                else if (j == 2)
                {
                    graphics20.DrawString("ผู้ปกครองประเมินนักเรียน", tFont, PdfBrushes.Black, new PointF(210, 20));
                }
                else if (j == 3)
                {
                    graphics20.DrawString("ครูประเมินนักเรียน", tFont, PdfBrushes.Black, new PointF(210, 20));
                }

                graphics20.DrawString("สายชั้น " + s_floor + "/" + room_id, tFont, PdfBrushes.Black, new PointF(220, 40));
                ///ตารางตอนที่ 2
                ///
                PdfLightTable table1_1 = new PdfLightTable();
                table1_1.DataSourceType = PdfLightTableDataSourceType.TableDirect;
                PdfColumnCollection tableColumns1_1 = table1_1.Columns;
                // Creating Columns
                tableColumns1_1.Add(new PdfColumn("เลขที่"));
                tableColumns1_1.Add(new PdfColumn("ชื่อ-สกุล"));
                tableColumns1_1.Add(new PdfColumn("1.ด้านอารมณ์"));
                tableColumns1_1.Add(new PdfColumn("2.ความประพฤติ"));
                tableColumns1_1.Add(new PdfColumn("3.ไม่อยู่นิ่ง"));
                tableColumns1_1.Add(new PdfColumn("4.สัมพันธ์เพื่อน"));
                tableColumns1_1.Add(new PdfColumn("5.ทางสังคม"));
                tableColumns1_1.Add(new PdfColumn("ภาพรวม 4 ด้าน"));

                PdfRowCollection rows1_1 = table1_1.Rows;
                int xy = 1;
                int g1_1 = 0, g1_2 = 0, g1_3 = 0, g2_1 = 0, g2_2 = 0, g2_3 = 0, g3_1 = 0, g3_2 = 0, g3_3 = 0, g4_1 = 0, g4_2 = 0, g4_3 = 0, g5_1 = 0, g5_2 = 0, g1 = 0, g2 = 0, g3 = 0;

                string str1, str2, str3, str4, str5, strsum;
                foreach (var t in sqlstu)
                {
                    var sbb = sdqdata.Where(x => x.s_code == t.s_code && x.type == j.ToString()).FirstOrDefault();
                    if (sbb == null)
                    {
                        str1 = "-";
                        str2 = "-";
                        str3 = "-";
                        str4 = "-";
                        str5 = "-";
                        strsum = "-";
                    }
                    else
                    {
                        str1 = _Dayof.gesdq1_1(sbb)[1];
                        d1_1 += Convert.ToInt32(_Dayof.gesdq1_1(sbb)[0]);

                        if (str1 == "ปกติ")
                        {
                            g1_1 += 1;
                        }
                        else if (str1 == "เสี่ยง")
                        {
                            g1_2 += 1;
                        }
                        else if (str1 == "มีปัญหา")
                        {
                            g1_3 += 1;
                        }
                        str2 = _Dayof.gesdq1_2(sbb)[1];
                        d1_2 += Convert.ToInt32(_Dayof.gesdq1_2(sbb)[0]);
                        if (str2 == "ปกติ")
                        {
                            g2_1 += 1;
                        }
                        else if (str2 == "เสี่ยง")
                        {
                            g2_2 += 1;
                        }
                        else if (str2 == "มีปัญหา")
                        {
                            g2_3 += 1;
                        }
                        str3 = _Dayof.gesdq1_3(sbb)[1];
                        d1_3 += Convert.ToInt32(_Dayof.gesdq1_3(sbb)[0]);
                        if (str3 == "ปกติ")
                        {
                            g3_1 += 1;
                        }
                        else if (str3 == "เสี่ยง")
                        {
                            g3_2 += 1;
                        }
                        else if (str3 == "มีปัญหา")
                        {
                            g3_3 += 1;
                        }
                        str4 = _Dayof.gesdq1_4(sbb)[1];
                        d1_4 += Convert.ToInt32(_Dayof.gesdq1_4(sbb)[0]);
                        if (str4 == "ปกติ")
                        {
                            g4_1 += 1;
                        }
                        else if (str4 == "เสี่ยง")
                        {
                            g4_2 += 1;
                        }
                        else if (str4 == "มีปัญหา")
                        {
                            g4_3 += 1;
                        }
                        str5 = _Dayof.gesdq1_5(sbb)[1];
                        if (str5 == "มีจุดแข็ง")
                        {
                            g5_1 += 1;
                        }
                        else if (str5 == "ไม่มีจุดแข็ง")
                        {
                            g5_2 += 1;
                        }

                        strsum = _Dayof.gensdq(sbb);
                        if (strsum == "ปกติ")
                        {
                            g1 += 1;
                        }
                        else if (strsum == "เสี่ยง")
                        {
                            g2 += 1;
                        }
                        else if (strsum == "มีปัญหา")
                        {
                            g3 += 1;
                        }
                    }

                    rows1_1.Add(new object[] { xy, t.titleId + "" + t.s_fname + " " + t.s_lname, str1, str2, str3, str4, str5, strsum });
                    xy += 1;
                }

                ///สรุป
                PdfPage page11_1 = section.Pages.Add();
                PdfGraphics graphics11_1 = page11_1.Graphics;

                graphics11_1.DrawString("สรุปรายงานระบบดูแลช่วยเหลือนักเรียน SDQ", BFont, PdfBrushes.Black, new PointF(100, 8));
                if (j == 1)
                {
                    graphics11_1.DrawString("1.นักเรียนประเมินตนเอง", bFont, PdfBrushes.Black, new PointF(w, 40));
                }
                else if (j == 2)
                {
                    graphics11_1.DrawString("2.ผู้ปกครองประเมินนักเรียน", bFont, PdfBrushes.Black, new PointF(w, 40));
                }
                else if (j == 3)
                {
                    graphics11_1.DrawString("3.ครูประเมินนักเรียน", bFont, PdfBrushes.Black, new PointF(w, 40));
                }

                graphics11_1.DrawImage(image12, new RectangleF(10, 60, 480, 285));


                ///ปกติ
                graphics11_1.DrawString(sumstu + " คน", tFont, PdfBrushes.Black, new PointF(w + 10, 140));
                graphics11_1.DrawString(sumstu + " คน", tFont, PdfBrushes.Black, new PointF(w + 10, 300));
                graphics11_1.DrawString(g1_1.ToString(), tFont, PdfBrushes.Black, new PointF(w + 270, 117));
                graphics11_1.DrawString(g2_1.ToString(), tFont, PdfBrushes.Black, new PointF(w + 270, 137));
                graphics11_1.DrawString(g3_1.ToString(), tFont, PdfBrushes.Black, new PointF(w + 270, 155));
                graphics11_1.DrawString(g4_1.ToString(), tFont, PdfBrushes.Black, new PointF(w + 270, 175));
                graphics11_1.DrawString(g1.ToString(), tFont, PdfBrushes.Black, new PointF(w + 270, 193));

                ///เสี่ยง
                graphics11_1.DrawString(g1_2.ToString(), tFont, PdfBrushes.Black, new PointF(w + 340, 117));
                graphics11_1.DrawString(g2_2.ToString(), tFont, PdfBrushes.Black, new PointF(w + 340, 137));
                graphics11_1.DrawString(g3_2.ToString(), tFont, PdfBrushes.Black, new PointF(w + 340, 155));
                graphics11_1.DrawString(g4_2.ToString(), tFont, PdfBrushes.Black, new PointF(w + 340, 175));
                graphics11_1.DrawString(g2.ToString(), tFont, PdfBrushes.Black, new PointF(w + 340, 193));

                ///มีปัญหา
                graphics11_1.DrawString(g1_3.ToString(), tFont, PdfBrushes.Black, new PointF(w + 410, 117));
                graphics11_1.DrawString(g2_3.ToString(), tFont, PdfBrushes.Black, new PointF(w + 410, 137));
                graphics11_1.DrawString(g3_3.ToString(), tFont, PdfBrushes.Black, new PointF(w + 410, 155));
                graphics11_1.DrawString(g4_3.ToString(), tFont, PdfBrushes.Black, new PointF(w + 410, 175));
                graphics11_1.DrawString(g3.ToString(), tFont, PdfBrushes.Black, new PointF(w + 410, 193));

                ////จุดแข็ง
                ///
                graphics11_1.DrawString(g5_1.ToString(), tFont, PdfBrushes.Black, new PointF(w + 290, 305));
                graphics11_1.DrawString(g5_2.ToString(), tFont, PdfBrushes.Black, new PointF(w + 395, 305));


                double s1 = (Convert.ToDouble(g1) * 100) / Convert.ToDouble(sumstu);
                double s2 = (Convert.ToDouble(g2) * 100) / Convert.ToDouble(sumstu);
                double s3 = (Convert.ToDouble(g3) * 100) / Convert.ToDouble(sumstu);

                double s4 = (Convert.ToDouble(g5_1) * 100) / Convert.ToDouble(sumstu);
                double s5 = (Convert.ToDouble(g5_2) * 100) / Convert.ToDouble(sumstu);

                graphics11_1.DrawString(s1.ToString("#.00"), tFont, PdfBrushes.Black, new PointF(w + 265, 210));
                graphics11_1.DrawString(s2.ToString("#.00"), tFont, PdfBrushes.Black, new PointF(w + 335, 210));
                graphics11_1.DrawString(s3.ToString("#.00"), tFont, PdfBrushes.Black, new PointF(w + 405, 210));

                graphics11_1.DrawString(s4.ToString("#.00"), tFont, PdfBrushes.Black, new PointF(w + 285, 323));
                graphics11_1.DrawString(s5.ToString("#.00"), tFont, PdfBrushes.Black, new PointF(w + 390, 323));

                table1_1.Style.HeaderStyle = headerStyle;
                //Show the header row
                table1_1.Style.ShowHeader = true;
                table1_1.Style.DefaultStyle = defStyle1;
                //Repeate header in all the pages
                table1_1.Style.RepeatHeader = true;
                //Set header data from column caption
                table1_1.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                // Draw the table

                table1_1.Columns[0].Width = 25;
                //  table1_1.Columns[0].StringFormat = format2;
                table1_1.Columns[1].Width = 120;
                table1_1.Columns[1].StringFormat = format2;
                table1_1.Columns[3].Width = 65;

                table1_1.Draw(page11, new PointF(20, 60));
            }

            ///สรุปผล

            PdfPage page11_2 = section.Pages.Add();
            PdfGraphics graphics11_2 = page11_2.Graphics;
            graphics11_2.DrawString("สรุปรายงานระบบดูแลช่วยเหลือนักเรียน SDQ", BFont, PdfBrushes.Black, new PointF(130, 0));
            graphics11_2.DrawString("การประเมิน ทั้งหมดของนักเรียน", bFont, PdfBrushes.Black, new PointF(w + 140, 25));
            graphics11_2.DrawString("สายชั้น " + s_floor + "/" + room_id, tFont, PdfBrushes.Black, new PointF(220, 45));

            PdfLightTable table11_2 = new PdfLightTable();
            table11_2.DataSourceType = PdfLightTableDataSourceType.TableDirect;
            PdfColumnCollection tableColumns11_2 = table11_2.Columns;
            // Creating Columns
            tableColumns11_2.Add(new PdfColumn("เลขที่"));
            tableColumns11_2.Add(new PdfColumn("ชื่อ-สกุล"));
            tableColumns11_2.Add(new PdfColumn("1.ด้านอารมณ์"));
            tableColumns11_2.Add(new PdfColumn("2.ความประพฤติ"));
            tableColumns11_2.Add(new PdfColumn("3.ไม่อยู่นิ่ง"));
            tableColumns11_2.Add(new PdfColumn("4.สัมพันธ์เพื่อน"));
            tableColumns11_2.Add(new PdfColumn("5.ทางสังคม"));
            tableColumns11_2.Add(new PdfColumn("ภาพรวม 4 ด้าน"));

            PdfRowCollection rows11_2 = table11_2.Rows;
            int xy1 = 1;
            string st1 = "", st2 = "", st3 = "", st4 = "", st5 = "", stsum = "";
            decimal sumtotol = 0;
            foreach (var t in sqlstu)
            {
                //   var sbb = sdqdata.Where(x => x.s_code == t.s_code && x.type == "1").ToList();
                var totol1 = sdqdata.Where(x => x.s_code == t.s_code && x.type == "1").ToList();
                var totol2 = sdqdata.Where(x => x.s_code == t.s_code && x.type == "2").ToList();
                var totol3 = sdqdata.Where(x => x.s_code == t.s_code && x.type == "3").ToList();
                if (totol1.Count == 0 && totol2.Count == 0 && totol3.Count == 0)
                {
                    st1 = "-";
                    st2 = "-";
                    st3 = "-";
                    st4 = "-";
                    st5 = "-";
                    stsum = "-";
                }
                else
                {

                    if (totol1.Count > 0 && totol2.Count > 0 && totol3.Count > 0)
                    {
                        var d1 = totol1.FirstOrDefault();
                        var d2 = totol2.FirstOrDefault();
                        var d3 = totol3.FirstOrDefault();

                        // ด้านที่ 1
                        var result1 = _Dayof.sumgesdq1_1(d1, d2, d3);
                        st1 = result1?.Length > 1 ? result1[1] : "ไม่สามารถประเมินได้";

                        // ด้านที่ 2–5 + รวม
                        var result2 = _Dayof.sumgesdq1_2(d1, d2, d3);
                        st2 = result2?.Length > 1 ? result2[1] : "ไม่สามารถประเมินได้";

                        var result3 = _Dayof.sumgesdq1_3(d1, d2, d3);
                        st3 = result3?.Length > 1 ? result3[1] : "ไม่สามารถประเมินได้";

                        var result4 = _Dayof.sumgesdq1_4(d1, d2, d3);
                        st4 = result4?.Length > 1 ? result4[1] : "ไม่สามารถประเมินได้";

                        var result5 = _Dayof.sumgesdq1_5(d1, d2, d3);
                        st5 = result5?.Length > 1 ? result5[1] : "ไม่สามารถประเมินได้";

                        stsum = _Dayof.sumgensdq(d1, d2, d3);
                    }
                    else
                    {
                        st1 = st2 = st3 = st4 = st5 = stsum = "ข้อมูลไม่ครบ";
                    }

                }


                rows11_2.Add(new object[] { xy1, t.titleId + "" + t.s_fname + " " + t.s_lname, st1, st2, st3, st4, st5, stsum });
                xy1 += 1;
            }
            table11_2.Style.HeaderStyle = headerStyle;
            //Show the header row
            table11_2.Style.ShowHeader = true;
            table11_2.Style.DefaultStyle = defStyle1;
            //Repeate header in all the pages
            table11_2.Style.RepeatHeader = true;
            //Set header data from column caption
            table11_2.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            // Draw the table

            table11_2.Columns[0].Width = 25;
            //  table1_1.Columns[0].StringFormat = format2;
            table11_2.Columns[1].Width = 120;
            table11_2.Columns[1].StringFormat = format2;
            table11_2.Columns[3].Width = 65;

            table11_2.Draw(page11_2, new PointF(20, 65));




            ////แปลผล EQ
            ///
            PdfPage pageeq1 = section.Pages.Add();
            PdfGraphics graphicseq1 = pageeq1.Graphics;

            string pathpiceq1 = _env.WebRootPath + "/img/eq1.png";
            FileStream imageStreameq1 = new FileStream(pathpiceq1, FileMode.Open, FileAccess.Read);
            PdfBitmap imageeq1 = new PdfBitmap(imageStreameq1);

            int xeq1 = 0;
            graphicseq1.DrawString("สรุปรายงานการประเมินความฉลาดทางอารมณ์ (EQ)", BFont, PdfBrushes.Black, new PointF(180, xeq1));
            ///แปลผลนักเรียน

            var t1 = sql.Where(x => x.type == "1").ToList();//นักเรียน
            var t2 = sql.Where(x => x.type == "2").ToList();//ผู้ปกครอง
            var t3 = sql.Where(x => x.type == "3").ToList();//ครู
            int no = 1;

            //นักเรียน
            foreach (var tt1 in t1)
            {
                PdfPage page1_11 = section.Pages.Add();
                PdfGraphics graphics1_11 = page1_11.Graphics;
                graphics1_11.DrawString("ภาคผนวก", BFont, PdfBrushes.Black, new PointF(220, 300));
                graphics1_11.DrawString("นักเรียนประเมินตอนเอง", BFont, PdfBrushes.Black, new PointF(180, 320));
                PdfPage page33 = section.Pages.Add();
                PdfGraphics graphics20 = page33.Graphics;
                int x20 = 0;
                graphics20.DrawImage(image1, new RectangleF(w + 200, 0, 60, 70));
                string nn = Convert.ToString(sqldatasetting.s_name + " อำเภอ" + sqldatasetting.Districts.name_in_thai + " จังหวัด" + sqldatasetting.Provinces.name_in_thai);
                int xx1 = (380 - nn.Length) / 2;

                graphics20.DrawString(nn, bFont, PdfBrushes.Black, new PointF(xx1, x20 += 70));
                graphics20.DrawString("ผลการประเมินพฤติกรรมนักเรียน (SDQ)", bFont, PdfBrushes.Black, new PointF(190, x20 += 20));
                graphics20.DrawString("(นักเรียนประเมินตนเอง)", bFont, PdfBrushes.Black, new PointF(210, x20 += 20));
                graphics20.DrawString("ตอนที่ 1 ข้อมูลพื้นฐาน", bFont, PdfBrushes.Black, new PointF(w, x20 += 20));
                graphics20.DrawString("ชื่อ" + tt1.titleId + "" + tt1.s_fname + " นามสกุล " + tt1.s_lname + " สายชั้น " + s_floor + " ห้อง " + room_id, tFont, PdfBrushes.Black, new PointF(w + 20, x20 += 20));
                graphics20.DrawString("เลขประจำตัว " + tt1.s_code + " เลขที่ " + no, tFont, PdfBrushes.Black, new PointF(w + 20, x20 += 20));
                graphics20.DrawString("ตอนที่ 2 ผลการวิเคราะห์ข้อมูล SDQ", bFont, PdfBrushes.Black, new PointF(w, x20 += 20));


                ///ตารางตอนที่ 2
                ///
                PdfLightTable table = new PdfLightTable();
                table.DataSourceType = PdfLightTableDataSourceType.TableDirect;
                PdfColumnCollection tableColumns = table.Columns;
                // Creating Columns
                tableColumns.Add(new PdfColumn("ด้าน"));
                tableColumns.Add(new PdfColumn("ข้อที่"));
                tableColumns.Add(new PdfColumn("คะแนนรวม"));
                tableColumns.Add(new PdfColumn("ผลการประเมิน"));
                PdfRowCollection rows = table.Rows;
                // Adding Rows
                var sqldata = sdqdata.Where(x => x.s_code == tt1.s_code && x.type == "1").FirstOrDefault();
                string[] d1 = _Dayof.gesdq1_1(sqldata);
                string[] d2 = _Dayof.gesdq1_2(sqldata);
                string[] d3 = _Dayof.gesdq1_3(sqldata);
                string[] d4 = _Dayof.gesdq1_4(sqldata);
                string[] d5 = _Dayof.gesdq1_5(sqldata);
                int sumd = Convert.ToInt32(d1[0]) + Convert.ToInt32(d2[0]) + Convert.ToInt32(d3[0]) + Convert.ToInt32(d4[0]) + Convert.ToInt32(d5[0]);
                rows.Add(new object[] { "1.ปัญหาทาง อารมณ์", "3,8,13,16,24", d1[0], d1[1] });
                rows.Add(new object[] { "2.ปัญหาพฤติกรรมเกเร", "5,7,12,18,22", d2[0], d2[1] });
                rows.Add(new object[] { "3.ปัญหาพฤติกรรมอยู่ไม่นิ่ง/สมาธิสั้น", "2,10,15,21,25", d3[0], d3[1] });
                rows.Add(new object[] { "4.ปัญหาความสัมพันธ์กับเพื่อน", "6,11,14,19,23", d4[0], d4[1] });
                rows.Add(new object[] { "รวมคะแนนปัญหาทั้ง 4 ด้าน", "", sumd, _Dayof.gensdq(sqldata) });
                rows.Add(new object[] { "5.พฤติกรรม ด้านสัมพันธภาพทางสังคม", "1,4,9,17,20", d5[0], d5[1] });


                table.Style.HeaderStyle = headerStyle;
                //Show the header row
                table.Style.ShowHeader = true;
                table.Style.DefaultStyle = defStyle;
                //Repeate header in all the pages
                table.Style.RepeatHeader = true;
                //Set header data from column caption
                table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                // Draw the table

                table.Columns[0].Width = 170;
                table.Columns[0].StringFormat = format2;

                table.Draw(graphics20, new PointF(20, x20 += 20));
                graphics20.DrawString("ตอนที่ 3 สรุปการแปลผลระดับและผลกระทบของปัญหา", bFont, PdfBrushes.Black, new PointF(w, x20 += 120));
                ///ตารางตอนที่ 3
                ///
                PdfLightTable table1 = new PdfLightTable();
                table1.DataSourceType = PdfLightTableDataSourceType.TableDirect;
                PdfColumnCollection tableColumns1 = table1.Columns;
                // Creating Columns
                tableColumns1.Add(new PdfColumn("คำถาม"));
                tableColumns1.Add(new PdfColumn("คำตอบ"));
                tableColumns1.Add(new PdfColumn("คะแนนรวม"));

                PdfRowCollection rows1 = table1.Rows;
                // Adding Rows



                rows1.Add(new object[] { "- โดยรวมคุณคิดว่าตัวเองมีปัญหาในด้านอารมณ์ ด้านสมาธิ ด้านพฤติกรรมหรือความสามารถเข้ากับผู้อื่น ด้านใดด้านหนึ่งหรือไม่", sqldata.d, "" });
                rows1.Add(new object[] { "1. ปัญหาที่มีเกิดขึ้นมานานเท่าไหร่แล้ว", sqldata.d1, "" });
                rows1.Add(new object[] { "2. คุณรู้สึกหงุดหงิดหรือไม่สบายใจกับปัญหาที่มีหรือไม่", sqldata.d2, _Dayof.gesdqd2(sqldata.d2) });
                rows1.Add(new object[] { "3. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อความเป็นอยู่ที่บ้านหรือไม่", sqldata.d3, _Dayof.gesdqd2(sqldata.d3) });
                rows1.Add(new object[] { "4. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อการคบเพื่อน หรือไม่", sqldata.d4, _Dayof.gesdqd2(sqldata.d4) });
                rows1.Add(new object[] { "5. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อการเรียนในห้อง หรือไม่", sqldata.d5, _Dayof.gesdqd2(sqldata.d5) });
                rows1.Add(new object[] { "6. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อ กิจกรรมยามว่าง หรือไม่", sqldata.d6, _Dayof.gesdqd2(sqldata.d6) });
                rows1.Add(new object[] { "7. ปัญหาที่มี ทำให้คนรอบข้างเกิดความยุ่งยากหรือไม่ (ครอบครัว เพื่อน ครู ฯลฯ)", sqldata.d7, _Dayof.gesdqd2(sqldata.d7) });
                rows1.Add(new object[] { "แปลผล/รวมคะแนน", _Dayof.gensdq1(sqldata), _Dayof.gesdqd3(sqldata) });


                table1.Style.HeaderStyle = headerStyle;
                //Show the header row
                table1.Style.ShowHeader = true;
                table1.Style.DefaultStyle = defStyle;
                //Repeate header in all the pages
                table1.Style.RepeatHeader = true;
                //Set header data from column caption
                table1.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                // Draw the table

                table1.Columns[0].Width = 300;
                table1.Columns[0].StringFormat = format2;

                table1.Draw(graphics20, new PointF(20, x20 += 20));



                no += 1;
            }

            //ผู้ปกครอง
            no = 1;
            foreach (var tt1 in t2)
            {
                PdfPage page1_11 = section.Pages.Add();
                PdfGraphics graphics1_11 = page1_11.Graphics;
                graphics1_11.DrawString("ภาคผนวก", BFont, PdfBrushes.Black, new PointF(220, 300));
                graphics1_11.DrawString("ผู้ปกครองประเมินนักเรียน", BFont, PdfBrushes.Black, new PointF(180, 320));
                PdfPage page33 = section.Pages.Add();
                PdfGraphics graphics20 = page33.Graphics;
                int x20 = 0;
                graphics20.DrawImage(image1, new RectangleF(w + 200, 0, 60, 70));
                string nn = Convert.ToString(sqldatasetting.s_name + " อำเภอ" + sqldatasetting.Districts.name_in_thai + " จังหวัด" + sqldatasetting.Provinces.name_in_thai);
                int xx1 = (380 - nn.Length) / 2;

                graphics20.DrawString(nn, bFont, PdfBrushes.Black, new PointF(xx1, x20 += 70));
                graphics20.DrawString("ผลการประเมินพฤติกรรมนักเรียน (SDQ)", bFont, PdfBrushes.Black, new PointF(190, x20 += 20));
                graphics20.DrawString("(ผู้ปกครองประเมินนักเรียน)", bFont, PdfBrushes.Black, new PointF(210, x20 += 20));
                graphics20.DrawString("ตอนที่ 1 ข้อมูลพื้นฐาน", bFont, PdfBrushes.Black, new PointF(w, x20 += 20));
                graphics20.DrawString("ชื่อ" + tt1.titleId + "" + tt1.s_fname + " นามสกุล " + tt1.s_lname + " สายชั้น " + s_floor + " ห้อง " + room_id, tFont, PdfBrushes.Black, new PointF(w + 20, x20 += 20));
                graphics20.DrawString("เลขประจำตัว " + tt1.s_code + " เลขที่ " + no, tFont, PdfBrushes.Black, new PointF(w + 20, x20 += 20));
                graphics20.DrawString("ตอนที่ 2 ผลการวิเคราะห์ข้อมูล SDQ", bFont, PdfBrushes.Black, new PointF(w, x20 += 20));


                ///ตารางตอนที่ 2
                ///
                PdfLightTable table = new PdfLightTable();
                table.DataSourceType = PdfLightTableDataSourceType.TableDirect;
                PdfColumnCollection tableColumns = table.Columns;
                // Creating Columns
                tableColumns.Add(new PdfColumn("ด้าน"));
                tableColumns.Add(new PdfColumn("ข้อที่"));
                tableColumns.Add(new PdfColumn("คะแนนรวม"));
                tableColumns.Add(new PdfColumn("ผลการประเมิน"));
                PdfRowCollection rows = table.Rows;
                // Adding Rows
                var sqldata = sdqdata.FirstOrDefault(x => x.s_code == tt1.s_code && x.type == "1");

                string[] d1 = new string[] { "0", "-" };
                string[] d2 = new string[] { "0", "-" };
                string[] d3 = new string[] { "0", "-" };
                string[] d4 = new string[] { "0", "-" };
                string[] d5 = new string[] { "0", "-" };
                int sumd = 0;
                string overallStatus = "-";

                if (sqldata != null)
                {
                    d1 = _Dayof.gesdq1_1(sqldata);
                    d2 = _Dayof.gesdq1_2(sqldata);
                    d3 = _Dayof.gesdq1_3(sqldata);
                    d4 = _Dayof.gesdq1_4(sqldata);
                    d5 = _Dayof.gesdq1_5(sqldata);

                    sumd = 0;
                    if (d1?.Length > 0) sumd += Convert.ToInt32(d1[0]);
                    if (d2?.Length > 0) sumd += Convert.ToInt32(d2[0]);
                    if (d3?.Length > 0) sumd += Convert.ToInt32(d3[0]);
                    if (d4?.Length > 0) sumd += Convert.ToInt32(d4[0]);

                    overallStatus = _Dayof.gensdq(sqldata);
                }

                rows.Add(new object[] { "1.ปัญหาทาง อารมณ์", "3,8,13,16,24", d1[0], d1[1] });
                rows.Add(new object[] { "2.ปัญหาพฤติกรรมเกเร", "5,7,12,18,22", d2[0], d2[1] });
                rows.Add(new object[] { "3.ปัญหาพฤติกรรมอยู่ไม่นิ่ง/สมาธิสั้น", "2,10,15,21,25", d3[0], d3[1] });
                rows.Add(new object[] { "4.ปัญหาความสัมพันธ์กับเพื่อน", "6,11,14,19,23", d4[0], d4[1] });
                rows.Add(new object[] { "รวมคะแนนปัญหาทั้ง 4 ด้าน", "", sumd.ToString(), overallStatus });
                rows.Add(new object[] { "5.พฤติกรรม ด้านสัมพันธภาพทางสังคม", "1,4,9,17,20", d5[0], d5[1] });


                table.Style.HeaderStyle = headerStyle;
                //Show the header row
                table.Style.ShowHeader = true;
                table.Style.DefaultStyle = defStyle;
                //Repeate header in all the pages
                table.Style.RepeatHeader = true;
                //Set header data from column caption
                table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                // Draw the table

                table.Columns[0].Width = 170;
                table.Columns[0].StringFormat = format2;

                table.Draw(graphics20, new PointF(20, x20 += 20));
                graphics20.DrawString("ตอนที่ 3 สรุปการแปลผลระดับและผลกระทบของปัญหา", bFont, PdfBrushes.Black, new PointF(w, x20 += 120));
                ///ตารางตอนที่ 3
                ///
                PdfLightTable table1 = new PdfLightTable();
                table1.DataSourceType = PdfLightTableDataSourceType.TableDirect;
                PdfColumnCollection tableColumns1 = table1.Columns;
                // Creating Columns
                tableColumns1.Add(new PdfColumn("คำถาม"));
                tableColumns1.Add(new PdfColumn("คำตอบ"));
                tableColumns1.Add(new PdfColumn("คะแนนรวม"));

                PdfRowCollection rows1 = table1.Rows;
                // Adding Rows



                if (sqldata != null)
                {
                    rows1.Add(new object[] { "- โดยรวมคุณคิดว่าตัวเองมีปัญหาในด้านอารมณ์ ด้านสมาธิ ด้านพฤติกรรมหรือความสามารถเข้ากับผู้อื่น ด้านใดด้านหนึ่งหรือไม่", sqldata.d ?? "-", "" });
                    rows1.Add(new object[] { "1. ปัญหาที่มีเกิดขึ้นมานานเท่าไหร่แล้ว", sqldata.d1 ?? "-", "" });
                    rows1.Add(new object[] { "2. คุณรู้สึกหงุดหงิดหรือไม่สบายใจกับปัญหาที่มีหรือไม่", sqldata.d2 ?? "-", _Dayof.gesdqd2(sqldata.d2 ?? "") });
                    rows1.Add(new object[] { "3. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อความเป็นอยู่ที่บ้านหรือไม่", sqldata.d3 ?? "-", _Dayof.gesdqd2(sqldata.d3 ?? "") });
                    rows1.Add(new object[] { "4. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อการคบเพื่อน หรือไม่", sqldata.d4 ?? "-", _Dayof.gesdqd2(sqldata.d4 ?? "") });
                    rows1.Add(new object[] { "5. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อการเรียนในห้อง หรือไม่", sqldata.d5 ?? "-", _Dayof.gesdqd2(sqldata.d5 ?? "") });
                    rows1.Add(new object[] { "6. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อ กิจกรรมยามว่าง หรือไม่", sqldata.d6 ?? "-", _Dayof.gesdqd2(sqldata.d6 ?? "") });
                    rows1.Add(new object[] { "7. ปัญหาที่มี ทำให้คนรอบข้างเกิดความยุ่งยากหรือไม่ (ครอบครัว เพื่อน ครู ฯลฯ)", sqldata.d7 ?? "-", _Dayof.gesdqd2(sqldata.d7 ?? "") });
                    rows1.Add(new object[] { "แปลผล/รวมคะแนน", _Dayof.gensdq1(sqldata) ?? "-", _Dayof.gesdqd3(sqldata) });
                }
                else
                {
                    // กรณี sqldata เป็น null
                    rows1.Add(new object[] { "- โดยรวมคุณคิดว่าตัวเองมีปัญหาในด้านอารมณ์ ด้านสมาธิ ด้านพฤติกรรมหรือความสามารถเข้ากับผู้อื่น ด้านใดด้านหนึ่งหรือไม่", "-", "" });
                    rows1.Add(new object[] { "1. ปัญหาที่มีเกิดขึ้นมานานเท่าไหร่แล้ว", "-", "" });
                    rows1.Add(new object[] { "2. คุณรู้สึกหงุดหงิดหรือไม่สบายใจกับปัญหาที่มีหรือไม่", "-", 0 });
                    rows1.Add(new object[] { "3. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อความเป็นอยู่ที่บ้านหรือไม่", "-", 0 });
                    rows1.Add(new object[] { "4. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อการคบเพื่อน หรือไม่", "-", 0 });
                    rows1.Add(new object[] { "5. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อการเรียนในห้อง หรือไม่", "-", 0 });
                    rows1.Add(new object[] { "6. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อ กิจกรรมยามว่าง หรือไม่", "-", 0 });
                    rows1.Add(new object[] { "7. ปัญหาที่มี ทำให้คนรอบข้างเกิดความยุ่งยากหรือไม่ (ครอบครัว เพื่อน ครู ฯลฯ)", "-", 0 });
                    rows1.Add(new object[] { "แปลผล/รวมคะแนน", "-", 0 });
                }


                table1.Style.HeaderStyle = headerStyle;
                //Show the header row
                table1.Style.ShowHeader = true;
                table1.Style.DefaultStyle = defStyle;
                //Repeate header in all the pages
                table1.Style.RepeatHeader = true;
                //Set header data from column caption
                table1.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                // Draw the table

                table1.Columns[0].Width = 300;
                table1.Columns[0].StringFormat = format2;

                table1.Draw(graphics20, new PointF(20, x20 += 20));



                no += 1;
            }

            //ครู
            no = 1;
            foreach (var tt1 in t3)
            {
                PdfPage page1_11 = section.Pages.Add();
                PdfGraphics graphics1_11 = page1_11.Graphics;
                graphics1_11.DrawString("ภาคผนวก", BFont, PdfBrushes.Black, new PointF(220, 300));
                graphics1_11.DrawString("ครูประเมินนักเรียน", BFont, PdfBrushes.Black, new PointF(190, 320));
                PdfPage page33 = section.Pages.Add();
                PdfGraphics graphics20 = page33.Graphics;
                int x20 = 0;
                graphics20.DrawImage(image1, new RectangleF(w + 200, 0, 60, 70));
                string nn = Convert.ToString(sqldatasetting.s_name + " อำเภอ" + sqldatasetting.Districts.name_in_thai + " จังหวัด" + sqldatasetting.Provinces.name_in_thai);
                int xx1 = (380 - nn.Length) / 2;

                graphics20.DrawString(nn, bFont, PdfBrushes.Black, new PointF(xx1, x20 += 70));
                graphics20.DrawString("ผลการประเมินพฤติกรรมนักเรียน (SDQ)", bFont, PdfBrushes.Black, new PointF(190, x20 += 20));
                graphics20.DrawString("(ครูประเมินนักเรียน)", bFont, PdfBrushes.Black, new PointF(210, x20 += 20));
                graphics20.DrawString("ตอนที่ 1 ข้อมูลพื้นฐาน", bFont, PdfBrushes.Black, new PointF(w, x20 += 20));
                graphics20.DrawString("ชื่อ" + tt1.titleId + "" + tt1.s_fname + " นามสกุล " + tt1.s_lname + " สายชั้น " + s_floor + " ห้อง " + room_id, tFont, PdfBrushes.Black, new PointF(w + 20, x20 += 20));
                graphics20.DrawString("เลขประจำตัว " + tt1.s_code + " เลขที่ " + no, tFont, PdfBrushes.Black, new PointF(w + 20, x20 += 20));
                graphics20.DrawString("ตอนที่ 2 ผลการวิเคราะห์ข้อมูล SDQ", bFont, PdfBrushes.Black, new PointF(w, x20 += 20));


                ///ตารางตอนที่ 2
                ///
                PdfLightTable table = new PdfLightTable();
                table.DataSourceType = PdfLightTableDataSourceType.TableDirect;
                PdfColumnCollection tableColumns = table.Columns;
                // Creating Columns
                tableColumns.Add(new PdfColumn("ด้าน"));
                tableColumns.Add(new PdfColumn("ข้อที่"));
                tableColumns.Add(new PdfColumn("คะแนนรวม"));
                tableColumns.Add(new PdfColumn("ผลการประเมิน"));
                PdfRowCollection rows = table.Rows;
                // Adding Rows
                var sqldata = sdqdata.FirstOrDefault(x => x.s_code == tt1.s_code && x.type == "1");

                // กำหนด default ค่า string[] ให้เป็น array 2 ตัว "0", "-"
                string[] defaultArr = new string[] { "0", "-" };

                string[] d1 = defaultArr;
                string[] d2 = defaultArr;
                string[] d3 = defaultArr;
                string[] d4 = defaultArr;
                string[] d5 = defaultArr;
                int sumd = 0;

                if (sqldata != null)
                {
                    d1 = _Dayof.gesdq1_1(sqldata) ?? defaultArr;
                    d2 = _Dayof.gesdq1_2(sqldata) ?? defaultArr;
                    d3 = _Dayof.gesdq1_3(sqldata) ?? defaultArr;
                    d4 = _Dayof.gesdq1_4(sqldata) ?? defaultArr;
                    d5 = _Dayof.gesdq1_5(sqldata) ?? defaultArr;

                    // แปลงค่า string เป็น int โดยใช้ int.TryParse กัน error กรณีแปลงไม่ได้
                    int val1 = int.TryParse(d1[0], out var temp1) ? temp1 : 0;
                    int val2 = int.TryParse(d2[0], out var temp2) ? temp2 : 0;
                    int val3 = int.TryParse(d3[0], out var temp3) ? temp3 : 0;
                    int val4 = int.TryParse(d4[0], out var temp4) ? temp4 : 0;
                    int val5 = int.TryParse(d5[0], out var temp5) ? temp5 : 0;

                    sumd = val1 + val2 + val3 + val4; // รวม 4 ด้านแรกเท่านั้น (d1-d4)
                }

                rows.Add(new object[] { "1.ปัญหาทาง อารมณ์", "3,8,13,16,24", d1[0], d1[1] });
                rows.Add(new object[] { "2.ปัญหาพฤติกรรมเกเร", "5,7,12,18,22", d2[0], d2[1] });
                rows.Add(new object[] { "3.ปัญหาพฤติกรรมอยู่ไม่นิ่ง/สมาธิสั้น", "2,10,15,21,25", d3[0], d3[1] });
                rows.Add(new object[] { "4.ปัญหาความสัมพันธ์กับเพื่อน", "6,11,14,19,23", d4[0], d4[1] });
                rows.Add(new object[] { "รวมคะแนนปัญหาทั้ง 4 ด้าน", "", sumd, sqldata != null ? _Dayof.gensdq(sqldata) : "-" });
                rows.Add(new object[] { "5.พฤติกรรม ด้านสัมพันธภาพทางสังคม", "1,4,9,17,20", d5[0], d5[1] });

                table.Style.HeaderStyle = headerStyle;
                //Show the header row
                table.Style.ShowHeader = true;
                table.Style.DefaultStyle = defStyle;
                //Repeate header in all the pages
                table.Style.RepeatHeader = true;
                //Set header data from column caption
                table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                // Draw the table

                table.Columns[0].Width = 170;
                table.Columns[0].StringFormat = format2;

                table.Draw(graphics20, new PointF(20, x20 += 20));
                graphics20.DrawString("ตอนที่ 3 สรุปการแปลผลระดับและผลกระทบของปัญหา", bFont, PdfBrushes.Black, new PointF(w, x20 += 120));
                ///ตารางตอนที่ 3
                ///
                PdfLightTable table1 = new PdfLightTable();
                table1.DataSourceType = PdfLightTableDataSourceType.TableDirect;
                PdfColumnCollection tableColumns1 = table1.Columns;
                // Creating Columns
                tableColumns1.Add(new PdfColumn("คำถาม"));
                tableColumns1.Add(new PdfColumn("คำตอบ"));
                tableColumns1.Add(new PdfColumn("คะแนนรวม"));

                PdfRowCollection rows1 = table1.Rows;
                // Adding Rows



                string d = sqldata?.d ?? "";

                // กำหนด default ให้ int หรือ int? ถ้าเป็น null ก็ใช้ 
                int d1Int = int.TryParse(sqldata?.d1, out var td1) ? td1 : 0;
                int d2Int = int.TryParse(sqldata?.d2, out var td2) ? td2 : 0;
                int d3Int = int.TryParse(sqldata?.d3, out var td3) ? td3 : 0;
                int d4Int = int.TryParse(sqldata?.d4, out var td4) ? td4 : 0;
                int d5Int = int.TryParse(sqldata?.d5, out var td5) ? td5 : 0;
                int d6Int = int.TryParse(sqldata?.d6, out var td6) ? td6 : 0;
                int d7Int = int.TryParse(sqldata?.d7, out var td7) ? td7 : 0;

                rows1.Add(new object[] { "- โดยรวมคุณคิดว่าตัวเองมีปัญหาในด้านอารมณ์ ด้านสมาธิ ด้านพฤติกรรมหรือความสามารถเข้ากับผู้อื่น ด้านใดด้านหนึ่งหรือไม่", d, "" });
                rows1.Add(new object[] { "1. ปัญหาที่มีเกิดขึ้นมานานเท่าไหร่แล้ว", d1Int.ToString(), "" });
                rows1.Add(new object[] { "2. คุณรู้สึกหงุดหงิดหรือไม่สบายใจกับปัญหาที่มีหรือไม่", d2Int.ToString(), _Dayof.gesdqd2(d2Int.ToString()) });
                rows1.Add(new object[] { "3. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อความเป็นอยู่ที่บ้านหรือไม่", d3Int.ToString(), _Dayof.gesdqd2(d3Int.ToString()) });
                rows1.Add(new object[] { "4. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อการคบเพื่อน หรือไม่", d4Int.ToString(), _Dayof.gesdqd2(d4Int.ToString()) });
                rows1.Add(new object[] { "5. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อการเรียนในห้อง หรือไม่", d5Int.ToString(), _Dayof.gesdqd2(d5Int.ToString()) });
                rows1.Add(new object[] { "6. ปัญหาที่มี รบกวนชีวิตประจำวันของคุณต่อ กิจกรรมยามว่าง หรือไม่", d6Int.ToString(), _Dayof.gesdqd2(d6Int.ToString()) });
                rows1.Add(new object[] { "7. ปัญหาที่มี ทำให้คนรอบข้างเกิดความยุ่งยากหรือไม่ (ครอบครัว เพื่อน ครู ฯลฯ)", d7Int.ToString(), _Dayof.gesdqd2(d7Int.ToString()) });

                var gen1 = sqldata != null ? _Dayof.gensdq1(sqldata) : "-";
                int gen3 = sqldata != null ? _Dayof.gesdqd3(sqldata) : 0;

                rows1.Add(new object[] { "แปลผล/รวมคะแนน", gen1, gen3 });


                table1.Style.HeaderStyle = headerStyle;
                //Show the header row
                table1.Style.ShowHeader = true;
                table1.Style.DefaultStyle = defStyle;
                //Repeate header in all the pages
                table1.Style.RepeatHeader = true;
                //Set header data from column caption
                table1.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
                // Draw the table

                table1.Columns[0].Width = 300;
                table1.Columns[0].StringFormat = format2;

                table1.Draw(graphics20, new PointF(20, x20 += 20));



                no += 1;
            }
            //this.AddDocumentFooter(document, "@Copyright 2022");
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "รายงานSDQ.pdf";
            fileStreamResult.FileDownloadName = namepdf;

            return fileStreamResult;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> reportsdqAll(string datepickerstart1, int term)
        {
            try
            {
                var sql = await _context.sdq.Where(x =>
                    x.ss_code == HttpContext.Session.GetString("s_code") &&
                    x.year == datepickerstart1 &&
                    x.term == term).ToListAsync();

                var sqlstu = await _context.student.Where(x =>
                    x.studentcol == HttpContext.Session.GetString("s_code") &&
                    x.s_staus == "1").ToListAsync();

                if (sql.Count() == 0)
                {
                    Notify("ไม่พบข้อมูลปีการศึกษา " + datepickerstart1 + " เทอม " + term, "ตรวจสอบ", notificationType: NotificationType.error);
                    return View("reportsdq");
                }

                var t1 = sql.Where(x => x.type == "1").ToList();
                var t2 = sql.Where(x => x.type == "2").ToList();
                var t3 = sql.Where(x => x.type == "3").ToList();

                if (t1.Count == 0 || t2.Count == 0 || t3.Count == 0)
                {
                    Notify("ข้อมูลการประเมิน SDQ (นักเรียน/ผู้ปกครอง/ครู) ยังไม่ครบถ้วน", "ตรวจสอบ", notificationType: NotificationType.error);
                    return View("reportsdq");
                }

                PdfDocument document = new PdfDocument();


                var path = _env.WebRootPath + "/Font/THSarabun.ttf";
                Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);

                string pathpic = _env.WebRootPath + "/Uploads/logo/" + HttpContext.Session.GetString("logo");
                FileStream imageStream = new FileStream(pathpic, FileMode.Open, FileAccess.Read);
                PdfBitmap image = new PdfBitmap(imageStream);
                // ใช้โค้ดที่คุณให้มาในการจัดการ Stream
    

                PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
                PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
                PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Regular);
                int w = 35;

                // หน้าปก
                PdfPage page1 = document.Pages.Add();
                PdfStringFormat format1 = new PdfStringFormat { Alignment = PdfTextAlignment.Center };
                PdfGraphics graphics1 = page1.Graphics;

                graphics1.DrawImage(image, new RectangleF(w + 190, 0, 60, 70));
                graphics1.DrawString("รายงาน SDQ", BFont, PdfBrushes.Black, new RectangleF(0, 70, page1.GetClientSize().Width, 100), format1);
                graphics1.DrawString("ภาพรวมทั้งโรงเรียน", BFont, PdfBrushes.Black, new RectangleF(0, 90, page1.GetClientSize().Width, 100), format1);
                graphics1.DrawString("ปีการศึกษา " + datepickerstart1 + " เทอม " + term, BFont, PdfBrushes.Black, new RectangleF(0, 110, page1.GetClientSize().Width, 100), format1);

                // สร้างส่วนรายงานสรุป (วนลูปตามประเภทการประเมิน: นักเรียน, ผู้ปกครอง, ครู)
                for (int j = 1; j <= 3; j++)
                {
                    PdfPage page11 = document.Pages.Add();
                    PdfGraphics graphics20 = page11.Graphics;

                    var currentTypeData = sql.Where(x => x.type == j.ToString()).ToList();

                    string title = "";
                    if (j == 1) title = "นักเรียนประเมินตนเอง";
                    else if (j == 2) title = "ผู้ปกครองประเมินนักเรียน";
                    else if (j == 3) title = "ครูประเมินนักเรียน";

                    graphics20.DrawString($"สรุปรายงานระบบดูแลช่วยเหลือนักเรียน SDQ\n({title})", bFont, PdfBrushes.Black, new PointF(100, 8));

                    PdfLightTable table1_1 = new PdfLightTable();
                    table1_1.DataSourceType = PdfLightTableDataSourceType.TableDirect;
                    table1_1.Columns.Add(new PdfColumn("ด้าน"));
                    table1_1.Columns.Add(new PdfColumn("ปกติ (คน)"));
                    table1_1.Columns.Add(new PdfColumn("เสี่ยง (คน)"));
                    table1_1.Columns.Add(new PdfColumn("มีปัญหา (คน)"));
                    table1_1.Columns.Add(new PdfColumn("รวม (คน)"));

                    // คำนวณผลตามประเภท (นักเรียน/ผู้ปกครอง/ครู)
                    int g1_1 = currentTypeData.Count(x => _Dayof.gesdq1_1(x)[1] == "ปกติ");
                    int g1_2 = currentTypeData.Count(x => _Dayof.gesdq1_1(x)[1] == "เสี่ยง");
                    int g1_3 = currentTypeData.Count(x => _Dayof.gesdq1_1(x)[1] == "มีปัญหา");

                    int g2_1 = currentTypeData.Count(x => _Dayof.gesdq1_2(x)[1] == "ปกติ");
                    int g2_2 = currentTypeData.Count(x => _Dayof.gesdq1_2(x)[1] == "เสี่ยง");
                    int g2_3 = currentTypeData.Count(x => _Dayof.gesdq1_2(x)[1] == "มีปัญหา");

                    int g3_1 = currentTypeData.Count(x => _Dayof.gesdq1_3(x)[1] == "ปกติ");
                    int g3_2 = currentTypeData.Count(x => _Dayof.gesdq1_3(x)[1] == "เสี่ยง");
                    int g3_3 = currentTypeData.Count(x => _Dayof.gesdq1_3(x)[1] == "มีปัญหา");

                    int g4_1 = currentTypeData.Count(x => _Dayof.gesdq1_4(x)[1] == "ปกติ");
                    int g4_2 = currentTypeData.Count(x => _Dayof.gesdq1_4(x)[1] == "เสี่ยง");
                    int g4_3 = currentTypeData.Count(x => _Dayof.gesdq1_4(x)[1] == "มีปัญหา");

                    int g1 = currentTypeData.Count(x => _Dayof.gensdq(x) == "ปกติ");
                    int g2 = currentTypeData.Count(x => _Dayof.gensdq(x) == "เสี่ยง");
                    int g3 = currentTypeData.Count(x => _Dayof.gensdq(x) == "มีปัญหา");

                    table1_1.Rows.Add(new object[] { "1. ด้านอารมณ์", g1_1, g1_2, g1_3, g1_1 + g1_2 + g1_3 });
                    table1_1.Rows.Add(new object[] { "2. ความประพฤติ", g2_1, g2_2, g2_3, g2_1 + g2_2 + g2_3 });
                    table1_1.Rows.Add(new object[] { "3. ไม่อยู่นิ่ง", g3_1, g3_2, g3_3, g3_1 + g3_2 + g3_3 });
                    table1_1.Rows.Add(new object[] { "4. สัมพันธ์เพื่อน", g4_1, g4_2, g4_3, g4_1 + g4_2 + g4_3 });
                    table1_1.Rows.Add(new object[] { "ภาพรวม 4 ด้าน", g1, g2, g3, g1 + g2 + g3 });

                    table1_1.Style.DefaultStyle.Font = tFont;
                    table1_1.Style.HeaderStyle.Font = bFont;
                    table1_1.Style.HeaderStyle.BackgroundBrush = PdfBrushes.LightGray;
                    table1_1.Style.HeaderStyle.TextBrush = PdfBrushes.Black;
                    table1_1.Style.ShowHeader = true;
                    table1_1.Style.RepeatHeader = true;
                    table1_1.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;

                    table1_1.Draw(page11, new PointF(20, 60));
                }

                PdfPage page11_2 = document.Pages.Add();
                PdfGraphics graphics11_2 = page11_2.Graphics;
                graphics11_2.DrawString("สรุปรายงานระบบดูแลช่วยเหลือนักเรียน SDQ", BFont, PdfBrushes.Black, new PointF(130, 0));
                graphics11_2.DrawString("การประเมิน ทั้งหมดของนักเรียน (ภาพรวมทั้งโรงเรียน)", bFont, PdfBrushes.Black, new PointF(w + 20, 25));

                PdfLightTable table11_2 = new PdfLightTable();
                table11_2.DataSourceType = PdfLightTableDataSourceType.TableDirect;
                table11_2.Columns.Add(new PdfColumn("ด้าน"));
                table11_2.Columns.Add(new PdfColumn("ปกติ (คน)"));
                table11_2.Columns.Add(new PdfColumn("เสี่ยง (คน)"));
                table11_2.Columns.Add(new PdfColumn("มีปัญหา (คน)"));
                table11_2.Columns.Add(new PdfColumn("รวม (คน)"));

                var summaryData = sqlstu.Select(s =>
                {
                    var d1 = t1.FirstOrDefault(x => x.s_code == s.s_code);
                    var d2 = t2.FirstOrDefault(x => x.s_code == s.s_code);
                    var d3 = t3.FirstOrDefault(x => x.s_code == s.s_code);

                    if (d1 != null && d2 != null && d3 != null)
                    {
                        var result = new
                        {
                            d1 = _Dayof.sumgesdq1_1(d1, d2, d3)[1],
                            d2 = _Dayof.sumgesdq1_2(d1, d2, d3)[1],
                            d3 = _Dayof.sumgesdq1_3(d1, d2, d3)[1],
                            d4 = _Dayof.sumgesdq1_4(d1, d2, d3)[1],
                            d_sum = _Dayof.sumgensdq(d1, d2, d3)
                        };
                        return result;
                    }
                    return null;
                }).Where(x => x != null).ToList();

                int sumd1_1 = summaryData.Count(x => x.d1 == "ปกติ");
                int sumd1_2 = summaryData.Count(x => x.d1 == "เสี่ยง");
                int sumd1_3 = summaryData.Count(x => x.d1 == "มีปัญหา");

                int sumd2_1 = summaryData.Count(x => x.d2 == "ปกติ");
                int sumd2_2 = summaryData.Count(x => x.d2 == "เสี่ยง");
                int sumd2_3 = summaryData.Count(x => x.d2 == "มีปัญหา");

                int sumd3_1 = summaryData.Count(x => x.d3 == "ปกติ");
                int sumd3_2 = summaryData.Count(x => x.d3 == "เสี่ยง");
                int sumd3_3 = summaryData.Count(x => x.d3 == "มีปัญหา");

                int sumd4_1 = summaryData.Count(x => x.d4 == "ปกติ");
                int sumd4_2 = summaryData.Count(x => x.d4 == "เสี่ยง");
                int sumd4_3 = summaryData.Count(x => x.d4 == "มีปัญหา");

                int sumd_total1 = summaryData.Count(x => x.d_sum == "ปกติ");
                int sumd_total2 = summaryData.Count(x => x.d_sum == "เสี่ยง");
                int sumd_total3 = summaryData.Count(x => x.d_sum == "มีปัญหา");

                table11_2.Rows.Add(new object[] { "1. ด้านอารมณ์", sumd1_1, sumd1_2, sumd1_3, sumd1_1 + sumd1_2 + sumd1_3 });
                table11_2.Rows.Add(new object[] { "2. ความประพฤติ", sumd2_1, sumd2_2, sumd2_3, sumd2_1 + sumd2_2 + sumd2_3 });
                table11_2.Rows.Add(new object[] { "3. ไม่อยู่นิ่ง", sumd3_1, sumd3_2, sumd3_3, sumd3_1 + sumd3_2 + sumd3_3 });
                table11_2.Rows.Add(new object[] { "4. สัมพันธ์เพื่อน", sumd4_1, sumd4_2, sumd4_3, sumd4_1 + sumd4_2 + sumd4_3 });
                table11_2.Rows.Add(new object[] { "ภาพรวม 4 ด้าน", sumd_total1, sumd_total2, sumd_total3, sumd_total1 + sumd_total2 + sumd_total3 });

                table11_2.Style.DefaultStyle.Font = tFont;
                table11_2.Style.HeaderStyle.Font = bFont;
                table11_2.Style.HeaderStyle.BackgroundBrush = PdfBrushes.LightGray;
                table11_2.Style.HeaderStyle.TextBrush = PdfBrushes.Black;
                table11_2.Style.ShowHeader = true;
                table11_2.Style.RepeatHeader = true;
                table11_2.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;

                table11_2.Draw(page11_2, new PointF(20, 65));

                MemoryStream stream = new MemoryStream();
                document.Save(stream);
                stream.Position = 0;
                FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
                fileStreamResult.FileDownloadName = "รายงานSDQ_ภาพรวม.pdf";

                fontStream.Close();
                //l.Close();

                return fileStreamResult;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return Content("เกิดข้อผิดพลาดในการสร้างไฟล์ PDF. กรุณาตรวจสอบว่าไฟล์ที่จำเป็น (ฟอนต์, โลโก้) มีอยู่จริงและสามารถเข้าถึงได้.");
            }
        }
        private void AddDocumentFooter(PdfDocument doc, string footerText)
        {
            RectangleF rect = new RectangleF(0, 0, doc.Pages[0].GetClientSize().Width, 50);

            //Create a page template
            PdfPageTemplateElement footer = new PdfPageTemplateElement(rect);
            PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 8);

            PdfSolidBrush brush = new PdfSolidBrush(Color.Gray);

            PdfPen pen = new PdfPen(Color.DarkBlue, 3f);
            font = new PdfStandardFont(PdfFontFamily.Helvetica, 6, PdfFontStyle.Bold);
            PdfStringFormat format = new PdfStringFormat();
            format.Alignment = PdfTextAlignment.Center;
            format.LineAlignment = PdfVerticalAlignment.Middle;
            footer.Graphics.DrawString(footerText, font, brush, new RectangleF(0, 18, footer.Width, footer.Height), format);

            format = new PdfStringFormat();
            format.Alignment = PdfTextAlignment.Right;
            format.LineAlignment = PdfVerticalAlignment.Bottom;

            //Create page number field
            PdfPageNumberField pageNumber = new PdfPageNumberField(font, brush);

            //Create page count field
            PdfPageCountField count = new PdfPageCountField(font, brush);

            //Create author field
            PdfDocumentAuthorField authorField = new PdfDocumentAuthorField(font, brush);

            footer.Graphics.DrawString("Page\tof", font, brush, new RectangleF(0, 0, footer.Width - 8, footer.Height - 8), format);
            //Draw current page number
            pageNumber.Draw(footer.Graphics, new PointF(496, 35));

            //Draw number of pages
            count.Draw(footer.Graphics, new PointF(510, 35));

            //Draw number of pages
            authorField.Draw(footer.Graphics, new PointF(320, 35));

            //Add the footer template at the bottom
            doc.Template.Bottom = footer;
        }
        #region Helper Methods
        private void AddFooter(PdfSection section, string footerText)
        {
            RectangleF rect = new RectangleF(0, 0, section.Pages[0].GetClientSize().Width, 50);

            //Create a page template
            PdfPageTemplateElement footer = new PdfPageTemplateElement(rect);
            PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 8);

            PdfSolidBrush brush = new PdfSolidBrush(Color.Gray);

            PdfPen pen = new PdfPen(Color.DarkBlue, 3f);
            font = new PdfStandardFont(PdfFontFamily.Helvetica, 6, PdfFontStyle.Bold);
            PdfStringFormat format = new PdfStringFormat();
            format.Alignment = PdfTextAlignment.Center;
            format.LineAlignment = PdfVerticalAlignment.Middle;
            footer.Graphics.DrawString(footerText, font, brush, new RectangleF(0, 18, footer.Width, footer.Height), format);

            format = new PdfStringFormat();
            format.Alignment = PdfTextAlignment.Right;
            format.LineAlignment = PdfVerticalAlignment.Bottom;

            //Create page number field
            PdfPageNumberField pageNumber = new PdfPageNumberField(font, brush);

            //Create page count field
            PdfPageCountField count = new PdfPageCountField(font, brush);

            PdfCompositeField compositeField = new PdfCompositeField(font, brush, "Page {0} of {1}", pageNumber, count);
            compositeField.Bounds = footer.Bounds;
            compositeField.Draw(footer.Graphics, new PointF(470, 40));

            //Add the footer template at the bottom
            section.Template.Bottom = footer;

        }
        #endregion

        [SessionCheck]
        public IActionResult frmsettingapprovevisit()
        {
            ViewBag.level = _context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList();
            return View();
        }
        [SessionCheck]
        public IActionResult frmapprovevisit(string level)
        {
            ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
            ViewBag.currentTypelevel = level;

            IList<room> checkItems = new List<room>();
            var checknameData = _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code"));
            if (level != null || level != "")
            {
                checkItems = checknameData.Where(x => x.level_id == level).ToList();
                ViewBag.student = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.s_staus == "1").ToList();
                ViewBag.visit = _context.visit.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"))
                    .Join(_context.student.Where(s => s.s_staus == "1"),
              sdq => sdq.s_code,   // สมมุติว่า sdq มี student_id
              s => s.s_code,
              (sdq, s) => sdq)
                    .ToList();
                ViewBag.approvevisit = _context.approvevisit.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToList();
            }
            else
            {
                checkItems = checknameData.ToList();
                ViewBag.student = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToList();
                ViewBag.visit = _context.visit.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"))
                    .Join(_context.student.Where(s => s.s_staus == "1"),
              sdq => sdq.s_code,   // สมมุติว่า sdq มี student_id
              s => s.s_code,
              (sdq, s) => sdq)
                    .ToList();
                ViewBag.approvevisit = _context.approvevisit.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToList();
            }


            return View(checkItems.OrderBy(x => x.name));
        }
        [SessionCheck]
        public IActionResult Insertvisit(string s_floor, int room_id, string details, string status)
        {
            try
            {
                var sqldata = _context.approvevisit.AsNoTracking().Where(x => x.s_floor == s_floor && x.room_id == room_id && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_code == HttpContext.Session.GetString("s_code")).FirstOrDefault();
                if (sqldata == null)
                {
                    approvevisit data = new approvevisit();
                    data.s_floor = s_floor;
                    data.room_id = room_id;
                    data.s_code = HttpContext.Session.GetString("s_code");
                    data.year = HttpContext.Session.GetString("year");
                    data.term = HttpContext.Session.GetInt32("term");
                    data.u_id = (int)HttpContext.Session.GetInt32("u_code");
                    data.details = details;
                    data.status = status;
                    data.lastupdate = DateTime.Now;
                    _context.approvevisit.Add(data);
                    _context.SaveChanges();
                }
                else
                {
                    _context.approvevisit.Where(x => x.id == sqldata.id)
                        .ExecuteUpdate(i => i.SetProperty(y => y.details, details)
                        .SetProperty(y => y.status, status)
                        .SetProperty(y => y.u_id, (int)HttpContext.Session.GetInt32("u_code"))
                        );
                }
            }
            catch (Exception ex)
            {
                return Json(ex);
            }


            return Json("1");
        }
        [SessionCheck]
        public IActionResult Updateapprovevisit(int id, string details, string status)
        {
            try
            {
                string msg = "";
                if (status == "1")
                {
                    msg = "ยกเลิกการอนุมัติ";
                }
                else if (status == "3")
                {
                    msg = "อนุมัติแล้ว";
                }
                _context.approvevisit.Where(x => x.id == id)
              .ExecuteUpdate(x => x.SetProperty(i => i.status, status)
              .SetProperty(i => i.lastupdate, DateTime.Now)
              .SetProperty(i => i.u_id, HttpContext.Session.GetInt32("u_code"))
              .SetProperty(i => i.details, msg)
               );
            }
            catch (Exception ex)
            {
                return Json("เกิดข้อผิดพลาดในการบันทึกข้อมูล " + ex.ToString());
            }
            return Json("อนุมัติข้อมูลการเยี่ยมบ้านเรียบร้อย");
        }
        [SessionCheck]
        public IActionResult frmeq(string id)
        {
            var sqlstu = _context.student.Where(x => x.s_code == id && x.studentcol == HttpContext.Session.GetString("s_code")).FirstOrDefault();
            ViewBag.student = sqlstu;
            var data = _context.eq.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == id).FirstOrDefault();
            return View(data);
        }
        [SessionCheck]
        public IActionResult frmapprovesdqeq(string level)
        {
            ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
            ViewBag.currentTypelevel = level;

            IList<room> checkItems = new List<room>();
            var checknameData = _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code"));
            if (!string.IsNullOrEmpty(level))
            {
                checkItems = checknameData.Where(x => x.level_id == level).ToList();
                ViewBag.student = _context.student
                    .Where(x => x.studentcol == HttpContext.Session.GetString("s_code")
                                && x.s_floor == level
                                && x.s_staus == "1").ToList();
                ViewBag.sdqeq = _context.sdq
                    .Where(x => x.ss_code == HttpContext.Session.GetString("s_code")
                                && x.s_floor == level
                                && x.year == HttpContext.Session.GetString("year")
                                && x.term == HttpContext.Session.GetInt32("term"))
                    .Join(_context.student.Where(s => s.s_staus == "1"),
              sdq => sdq.s_code,   // สมมุติว่า sdq มี student_id
              s => s.s_code,
              (sdq, s) => sdq)
               .ToList();
                ViewBag.approvesdq = _context.approvesdqeq
                    .Where(x => x.s_code == HttpContext.Session.GetString("s_code")
                                && x.s_floor == level
                                && x.year == HttpContext.Session.GetString("year")
                                && x.term == HttpContext.Session.GetInt32("term")).ToList();
            }
            else
            {
                checkItems = checknameData.ToList();
                ViewBag.student = _context.student
                    .Where(x => x.studentcol == HttpContext.Session.GetString("s_code")
                                && x.s_staus == "1").ToList();
                ViewBag.sdqeq = _context.sdq
                    .Where(x => x.ss_code == HttpContext.Session.GetString("s_code")
                                && x.year == HttpContext.Session.GetString("year")
                                && x.term == HttpContext.Session.GetInt32("term"))
                    .Join(_context.student.Where(s => s.s_staus == "1"),
              sdq => sdq.s_code,   // สมมุติว่า sdq มี student_id
              s => s.s_code,
              (sdq, s) => sdq)
               .ToList();
                ViewBag.approvesdq = _context.approvesdqeq
                    .Where(x => x.s_code == HttpContext.Session.GetString("s_code")
                                && x.year == HttpContext.Session.GetString("year")
                                && x.term == HttpContext.Session.GetInt32("term")).ToList();
            }

            return View(checkItems.OrderBy(x => x.name));
        }
        [SessionCheck]
        public IActionResult Insertsdqeq(string s_floor, int room_id, string details, string status)
        {
            try
            {
                var sqldata = _context.approvesdqeq.AsNoTracking().Where(x => x.s_floor == s_floor && x.room_id == room_id && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_code == HttpContext.Session.GetString("s_code")).FirstOrDefault();
                if (sqldata == null)
                {
                    approvesdqeq data = new approvesdqeq();
                    data.s_floor = s_floor;
                    data.room_id = room_id;
                    data.s_code = HttpContext.Session.GetString("s_code");
                    data.year = HttpContext.Session.GetString("year");
                    data.term = HttpContext.Session.GetInt32("term");
                    data.u_id = (int)HttpContext.Session.GetInt32("u_code");
                    data.details = details;
                    data.status = status;
                    data.lastupdate = DateTime.Now;
                    _context.approvesdqeq.Add(data);
                    _context.SaveChanges();
                }
                else
                {
                    _context.approvesdqeq.Where(x => x.id == sqldata.id)
                        .ExecuteUpdate(i => i.SetProperty(y => y.details, details)
                        .SetProperty(y => y.status, status)
                        .SetProperty(y => y.u_id, (int)HttpContext.Session.GetInt32("u_code"))
                        );
                }
            }
            catch (Exception ex)
            {
                return Json(ex);
            }


            return Json("1");
        }
        [SessionCheck]
        public IActionResult Updateapprovesdqeq(int id, string details, string status)
        {
            try
            {
                string msg = "";
                if (status == "1")
                {
                    msg = "ยกเลิกการอนุมัติ";
                }
                else if (status == "3")
                {
                    msg = "อนุมัติแล้ว";
                }
                _context.approvesdqeq.Where(x => x.id == id)
              .ExecuteUpdateAsync(x => x.SetProperty(i => i.status, status)
              .SetProperty(i => i.lastupdate, DateTime.Now)
              .SetProperty(i => i.u_id, HttpContext.Session.GetInt32("u_code"))
              .SetProperty(i => i.details, msg)
               );
            }
            catch (Exception ex)
            {
                return Json("เกิดข้อผิดพลาดในการบันทึกข้อมูล " + ex.ToString());
            }
            return Json("อนุมัติข้อมูล SDQ&EQ เรียบร้อย");
        }
        [SessionCheck]
        public async Task<IActionResult> frmnetwork_list(string level, int room, string position)
        {

            ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
            ViewBag.currentTypelevel = level;
            ViewData["s_floor"] = level;


            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
            ViewBag.currentTyperoom = Convert.ToInt32(room);
            ViewData["room_id"] = Convert.ToInt32(room);

            ViewBag.positionData = new SelectList(genposition(), "Value", "Text");
            ViewBag.currentTypeposition = position;
            ViewData["position"] = position;


            var sqldata = await _context.network.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "1").ToListAsync();

            if (level != null)
            {
                sqldata = sqldata.Where(x => x.s_floor == level).ToList();
            }
            if (room != 0)
            {
                sqldata = sqldata.Where(x => x.room_id == room).ToList();
            }
            if (position != null)
            {
                sqldata = sqldata.Where(x => x.position == position).ToList();
            }
            sqldata.OrderBy(x => x.s_floor).ToList();
            return View(sqldata.OrderBy(x => x.room_id));
        }
        public List<systemsetting> Getsetting(string s_code)
        {
            List<systemsetting> setting = _context.systemsetting.Where(z => z.s_code == s_code).ToList();
            return setting;
        }
        public ActionResult GetDistricts(int proId)
        {
            List<districts> districts = _context.districts.Where(s => s.province_id == proId).ToList();
            ViewBag.districtsoption = new SelectList(districts, "id", "name_in_thai");
            return PartialView("districtsoptionpartial");
        }
        public ActionResult GetSubdistricts(int disId)
        {
            List<subdistricts> subdistricts = _context.subdistricts.Where(s => s.district_id == disId).ToList();
            ViewBag.Subdistrictsoption = new SelectList(subdistricts, "id", "name_in_thai");
            return PartialView("Subdistrictssoptionpartial");
        }
        public JsonResult selectSBU(int id)
        {
            List<subdistricts> subdistricts = _context.subdistricts.Where(s => s.id == id).ToList();
            return Json(subdistricts);
        }
        public void comboboxfind()
        {
            var titleview = _context.title.ToList();
            var groupview = _context.groupuser.ToList();
            var categoryview = _context.category.ToList();
            if (titleview != null)
            {
                ViewBag.data = titleview;
            }
            if (groupview != null) { ViewBag.data1 = groupview; }
            if (categoryview != null) { ViewBag.data2 = categoryview; }
        }

        public List<studentsname> Getstudents(string s, int r)
        {
            var data = _context.student.Where(x => x.s_floor == s && x.room_id == r && x.studentcol == HttpContext.Session.GetString("s_code")).OrderBy(x => x.s_code).ToList();
            List<studentsname> studentsnames = new List<studentsname>(); // สร้างลิสต์ครั้งเดียว

            foreach (var dr in data)
            {
                studentsnames.Add(new studentsname() // เติมข้อมูลในลิสต์ในแต่ละรอบ
                {
                    // กำหนดค่าฟิลด์ต่าง ๆ ของ studentsname ตามข้อมูลใน dr
                    s_code = dr.s_code,
                    s_name = dr.titleId + "" + dr.s_fname + " " + dr.s_lname
                    // เพิ่มฟิลด์อื่น ๆ ตามที่คุณต้องการ
                });
            }
            return studentsnames;
        }
        public List<SelectListItem> genposition()
        {
            List<SelectListItem> roles = new List<SelectListItem>
    {
        new SelectListItem { Value = "ประธาน", Text = "ประธาน" },
        new SelectListItem { Value = "รองประธาน", Text = "รองประธาน" }
    };
            return roles;
        }
        [SessionCheck]
        [HttpGet]
        public IActionResult frmnetwork_add(int id)
        {
            ViewBag.position = new SelectList(genposition(), "Value", "Text");
            comboboxfind();
            ViewBag.Provinces = new SelectList(GetProvinces(), "id", "name_in_thai");
            ViewBag.Districts = new SelectList(GetDistricts1(0), "id", "name_in_thai");
            ViewBag.subDistricts = new SelectList(GetsubDistricts1(0), "id", "name_in_thai");
            ViewBag.sDistricts = new SelectList(GetDistricts1(0), "id", "name_in_thai");
            ViewBag.ssubDistricts = new SelectList(GetsubDistricts1(0), "id", "name_in_thai");
            ViewBag.Year = new SelectList(Getsetting(HttpContext.Session.GetString("s_code")), "s_year", "s_year");
            ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
            ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
            List<genName> genName = new List<genName>();
            //   genName = null;
            ViewBag.s_code = new SelectList(genName, "id", "name");

            if (id == null || id == 0)
            {
                return View(new network());
            }
            else
            {
                var data = _context.network.Find(id);
                int aa = 0;
                int bb = 0;
                int saa = 0;
                int sbb = 0;
                try
                {
                    aa = Convert.ToInt32(data.s_province);
                    bb = Convert.ToInt32(data.s_prefecture);
                    saa = Convert.ToInt32(data.ws_province);
                    sbb = Convert.ToInt32(data.ws_prefecture);
                }
                catch
                {
                    aa = 0;
                    bb = 0;
                    saa = 0;
                    sbb = 0;
                }
                string levelid = Convert.ToString(data.s_floor);
                ViewBag.Districts = new SelectList(GetDistricts1(aa), "id", "name_in_thai");
                ViewBag.subDistricts = new SelectList(GetsubDistricts1(bb), "id", "name_in_thai");
                ViewBag.sDistricts = new SelectList(GetDistricts1(saa), "id", "name_in_thai");
                ViewBag.ssubDistricts = new SelectList(GetsubDistricts1(sbb), "id", "name_in_thai");
                ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), levelid), "name", "name");
                ViewBag.s_code = new SelectList(Getstudents(data.s_floor, data.room_id), "s_code", "s_name");

                return View(data);
            }

        }
        [SessionCheck]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> frmnetwork_add(IFormFile postedFiles, [Bind("Id", "position", "year", "titleId", "s_fname", "s_lname", "s_floor", "room_id", "s_code", "s_address", "s_province", "s_prefecture", "s_district", "s_zipcode", "s_tel", "birthday", "s_status", "religion", "occupation", "ws_address", "ws_province", "ws_prefecture", "ws_district", "ws_zipcode", "PhotoUrl", "status", "age")] network data)
        {
            if (!ModelState.IsValid)
            {
                int maxWidth = 1280;
                int maxHeight = 720;
                var newHeight = 0;
                var newWidth = 0;


                string wwwPath = this._env.WebRootPath;
                string contentPath = this._env.ContentRootPath;
                string path = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/network/" + HttpContext.Session.GetString("s_code"));

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                if (postedFiles != null)
                {
                    string imgname1 = HttpContext.Session.GetString("s_code") + "-" + data.s_code + "-1.jpg";
                    // data.PhotoUrl = imgname1;
                    using var image1 = SixLabors.ImageSharp.Image.Load(postedFiles.OpenReadStream());
                    if (image1.Width > 1200)
                    {
                        var ratio = (double)image1.Width / (double)image1.Height;
                        var ratioImg = (double)maxWidth / (double)maxHeight;
                        if (image1.Height > image1.Width)
                        {
                            newHeight = maxHeight;
                            newWidth = (int)(ratio * newHeight);
                        }
                        else
                        {
                            newWidth = maxWidth;
                            newHeight = (int)(newWidth / ratio);
                        }
                        image1.Mutate(x => x.Resize(newWidth, newHeight));
                    }
                    image1.Save(System.IO.Path.Combine(path, imgname1));
                    data.PhotoUrl = imgname1;

                }
                else
                {
                    if (data.Id == null || data.Id == 0)
                    {
                        data.PhotoUrl = "";
                    }
                }


                if (data.Id == null || data.Id == 0)
                {
                    data.ss_code = HttpContext.Session.GetString("s_code");
                    data.u_id = (int)HttpContext.Session.GetInt32("u_code");
                    data.lastupdate = DateTime.Now;
                    data.status = "1";
                    _context.Add(data);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    data.ss_code = HttpContext.Session.GetString("s_code");
                    data.u_id = (int)HttpContext.Session.GetInt32("u_code");
                    data.lastupdate = DateTime.Now;
                    _context.Update(data);
                    await _context.SaveChangesAsync();
                }


                return RedirectToAction("frmnetwork_list");
            }
            return View();
        }
        [SessionCheck]
        public async Task<IActionResult> frmnetwork_del(int id)
        {
            await _context.network.Where(x => x.Id == id)
                .ExecuteUpdateAsync(x => x.SetProperty(i => i.status, "0")
                .SetProperty(i => i.u_id, (int)HttpContext.Session.GetInt32("u_code"))
                .SetProperty(i => i.lastupdate, DateTime.Now)
                );
            return RedirectToAction("frmnetwork_list");
        }
        public async Task<IActionResult> sendastudentscouse(string s, int r)
        {
            var data = _context.network.Count(x => x.s_floor == s && x.room_id == r && x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "1");
            if (data >= 5)
            {
                return Json(new { success = true, responseText = "จำนวนผู้ปกครองในห้องนี้เกิน 5 คนแล้วกรุณาตรวจสอบ" });
            }
            else
            {
                return Json(new { success = false, responseText = "" });
            }
        }
        public async Task<IActionResult> sendastudentsposition(string s, int r, string p)
        {
            var data = _context.network.Count(x => x.s_floor == s && x.room_id == r && x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "1" && x.position == p);
            if (data >= 1)
            {
                return Json(new { success = true, responseText = "ตำแหน่ง " + p + " มีการบันทึกแล้วกรุณาตรวจสอบ" });
            }
            else
            {
                return Json(new { success = false, responseText = "" });
            }
        }
        [SessionCheck]
        [HttpGet]
        public IActionResult frmassociate(string s)
        {
            ViewBag.networkgroup = _context.networkgroup.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "1").Include(x => x.Network).ToList();
            return View();
        }
        [SessionCheck]
        [HttpGet]
        public IActionResult frmnetworkgroup_add(string s)
        {
            ViewBag.networkgroup = _context.networkgroup.Where(x => x.s_floor == s && x.ss_code == HttpContext.Session.GetString("s_code")).Include(x => x.Network).ToList();
            ViewBag.ParentList = new SelectList(Getnamenetwork(s, 0), "s_code", "s_name");
            ViewBag.s_foor = s;
            return View();
        }
        public List<studentsname> Getnamenetwork(string s, int r)
        {
            var data = _context.network.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "1").ToList();
            if (s != null)
            {
                data = data.Where(x => x.s_floor == s).ToList();
            }
            if (r != 0)
            {
                data = data.Where(x => x.room_id == r).ToList();
            }
            List<studentsname> studentsnames = new List<studentsname>(); // สร้างลิสต์ครั้งเดียว

            foreach (var dr in data)
            {
                studentsnames.Add(new studentsname() // เติมข้อมูลในลิสต์ในแต่ละรอบ
                {
                    // กำหนดค่าฟิลด์ต่าง ๆ ของ studentsname ตามข้อมูลใน dr
                    s_code = dr.Id.ToString(),
                    s_name = dr.titleId + "" + dr.s_fname + " " + dr.s_lname
                    // เพิ่มฟิลด์อื่น ๆ ตามที่คุณต้องการ
                });
            }
            return studentsnames;
        }
        public List<studentsname> Getnamenetworkgroup(string s, int r)
        {
            var data = _context.networkgroup.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "1").Include(x => x.Network).ToList();
            if (s != null)
            {
                data = data.Where(x => x.s_floor == s).ToList();
            }
            if (r != 0)
            {
                data = data.Where(x => x.Network.room_id == r).ToList();
            }
            List<studentsname> studentsnames = new List<studentsname>(); // สร้างลิสต์ครั้งเดียว

            foreach (var dr in data)
            {
                studentsnames.Add(new studentsname() // เติมข้อมูลในลิสต์ในแต่ละรอบ
                {
                    // กำหนดค่าฟิลด์ต่าง ๆ ของ studentsname ตามข้อมูลใน dr
                    s_code = dr.n_id.ToString(),
                    s_name = dr.Network.titleId + "" + dr.Network.s_fname + " " + dr.Network.s_lname
                    // เพิ่มฟิลด์อื่น ๆ ตามที่คุณต้องการ
                });
            }
            return studentsnames;
        }
        [SessionCheck]
        [HttpPost]
        public ActionResult SaveSelectedParents(List<SelectedParentViewModel> SelectedParents)
        {
            if (SelectedParents != null && SelectedParents.Count > 0)
            {
                int i = 1;
                _context.Database.BeginTransaction();
                try
                {
                    _context.networkgroup.Where(x => x.s_floor == SelectedParents[0].s_foor).ExecuteDelete();
                    foreach (var parent in SelectedParents)
                    {
                        var newParent = new networkgroup
                        {
                            no = i,
                            ss_code = HttpContext.Session.GetString("s_code"),
                            s_floor = parent.s_foor,
                            n_id = (int)Convert.ToInt32(parent.Id),
                            position = parent.Position,
                            status = "1",
                            u_id = (int)HttpContext.Session.GetInt32("u_code"),
                            lastupdate = DateTime.Now

                        };
                        _context.networkgroup.Add(newParent);
                    }
                    _context.SaveChanges();
                    _context.Database.CommitTransaction();
                }
                catch
                {
                    _context.Database.RollbackTransaction();
                }
                return RedirectToAction("frmassociate"); // กลับไปที่หน้าแรกหลังจากบันทึกข้อมูลเสร็จสิ้น
            }

            return View("frmassociate");
        }
        [SessionCheck]
        [HttpGet]
        public IActionResult frmParentChart()
        {
            ViewBag.networkgroup = _context.Parentschool.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "1").Include(x => x.Network).ToList();
            return View();
        }
        [SessionCheck]
        [HttpGet]
        public IActionResult frmParentmanager(int no)
        {
            ViewBag.no = no;
            ViewBag.ParentList = new SelectList(Getnamenetwork(null, 0), "s_code", "s_name");
            var data = _context.Parentschool.Where(x => x.no == no && x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "1").FirstOrDefault();
            if (data == null)
            {
                return View(new Parentschool());
            }
            else
            {
                return View(data);
            }

        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> frmParentmanager([Bind("id", "no", "n_id", "position", "status")] Parentschool data)
        {
            data.u_id = (int)HttpContext.Session.GetInt32("u_code");
            data.lastupdate = DateTime.Now;
            data.ss_code = HttpContext.Session.GetString("s_code");
            if (!ModelState.IsValid)
            {
                // คืนค่าเดิมพร้อมกับข้อผิดพลาด
                ViewBag.no = data.no;
                ViewBag.ParentList = new SelectList(Getnamenetwork(null, 0), "s_code", "s_name");
                return View(data);
            }

            var sqldata = _context.Parentschool.AsNoTracking().Where(x => x.no == data.no && x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "1").FirstOrDefault();
            if (sqldata == null)
            {
                _context.Parentschool.Add(data);
            }
            else
            {
                _context.Parentschool.Update(data);
            }
            _context.SaveChanges();
            return RedirectToAction("frmParentChart");
        }
    }
}

