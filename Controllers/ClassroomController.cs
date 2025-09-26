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
using System.Data.Entity.SqlServer;
using DocumentFormat.OpenXml.Office2010.Excel;
using MySqlX.XDevAPI;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.ConstrainedExecution;
using System.Text.Json;
using DocumentFormat.OpenXml.Wordprocessing;
using Syncfusion.EJ2.Linq;
using ClosedXML.Excel;
using System.IO;
using System.Text;
// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
    public class ClassroomController : BaseController
    {
        DateTimeFormatInfo usDtfi = new CultureInfo("th-TH", false).DateTimeFormat;
        private readonly ILogger<ClassroomController> _logger;
        private readonly DotnetCoreDbContext _context;
        private readonly LineAlert _LineAlert = new LineAlert();
        private readonly IWebHostEnvironment _env;
        private readonly Dayof _Dayof = new Dayof();
        public const string tokeline = "hsIlR7riJ8S8RiAPhT5nFXdLa4aOcf7P6M8Lm3qAKhy";
        public const string linecode = "ldZKBLXgHFNLb9IvgjRAW3GMx5Wvxek6QyuRgiOgNfF";
        public ClassroomController(ILogger<ClassroomController> logger, DotnetCoreDbContext context, IWebHostEnvironment env)
        {
            _logger = logger;
            _context = context;
            _env = env;
        }
        // GET: /<controller>/
        [SessionCheck]
        public async Task<IActionResult> subjectlist()
        {
            ViewBag.today = _Dayof.genDay(System.DateTime.Now);
            var data = await _context.period.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.teacher_code == HttpContext.Session.GetString("t_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToArrayAsync();
            return View(data.OrderBy(x => x.period_day));
        }
        [SessionCheck]
        public async Task<IActionResult> subjecttimeDetails(string id, string day, string name, string s_floor, int room_id)
        {
            int d = _Dayof.genDay1(day);
            var data = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == s_floor && x.room_id == room_id && x.period == id).ToArrayAsync();
            var dataCheck = data.Where(x => x.period == id && (int)Convert.ToDateTime(x.checkdate1).DayOfWeek == d).ToList();
            var dataHead = dataCheck.GroupBy(x => x.checkdate).Select(x => new { checkdate = x.Key, Count = x.Count() > 1 }).ToList();
            var datastu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == s_floor && x.room_id == room_id).ToListAsync();
            ViewBag.dataCheck = dataCheck;
            ViewBag.dataHead = dataHead;
            ViewBag.name = name;
            ViewBag.period = day;
            ViewBag.id = id;
            ViewBag.datastu = datastu;
            return View();
        }
        [SessionCheck]
        public async Task<IActionResult> sumsubjectall(string s_floor, int room_id, string subject_id, string subject_name, string day, string u_code, int type)
        {
            var acc = await _context.account.Where(x => x.idref == u_code).FirstOrDefaultAsync();
            var sqlp = await _context.period.Where(x => x.subject_id == subject_id && x.s_floor == s_floor && x.room_id == room_id && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_code == HttpContext.Session.GetString("s_code") && x.teacher_code == HttpContext.Session.GetString("t_code")).ToListAsync();
            //  IQueryable<checkname> data1;
            var data1 = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == s_floor && x.room_id == room_id && x.c_code == subject_id && x.u_code == acc.id.ToString() && x.period != "0").ToListAsync();


            ViewBag.s_floor = s_floor;
            ViewBag.room_id = room_id;
            ViewBag.subject_id = subject_id;
            ViewBag.subject_name = subject_name;
            ViewBag.day = day;

            // var dataCheck =  await data1.Where(x => (int)Convert.ToDateTime(x.checkdate1).DayOfWeek == d).ToListAsync();
            // var dataCheck = await data1.ToListAsync();
            // IQueryable<checkname> dataCheck =  _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == s_floor && x.room_id == room_id && x.period != "0");
            if (sqlp.Count >= 1)
            {

                /* int a = 0;
                 List<int> termsList = new List<int>();
                 foreach (var ii in sqlp)
                 {
                     termsList.Add(_Dayof.genDay1(ii.period_day));
                     // d[a] = ;

                 }
                 int[] d = termsList.ToArray();
                 var dataCheck = data1.Where(x => d.Contains((int)Convert.ToDateTime(x.checkdate1).DayOfWeek)).ToList();
                */
                var dataCheck = data1.OrderBy(x => x.checkdate1).ToList();
                var dataHead = dataCheck;
                ViewBag.dataCheck = dataCheck;
                ViewBag.dataHead = dataHead;
                ViewBag.datacouse = sqlp;




            }
            //await dataCheck.ToListAsync();

            // var dataHead = await dataCheck.GroupBy(x => x.checkdate).Select(x => new { checkdate = x.Key, Count = x.Count() > 1 }).ToListAsync();




            var data = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
            if (type == 2)
            {
                data = data.Where(x => _context.studentgroup.Any(g => g.StudentID == x.s_code && g.GroupID == room_id)).ToList();
            }
            else
            {
                data = data.Where(x => x.s_floor == s_floor && x.room_id == room_id).ToList();
            }


            return View(data.OrderBy(x => x.s_code));
        }
        [SessionCheck]
        public async Task<IActionResult> tableroomlist(string id)
        {
            var dataperiod = await _context.period.Where(x => x.teacher_code == id && x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            if (dataperiod != null)
            {
                ViewBag.dataperiod = dataperiod;
            }
            return View();
        }
        [SessionCheck]
        public async Task<IActionResult> course_list()
        {
            IQueryable<course> data;
            data = _context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.account);
            ViewBag.dcouse = _context.dcourse.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList();

            return View(data.OrderBy(x => x.id).ToList());
        }
        [SessionCheck]
        public async Task<IActionResult> frmregeterAll(string level)
        {
            ViewBag.levelData = new SelectList(_context.category.ToList(), "categoryId", "categoryName");
            ViewBag.currentTypelevel = level;
            var sqldataT = await _context.account.Include(x => x.teacher).Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.teacher.categoryId != "").ToListAsync();

            if (level != null || level != "")
            {
                sqldataT = sqldataT.Where(x => x.teacher.categoryId == level).ToList();
            }
            ViewBag.period = await _context.period.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
            var checknames = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();

            var searchs = new List<string>();
            foreach (var dr in sqldataT)
            {

                searchs.Add(dr.id.ToString());

            }
            ViewBag.checkname = checknames.Where(p => searchs.Any(s => p.u_code.Contains(s))).ToList();
            return View(sqldataT.OrderBy(x => x.id));
        }
        [SessionCheck]
        [HttpGet]
        public IActionResult course_add()
        {
            ViewBag.data2 = _context.category.ToList();
            return View(new course());
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> course_add([FromBody] showcouse data)
        {

            try
            {
                if (data.courses[0].id == 0)
                {
                    data.courses[0].s_code = HttpContext.Session.GetString("s_code");
                    data.courses[0].year = HttpContext.Session.GetString("year");
                    data.courses[0].term = HttpContext.Session.GetInt32("term");
                    data.courses[0].u_id = (int)HttpContext.Session.GetInt32("u_code");
                    data.courses[0].lastupdate = DateTime.Now;
                    await _context.AddAsync(data.courses[0]);
                    await _context.SaveChangesAsync();
                    var hdata = _context.course.Where(x => x.c_code == data.courses[0].c_code && x.s_code == HttpContext.Session.GetString("s_code") && x.status == "1").FirstOrDefault();
                    if (hdata != null)
                    {
                        for (int i = 0; i < data.dcourses.Count; i++)
                        {
                            data.dcourses[i].hid = hdata.id;
                            data.dcourses[i].s_code = hdata.s_code;
                            data.dcourses[i].c_code = hdata.c_code;
                            data.dcourses[i].lastupdate = DateTime.Now;
                        }
                        await _context.AddRangeAsync(data.dcourses);
                        await _context.SaveChangesAsync();
                    }
                }
                else
                {
                    await _context.course.Where(x => x.id == data.courses[0].id)
                        .ExecuteUpdateAsync(x => x.SetProperty(i => i.c_code, data.courses[0].c_code)
                        .SetProperty(i => i.c_name, data.courses[0].c_name)
                        .SetProperty(i => i.c_type, data.courses[0].c_type)
                        .SetProperty(i => i.c_list, data.courses[0].c_list)
                        .SetProperty(i => i.credit, data.courses[0].credit)
                        .SetProperty(i => i.lastupdate, DateTime.Now)
                        );
                    await _context.dcourse.AsTracking().Where(x => x.hid == data.courses[0].id)
                       .ExecuteDeleteAsync();
                    for (int i = 0; i < data.dcourses.Count; i++)
                    {
                        data.dcourses[i].hid = data.courses[0].id;
                        data.dcourses[i].s_code = HttpContext.Session.GetString("s_code"); ;
                        data.dcourses[i].c_code = data.courses[0].c_code;
                        data.dcourses[i].lastupdate = DateTime.Now;
                    }
                    await _context.AddRangeAsync(data.dcourses);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                return Json(ex);
            }
            return Json("1");
        }
        [HttpGet]
        public IActionResult course_edit(int Id)
        {
            ViewBag.data2 = _context.category.ToList();
            ViewBag.dcourses = _context.dcourse.Where(x => x.hid == Id).ToList();
            return View(_context.course.Find(Id));
        }
        [SessionCheck]
        public async Task<IActionResult> insertexplain(int id, string explain)
        {
            string r = "แก้ไขข้อมูลเรียบร้อย";
            try
            {
                await _context.course.Where(x => x.id == id)
                    .ExecuteUpdateAsync(x => x.SetProperty(x => x.explain, explain)
                    .SetProperty(x => x.u_id, HttpContext.Session.GetInt32("u_code"))
                    .SetProperty(x => x.lastupdate, DateTime.Now)
                    );
            }
            catch (Exception ex)
            {
                return Json("เกิดปัญหา " + ex.ToString());
            }
            return Json(r);
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> course_edit([FromBody] showcouse data)
        {
            try
            {

            }
            catch (Exception ex)
            {
                return Json(ex);
            }
            return Json("1");
        }
        [SessionCheck]
        public async Task<IActionResult> course_del(int? id)
        {
            var datadel = await _context.course.FindAsync(id);
            _context.course.Remove(datadel);
            await _context.SaveChangesAsync();
            return RedirectToAction("course_list");

        }
        public async Task<IActionResult> sendatacouse(string c_code)
        {
            int i = await _context.course.CountAsync(x => x.c_code == c_code && x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));
            if (i == 1)
            {
                return Json(new { success = true, responseText = "รหัสวิชา " + c_code + " นี้มีการเพิ่มข้อมูลแล้วกรุณาตรวจสอบ" });
            }
            else
            {
                return Json(new { success = false, responseText = "The attached file is not supported." });
            }
        }
        [SessionCheck]
        public async Task<IActionResult> periodDay_list()
        {
            IQueryable<periodDay> data;
            data = _context.periodDay.Where(x => x.s_code == HttpContext.Session.GetString("s_code"));
            return View(data.OrderBy(x => x.id).ToList());
        }

        public List<room> Getlrrom1(string s_code, string levelId)
        {
            List<room> data = _context.room.Where(z => z.s_code == s_code && z.level_id == levelId).ToList();
            return data;
        }
        public List<room> Getlrrom2(string s_code, int levelId)
        {
            List<room> data = _context.room.Where(z => z.s_code == s_code && z.levelid == levelId).ToList();
            return data;
        }
        public async Task<IActionResult> sendataperiodDay(string No)
        {
            int i = await _context.periodDay.CountAsync(x => x.No == No && x.s_code == HttpContext.Session.GetString("s_code"));
            if (i == 1)
            {
                return Json(new { success = true, responseText = "ชื่อคาบ " + No + " นี้มีการเพิ่มข้อมูลแล้วกรุณาตรวจสอบ" });
            }
            else
            {
                return Json(new { success = false, responseText = "The attached file is not supported." });
            }
        }
        [HttpPost]
        public IActionResult GetPartialViewCouse(string s_code, string day, string p, int pid)
        {
            var dd = new period();
            try
            {
                //get data
                ViewBag.p = s_code;
                ViewBag.day = day;


                var model = _context.period.Where(x => x.id == pid).ToList();
                var data = model.Where(x => x.id == pid).FirstOrDefault();
                //  ViewBag.datastu = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == s_code).ToList();

                int group = 0;

                if (data == null)
                {
                    // data.s_floor = "0";
                    //data.room_id = 0;
                    //data.subject_id = "";
                    dd.s_floor = "";
                    ViewBag.isSubject = "1";
                    ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
                    ViewBag.couseData = new SelectList(_context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "c_code", "c_name");
                    ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "name", "name");
                }
                else
                {
                    dd = data;
                    ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
                    ViewBag.couseData = new SelectList(_context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "c_code", "c_name");
                    ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), data.s_floor), "name", "name");
                    ViewBag.isSubject = data.type;
                    group = data.room_id;
                }
                ViewBag.groupData = new SelectList(_context.groups.Where(x => x.Grade == HttpContext.Session.GetString("s_code")).ToList(), "GroupID", "GroupName");
                ViewBag.currentTypegroup = group;
                ViewData["group"] = group;

            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                _logger.LogError(ex, "Error in GetPartialViewCouse");
                return StatusCode(500, "Internal error: " + ex.Message);
            }
            return PartialView("_popupcouse", dd);
        }
        [HttpPost]
        public IActionResult GetCheckcourse(int p, string d, string l, int r)
        {
            string a = "";
            string c = "";
            var sqldata = _context.period.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_floor == l && x.room_id == r && x.period_day == d && x.period_id == p && x.term == (int)HttpContext.Session.GetInt32("term") && x.year == HttpContext.Session.GetString("year")).FirstOrDefault();
            if (sqldata != null)
            {
                a = "คาบนี้มีการลงทะเบียนในรายวิชา : " + sqldata.subject_id + " " + sqldata.subject_name + "โดย " + sqldata.teacher_name + " แล้วกรุณาตรวจสอบ";
                //  c = "ว21010 วิทยาการคำนวณ";
            }
            else
            {
                // = "1";
                a = "1";
            }
            return Json(a);
        }
        [HttpPost]
        public IActionResult GetCheckgroup(int p, string d, string l, int r, int g_id)
        {
            string a = "";
            string c = "";
            var sqldata = _context.period.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_floor == "กิจกรรม" && x.room_id == g_id && x.period_day == d && x.period_id == p && x.term == (int)HttpContext.Session.GetInt32("term") && x.year == HttpContext.Session.GetString("year")).FirstOrDefault();
            if (sqldata != null)
            {
                a = "คาบนี้มีการลงทะเบียนในรายวิชา : " + sqldata.subject_id + " " + sqldata.subject_name + "โดย " + sqldata.teacher_name + " แล้วกรุณาตรวจสอบ";
                //  c = "ว21010 วิทยาการคำนวณ";
            }
            else
            {
                // = "1";
                a = "1";
            }
            return Json(a);
        }
        [HttpGet]
        // [ValidateAntiForgeryToken]
        public IActionResult CreateCourse(string level, int room, string couse, string day, int p, string courseType, int g_id)
        {
            ModelState.Remove("g_id");
            if (ModelState.IsValid)
            {
                var sqldata = _context.period.Where(x => x.period_day == day && x.s_floor == level && x.room_id == room && x.period_id == p && x.s_code == HttpContext.Session.GetString("s_code") && x.term == (int)HttpContext.Session.GetInt32("term") && x.year == HttpContext.Session.GetString("year")).AsTracking().FirstOrDefault();
                var sqlsubject = _context.course.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.c_code == couse).AsNoTracking().FirstOrDefault();
                if (sqldata == null)
                {

                    var datainsert = new period();
                    if (courseType == "subject")
                    {

                        datainsert.period_day = day;
                        datainsert.period_id = p;
                        datainsert.room_id = room;
                        datainsert.subject_id = couse;
                        datainsert.subject_name = sqlsubject.c_name;
                        datainsert.s_code = HttpContext.Session.GetString("s_code");
                        datainsert.s_floor = level;
                        datainsert.teacher_code = HttpContext.Session.GetString("t_code");
                        datainsert.teacher_name = HttpContext.Session.GetString("f_name");
                        datainsert.term = (int)HttpContext.Session.GetInt32("term");
                        datainsert.year = HttpContext.Session.GetString("year");
                        datainsert.type = 1;
                        datainsert.lastupdate = DateTime.Now;
                    }
                    else
                    {
                        var sqlgroup = _context.groups.Where(x => x.Grade == HttpContext.Session.GetString("s_code") && x.GroupID == g_id).FirstOrDefault();

                        datainsert.period_day = day;
                        datainsert.period_id = p;
                        datainsert.room_id = g_id;
                        datainsert.subject_id = sqlgroup.subject_id;
                        datainsert.subject_name = sqlgroup.GroupName;
                        datainsert.s_code = HttpContext.Session.GetString("s_code");
                        datainsert.s_floor = "กิจกรรม";
                        datainsert.teacher_code = HttpContext.Session.GetString("t_code");
                        datainsert.teacher_name = HttpContext.Session.GetString("f_name");
                        datainsert.term = (int)HttpContext.Session.GetInt32("term");
                        datainsert.year = HttpContext.Session.GetString("year");
                        datainsert.type = 2;
                        datainsert.lastupdate = DateTime.Now;

                    }


                    _context.period.Add(datainsert);
                    _context.SaveChanges();

                }
                else
                {
                    _context.period.Where(x => x.id == sqldata.id).AsNoTracking()
                         .ExecuteUpdate(x => x.SetProperty(i => i.period_day, day)
                         .SetProperty(i => i.period_id, p)
                         .SetProperty(i => i.subject_id, couse)
                         .SetProperty(i => i.subject_name, sqlsubject.c_name)
                         );
                }
            }
            return Json("s");
        }
        [HttpGet]
        // [ValidateAntiForgeryToken]
        public IActionResult DeleteCourse(int id)
        {
            string r = "0";
            var sqldata = _context.period.FirstOrDefault(x => x.id == id);

            if (sqldata != null)
            {
                _context.period
                    .Where(x => x.id == id)
                    .ExecuteDelete(); // ไม่ต้อง AsNoTracking()
                r = "1";
            }

            return Json(r);
        }
        [SessionCheck]
        public async Task<IActionResult> sumcousetotol(string s_floor, int room_id, string subject_id, string subject_name, string day, string id, string type)
        {
            try
            {
                var datacouseregister = await _context.hcouseregister.AsNoTracking().Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == s_floor && x.room_id == room_id && x.c_code == subject_id && x.status == "1").ToListAsync();
                var sqlcouse = await _context.course.Where(x => x.c_code == subject_id && x.s_code == HttpContext.Session.GetString("s_code")).AsNoTracking().FirstOrDefaultAsync();
                int Hid = 0;
                if (sqlcouse != null)
                {
                    Hid = sqlcouse.id;
                }
                var sqlDcouse = await _context.dcourse.AsNoTracking().Where(x => x.hid == Hid).ToListAsync();

                var sqlstu = await _context.student.Where(x => x.s_floor == s_floor && x.room_id == room_id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").AsNoTracking().ToListAsync();
                // var countDcouse = sqlDcouse.Count();
                if (sqlDcouse.Count == 0)
                {
                    Notify("กรุณาเพิ่มข้อมูลหน่วยการเรียนรู้ในรายวิชา" + subject_id + " " + subject_name + " ก่อน", "ตรวจสอบ", notificationType: NotificationType.error);
                    return RedirectToAction("subjectlist", "Classroom", new { @id = id });
                }
                if (datacouseregister.Count == 0)
                {
                    //  var sqlsetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();

                    foreach (var dr in sqlstu)
                    {
                        try
                        {

                            _context.Database.BeginTransaction();
                            Hcouseregister hcouseregister = new Hcouseregister();
                            hcouseregister.classtype = "ระดับมัธยม";
                            hcouseregister.c_code = subject_id;
                            hcouseregister.grade = "";
                            hcouseregister.Idcard = dr.Idcard;
                            hcouseregister.lastupdate = DateTime.Now;
                            hcouseregister.room_id = dr.room_id ?? 0;
                            hcouseregister.score = 0;
                            hcouseregister.ss_code = HttpContext.Session.GetString("s_code");
                            hcouseregister.status = "1";
                            hcouseregister.s_code = dr.s_code;
                            hcouseregister.s_floor = dr.s_floor;
                            hcouseregister.term = (int)HttpContext.Session.GetInt32("term");
                            hcouseregister.type = type;
                            hcouseregister.t_code = (int)HttpContext.Session.GetInt32("u_code");
                            hcouseregister.unit = sqlcouse.credit;
                            hcouseregister.u_id = (int)HttpContext.Session.GetInt32("u_code");
                            hcouseregister.year = HttpContext.Session.GetString("year");

                            _context.Add(hcouseregister);
                            _context.SaveChanges();
                            var hregister = await _context.hcouseregister.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.c_code == subject_id && x.term == HttpContext.Session.GetInt32("term") && x.year == HttpContext.Session.GetString("year") && x.s_floor == dr.s_floor && x.room_id == dr.room_id && x.s_code == dr.s_code).AsNoTracking().FirstOrDefaultAsync();
                            var cdr = new List<Dcouseregister>();


                            foreach (var ddr in sqlDcouse)
                            {
                                if (hregister.c_code != "")
                                {
                                    var datad = new Dcouseregister()
                                    {
                                        h_id = hregister.id,
                                        c_code = hregister.c_code,
                                        Fullscore = ddr.score,
                                        lastupdate = DateTime.Now,
                                        no = ddr.no,
                                        score = 0,
                                        ss_code = HttpContext.Session.GetString("s_code"),
                                        status = "1",
                                        u_id = (int)HttpContext.Session.GetInt32("u_code")
                                    };

                                    cdr.Add(datad);
                                }
                            }

                            _context.Set<Dcouseregister>().AddRange(cdr);
                            // _context.ChangeTracker.DetectChanges();
                            _context.SaveChanges();
                            _context.Database.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            _context.Database.RollbackTransaction();
                        }


                    }

                }
                else
                {
                    var countstu = sqlstu.Count;
                    var countsregister = datacouseregister.Count;
                    // ดึงรายการ s_code จาก sqlstu
                    var studentCodes = sqlstu.Select(x => x.s_code).ToHashSet(); // ใช้ HashSet เพื่อเพิ่มความเร็วในการค้นหา
                    if (countstu != countsregister)
                    {
                        // ค้นหา s_code ใน datacouseregister ที่ไม่มีอยู่ใน sqlstu
                        var invalidEntries = datacouseregister
                            .Where(x => !studentCodes.Contains(x.s_code))
                            .ToList();

                        // อัปเดตสถานะเป็น 0 สำหรับรายการที่ไม่อยู่ใน sqlstu
                        foreach (var invalid in invalidEntries)
                        {
                            invalid.status = "0";
                        }

                        // บันทึกการเปลี่ยนแปลงในฐานข้อมูล
                        await _context.SaveChangesAsync();
                    }
                    var sqldregeter = _context.dcouseregister.Count(x => x.h_id == Convert.ToInt32(datacouseregister[0].id));
                    if (sqldregeter != sqlDcouse.Count)
                    {

                        foreach (var dr in sqlstu)
                        {
                            var hregister = await _context.hcouseregister.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.c_code == subject_id && x.term == HttpContext.Session.GetInt32("term") && x.year == HttpContext.Session.GetString("year") && x.s_floor == dr.s_floor && x.room_id == dr.room_id && x.s_code == dr.s_code).AsNoTracking().FirstOrDefaultAsync();
                            var cdr = new List<Dcouseregister>();
                            foreach (var ddr in sqlDcouse)
                            {
                                var sqlDregeter = await _context.dcouseregister.AsNoTracking().Where(x => x.h_id == hregister.id).FirstOrDefaultAsync();
                                if (ddr.no != sqlDregeter.no)
                                {
                                    var datad = new Dcouseregister()
                                    {
                                        h_id = hregister.id,
                                        c_code = hregister.c_code,
                                        Fullscore = ddr.score,
                                        lastupdate = DateTime.Now,
                                        no = ddr.no,
                                        score = 0,
                                        ss_code = HttpContext.Session.GetString("s_code"),
                                        status = "1",
                                        u_id = (int)HttpContext.Session.GetInt32("u_code")
                                    };

                                    cdr.Add(datad);
                                }
                            }

                            _context.Set<Dcouseregister>().AddRange(cdr);
                            // _context.ChangeTracker.DetectChanges();
                            _context.SaveChanges();
                        }
                    }
                }
                var dataCharacterAssessment = await _context.characterAssessment.Where(x => x.SchoolID == HttpContext.Session.GetString("s_code") && x.s_floor == s_floor && x.room_id == room_id && x.SubjectID == subject_id).ToListAsync();
                if (dataCharacterAssessment.Count == 0)
                {
                    foreach (var dr in sqlstu)
                    {
                        try
                        {
                            // เพิ่มข้อมูลลงในตาราง CharacterAssessment
                            var newAssessment = new CharacterAssessment
                            {
                                StudentID = dr.s_code,
                                SchoolID = HttpContext.Session.GetString("s_code"),
                                s_floor = s_floor,
                                room_id = room_id,
                                AcademicYear = HttpContext.Session.GetString("year"), // ระบุปีการศึกษา
                                Semester = (int)HttpContext.Session.GetInt32("term"), // ระบุเทอม
                                TeacherID = (int)HttpContext.Session.GetInt32("u_code"), // ระบุรหัสครู
                                SubjectID = subject_id,
                                LoveCountry = 0, // กำหนดค่าเริ่มต้น
                                Honesty = 0,
                                Discipline = 0,
                                Eagerness = 0,
                                Sufficiency = 0,
                                Commitment = 0,
                                LoveThai = 0,
                                PublicSpirit = 0,
                                AssessmentResult = "ต้องปรับปรุง", // ค่าผลลัพธ์เริ่มต้น
                                lastupdate = DateTime.Now // สถานะเริ่มต้น
                            };

                            _context.characterAssessment.Add(newAssessment);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error adding assessment for student {dr.s_code}: {ex.Message}");
                        }
                    }
                    // บันทึกข้อมูลลงฐานข้อมูล
                    await _context.SaveChangesAsync();
                }
                else
                {
                    var countstu = sqlstu.Count;
                    var countsregister = dataCharacterAssessment.Count;
                    // ดึงรายการ s_code จาก sqlstu
                    var studentCodes = sqlstu.Select(x => x.s_code).ToHashSet(); // ใช้ HashSet เพื่อเพิ่มความเร็วในการค้นหา
                    if (countstu != countsregister)
                    {
                        // ค้นหา s_code ใน datacouseregister ที่ไม่มีอยู่ใน sqlstu
                        var invalidEntries = dataCharacterAssessment
                            .Where(x => !studentCodes.Contains(x.StudentID))
                            .ToList();

                        // ลบรายการที่ไม่มีใน sqlstu ออกจาก dataCharacterAssessment
                        if (invalidEntries.Any())
                        {
                            _context.characterAssessment.RemoveRange(invalidEntries);
                            await _context.SaveChangesAsync();
                        }

                        // เพิ่มรายการใหม่ที่มีใน sqlstu แต่ไม่มีใน dataCharacterAssessment
                        var existingStudentIDs = dataCharacterAssessment.Select(x => x.StudentID).ToHashSet();
                        var newEntries = sqlstu
                            .Where(x => !existingStudentIDs.Contains(x.s_code))
                            .Select(x => new CharacterAssessment
                            {
                                StudentID = x.s_code,
                                SchoolID = HttpContext.Session.GetString("s_code"),
                                s_floor = s_floor,
                                room_id = room_id,
                                AcademicYear = HttpContext.Session.GetString("year"), // ระบุปีการศึกษา
                                Semester = (int)HttpContext.Session.GetInt32("term"), // ระบุเทอม
                                TeacherID = (int)HttpContext.Session.GetInt32("u_code"), // ระบุรหัสครู
                                SubjectID = subject_id,
                                LoveCountry = 0,
                                Honesty = 0,
                                Discipline = 0,
                                Eagerness = 0,
                                Sufficiency = 0,
                                Commitment = 0,
                                LoveThai = 0,
                                PublicSpirit = 0,
                                AssessmentResult = "ต้องปรับปรุง",
                                lastupdate = DateTime.Now
                            })
                            .ToList();

                        if (newEntries.Any())
                        {
                            _context.characterAssessment.AddRange(newEntries);
                            await _context.SaveChangesAsync();
                        }
                    }
                }
                var courses = await _context.course.Include(x => x.account).Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.c_code == subject_id).FirstOrDefaultAsync();
                if (ViewBag.couse != null || courses.c_code != "")
                {
                    ViewBag.Dcouse = await _context.dcourse.Where(x => x.hid == courses.id).ToListAsync();
                    ViewBag.couse = courses;

                    ViewBag.Hcouseregister = await _context.hcouseregister.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.c_code == subject_id && x.s_floor == s_floor && x.room_id == room_id).ToListAsync();
                    ViewBag.Dcouseregister = await _context.dcouseregister.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.c_code == subject_id).ToListAsync();


                    ViewBag.dataCheck = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.c_code == courses.c_code && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == s_floor && x.room_id == room_id).OrderBy(x => x.checkdate1).ToListAsync();
                    ViewBag.s_floor = s_floor;
                    ViewBag.room_id = room_id;
                    ViewBag.subject_id = subject_id;
                    ViewBag.subject_name = subject_name;
                    ViewBag.day = day;
                    ViewBag.CharacterAssessment = await _context.characterAssessment.Where(x => x.SchoolID == HttpContext.Session.GetString("s_code") && x.s_floor == s_floor && x.room_id == room_id && x.SubjectID == subject_id).ToListAsync();
                }
                else
                {
                    ViewBag.Dcouse = null;
                    ViewBag.couse = null;
                    ViewBag.Hcouseregister = null;
                    ViewBag.Dcouseregister = null;
                    ViewBag.dataCheck = null;
                    ViewBag.CharacterAssessment = null;
                }
                return View(sqlstu.OrderBy(x => x.s_code));
            }
            catch (Exception ex)
            {
                Notify("เกิดข้อผิดพลาดในการใช้งาน" + ex.ToString(), "ตรวจสอบ", notificationType: NotificationType.error);
                return RedirectToAction("subjectlist", "Classroom", new { @id = id });
            }

        }
        [HttpPost]
        public async Task<IActionResult> UpdateCriterion([FromBody] List<CriterionUpdateModel> updates)
        {
            foreach (var update in updates)
            {
                var student = await _context.characterAssessment
                    .FirstOrDefaultAsync(x => x.AssessmentID == update.StudentId);

                if (student != null)
                {
                    // อัปเดตค่า
                    switch (update.Criterion)
                    {
                        case "1": student.LoveCountry = int.Parse(update.Value); break;
                        case "2": student.Honesty = int.Parse(update.Value); break;
                        case "3": student.Discipline = int.Parse(update.Value); break;
                        case "4": student.Eagerness = int.Parse(update.Value); break;
                        case "5": student.Sufficiency = int.Parse(update.Value); break;
                        case "6": student.Commitment = int.Parse(update.Value); break;
                        case "7": student.LoveThai = int.Parse(update.Value); break;
                        case "8": student.PublicSpirit = int.Parse(update.Value); break;
                    }
                    // คำนวณแปลผลหลังการอัปเดต
                    student.AssessmentResult = CalculateMode(new List<int>
                {
                student.LoveCountry,
                student.Honesty,
                student.Discipline,
                student.Eagerness,
                student.Sufficiency,
                student.Commitment,
                student.LoveThai,
                student.PublicSpirit
                 });
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
        // ฟังก์ชันสำหรับคำนวณ Mode
        private string CalculateMode(List<int> values)
        {
            // คำนวณ Mode (ฐานนิยม)
            var mode = values.GroupBy(v => v)
                             .OrderByDescending(g => g.Count())
                             .ThenByDescending(g => g.Key) // เลือกค่าที่มากที่สุดถ้ามี Mode ซ้ำ
                             .Select(g => g.Key)
                             .FirstOrDefault();

            // แปลง Mode เป็นข้อความ
            return mode switch
            {
                0 => "ไม่ผ่าน",
                1 => "ผ่านเกณฑ์",
                2 => "ดี",
                3 => "ดีเยี่ยม",
                _ => "ไม่ทราบผล"
            };
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> insertsumcouse(string s_code, int h_id, int no)
        {
            int no_ = 7;
            decimal unit = 0;
            string grad = "";

            var sqldatad = await _context.dcouseregister.Where(x => x.h_id == h_id && x.no == no && x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking().FirstOrDefaultAsync();
            if (sqldatad != null)
            {
                await _context.dcouseregister.Where(x => x.h_id == h_id && x.no == no).AsNoTracking()
                    .ExecuteUpdateAsync(x => x.SetProperty(i => i.score, Convert.ToDecimal(s_code))
                    .SetProperty(i => i.u_id, HttpContext.Session.GetInt32("u_code"))
                    .SetProperty(i => i.lastupdate, DateTime.Now)
                    );
                var sqld = await _context.dcouseregister.Where(x => x.h_id == h_id && x.ss_code == HttpContext.Session.GetString("s_code")).ToListAsync();
                if (sqld.Count > 0)
                {
                    foreach (var dr in sqld)
                    {
                        unit += dr.score;
                        no_ += 1;
                    }
                    if (unit < 50)
                    {
                        grad = "0";
                    }
                    else if (unit < 55)
                    {
                        grad = "1";
                    }
                    else if (unit < 60)
                    {
                        grad = "1.5";
                    }
                    else if (unit < 65)
                    {
                        grad = "2";
                    }
                    else if (unit < 70)
                    {
                        grad = "2.5";
                    }
                    else if (unit < 75)
                    {
                        grad = "3";
                    }
                    else if (unit < 80)
                    {
                        grad = "3.5";
                    }
                    else if (unit <= 100)
                    {
                        grad = "4";
                    }



                    await _context.hcouseregister.Where(x => x.id == h_id)
                        .ExecuteUpdateAsync(x => x.SetProperty(i => i.score, unit)
                        .SetProperty(i => i.grade, grad)
                        .SetProperty(i => i.u_id, HttpContext.Session.GetInt32("u_code"))
                    .SetProperty(i => i.lastupdate, DateTime.Now)
                    );
                }
            }
            else
            {

            }
            string sumunit = unit.ToString("00.##");
            return Json(new showgrad { sum = sumunit, grade = grad, unit = no_, unitgrade = no_ + 1 });
        }
        [SessionCheck]
        public async Task<IActionResult> frmScoreexceeded(string level, int room, decimal txttotal)
        {
            ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
            ViewBag.currentTypelevel = level;
            ViewData["s_floor"] = level;


            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
            ViewBag.currentTyperoom = Convert.ToInt32(room);
            ViewData["room_id"] = Convert.ToInt32(room);

            ViewBag.txttotal = txttotal;

            var dataroom = await _context.room.Where(x => x.level_id == level && x.s_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();
            // ดึงข้อมูล period และจัดกลุ่ม
            var dataperiod = await _context.period
                .Where(x => x.s_floor == level && x.s_code == HttpContext.Session.GetString("s_code"))
                .AsNoTracking()
                .GroupBy(x => new { x.subject_id, x.s_floor, x.room_id, x.subject_name, x.teacher_name })
                .Select(g => new
                {
                    g.Key.subject_id,
                    g.Key.s_floor,
                    g.Key.room_id,
                    g.Key.subject_name,
                    g.Key.teacher_name,
                    Count = g.Count()
                })
                .ToListAsync();
            var datastudents = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.s_staus == "1").AsNoTracking().ToListAsync();

            if (room != 0)
            {
                dataroom = dataroom.Where(x => x.name == room.ToString()).ToList();
                dataperiod = dataperiod.Where(x => x.room_id == room).ToList();
                datastudents = datastudents.Where(x => x.room_id == room).ToList();
            }

            // เตรียมผลลัพธ์
            int i = 1;
            var cdr = new List<viewcountcouse>();

            // รวมข้อมูลระหว่าง dataroom, dataperiod, และ checkname ใน Query เดียว
            var checknameData = await _context.checkname
                .Where(x => x.ss_code == HttpContext.Session.GetString("s_code") &&
                            x.s_year == HttpContext.Session.GetString("year") &&
                            x.term == HttpContext.Session.GetInt32("term") &&
                            x.s_floor == level &&
                            dataroom.Select(r => r.name).Contains(x.room_id.ToString()) &&
                            dataperiod.Select(p => p.subject_id).Contains(x.c_code))
                .GroupBy(x => new { x.s_code, x.c_code })
                .Select(g => new
                {
                    g.Key.s_code,
                    g.Key.c_code,
                    ccount = g.Count(),
                    c1 = g.Count(x => x.c1 == "1"),
                    c2 = g.Count(x => x.c1 == "2" || x.c1 == "3" || x.c1 == "5" || x.c1 == "7")
                })
                .ToListAsync();

            foreach (var dp in dataperiod)
            {
                var periodChecknames = checknameData.Where(x => x.c_code == dp.subject_id).ToList();

                foreach (var dt in periodChecknames)
                {
                    var total = dt.ccount;
                    if (total > 0)
                    {
                        var c1 = (dt.c1 * 100) / total;
                        var c2 = (dt.c2 * 100) / total;

                        if (c1 < txttotal)
                        {
                            var datastu = datastudents.FirstOrDefault(x => x.s_code == dt.s_code);
                            if (datastu != null)
                            {
                                cdr.Add(new viewcountcouse
                                {
                                    no = i++,
                                    pic = datastu.PhotoUrl,
                                    s_code = datastu.s_code,
                                    title = datastu.titleId,
                                    fname = datastu.s_fname,
                                    lname = datastu.s_lname,
                                    s_frool = datastu.s_floor,
                                    room_id = datastu.room_id ?? 0,
                                    c_code = dp.subject_id,
                                    c_name = dp.subject_name,
                                    name = dp.teacher_name,
                                    score = c1.ToString()
                                });
                            }
                        }
                    }
                }
            }

            // ส่งข้อมูลไปยัง View
            ViewBag.data = cdr;
            return View(cdr);
        }
        [HttpPost]
        public async Task<IActionResult> GetPartialViewScoreexceeded(string s_code, string c_code, string sum)
        {
            //get data
            var model = await _context.checkname.Where(x => x.s_code == s_code && x.c_code == c_code && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.status == "1").AsNoTracking().ToListAsync();
            ViewBag.datastu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == s_code).AsNoTracking().ToListAsync();
            ViewBag.sum = sum;
            ViewBag.count = model.Count();
            return PartialView("_PopViewScoreexceeded", model);
        }
        [SessionCheck]
        public async Task<IActionResult> frmregetercouse(string level, int room, string s_code)
        {
            ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
            ViewBag.currentTypelevel = level;
            ViewData["s_floor"] = level;


            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
            ViewBag.currentTyperoom = Convert.ToInt32(room);
            ViewData["room_id"] = Convert.ToInt32(room);
            return View();
        }
        [SessionCheck]
        public async Task<IActionResult> frmstudentsfall_list(string c_id, string t_id, string level, int room, string cb1, string status, string Sort)
        {

            ViewBag.statusData = new List<SelectListItem>
    {
        new SelectListItem { Value = "0", Text = "ข้อมูลที่ถูกลบ" },
        new SelectListItem { Value = "1", Text = "ลงทะเบียนแก้ไขผล" },
        new SelectListItem { Value = "2", Text = "ครูมอบหมายงาน" },
         new SelectListItem { Value = "1,2", Text = "ลงทะเบียนแก้ไขผลและครูมอบหมายงาน" },
        new SelectListItem { Value = "3", Text = "ส่งผล" },
        new SelectListItem { Value = "4", Text = "อนุมัติผล" }
    };

            // กำหนดค่าห้องที่เลือกปัจจุบัน
            ViewBag.currentTypestatus = status;

            ViewBag.levelDataC = new SelectList(_context.category.Where(x => x.categoryId != 1).ToList(), "categoryId", "categoryName");
            ViewBag.currentTypeC = c_id;
            ViewData["c_id"] = c_id;

            ViewBag.levelDataT = new SelectList(gennametescher(HttpContext.Session.GetString("s_code"), c_id), "s_code", "name"); ;
            ViewBag.currentTypeT = t_id;
            ViewData["t_id"] = t_id;


            ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
            ViewBag.currentTypelevel = level;
            ViewData["s_floor"] = level;


            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
            ViewBag.currentTyperoom = Convert.ToInt32(room);
            ViewData["room_id"] = Convert.ToInt32(room);

            if (cb1 == "1")
            {
                ViewBag.cb1 = true;
                var sa = await _context.studentsfall.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.status == "2").Include(x => x.Student).ToListAsync();
                return View(sa.OrderBy(x => x.s_code));
            }
            else
            {
                ViewBag.cb1 = false;
            }
            var sqldata = await _context.studentsfall.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.status != "0")
                .Include(x => x.Teacher)
                .ThenInclude(x => x.title)
                .Include(x => x.Student)
                .Where(x => x.Student.studentcol == HttpContext.Session.GetString("s_code"))
                .ToListAsync();

            // var sqlstu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code")).ToListAsync();
            ViewBag.students = sqldata.ToList();
            ViewBag.titledata = await _context.title.ToListAsync();
            if (c_id != null)
            {
                sqldata = sqldata.Where(x => x.Teacher.categoryId == c_id).ToList();
            }
            if (t_id != null)
            {
                sqldata = sqldata.Where(x => x.u_code == t_id).ToList();
            }
            if (level != null)
            {
                sqldata = sqldata.Where(x => x.s_floor == level).ToList();
                // sqlstu = sqlstu.Where(x => x.s_floor == level).ToList();
            }
            if (room != 0)
            {
                sqldata = sqldata.Where(x => x.room_id == room).ToList();
                // sqlstu = sqlstu.Where(x => x.room_id == room).ToList();
            }
            if (status != null)
            {
                List<string> m_idList = status.Split(',').ToList();
                sqldata = sqldata.Where(x => m_idList.Contains(x.status)).ToList();
            }


            //    sqldata.OrderBy(x => x.s_floor).ToList();
            var data = sqldata
        .GroupBy(x => x.Student.s_code) // กลุ่มตามรหัสนักเรียน
     .Select(x => new
     {
         Id = x.FirstOrDefault().id,
         StudentId = x.FirstOrDefault().Student.s_code,
         /* Prefix = x.FirstOrDefault().Student.titleId, // คำนำหน้า
          FirstName = x.FirstOrDefault().Student.s_fname,
          LastName = x.FirstOrDefault().Student.s_lname,
          Grade = x.FirstOrDefault().grade,
          Score = x.FirstOrDefault().score,
          level = x.FirstOrDefault().s_floor,
          Room = x.FirstOrDefault().Student.room_id,
          SubjectCode = x.FirstOrDefault().c_code, // รหัสวิชา
          SubjectName = x.FirstOrDefault().c_name, // ชื่อวิชา
          TeacherName = x.FirstOrDefault().Teacher.title.titleName + " " + x.FirstOrDefault().Teacher.fname + " " + x.FirstOrDefault().Teacher.lname, // ครูผู้สอน
         */
         Count = x.Count(), // ผล
         SubjectCount = x.Select(g => g.c_code).Distinct().Count(),
         Status = x.FirstOrDefault().status // สถานะ
     })
     .OrderByDescending(x => x.SubjectCount) // เรียงจากจำนวนวิชามากไปน้อย
     .ToList();
            if (Sort == "DESC")
            {
                data = data.OrderByDescending(x => x.SubjectCount) // คำนวณค่ารวมของตัวเลขใน s_code
      .ToList();
            }
            else
            {
                data = data.OrderBy(x => x.SubjectCount).ToList();
            }


            ViewBag.StudentData = data;


            ViewBag.categories = await _context.category.Where(x => x.categoryId != 1 && x.categoryId != 11).ToListAsync();
            return View(sqldata);
        }
        public async Task<JsonResult> LoadAllStudents()
        {
            var data = await _context.studentsfall
    .Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.status != "3" && x.status != "4") // เงื่อนไขหลัก
    .Include(x => x.Teacher) // โหลดข้อมูลครู
        .ThenInclude(t => t.title) // โหลดข้อมูลคำนำหน้าชื่อของครู
    .Include(x => x.Student) // โหลดข้อมูลนักเรียน
    .Where(x => x.Student.studentcol == HttpContext.Session.GetString("s_code")) // เงื่อนไขเพิ่มเติม
    .GroupBy(sf => new { sf.Student.s_code, sf.Student.titleId, sf.Student.s_fname, sf.Student.s_lname }) // จัดกลุ่มตามนักเรียน
    .Select(g => new
    {
        s_code = g.Key.s_code, // รหัสนักเรียน
        titleId = g.Key.titleId, // คำนำหน้า
        s_fname = g.Key.s_fname, // ชื่อ
        s_lname = g.Key.s_lname, // นามสกุล
        ssCount = g.Count(), // จำนวนรายการซ้ำของนักเรียนในกลุ่มนี้
        sCourses = g.Select(s => new
        {
            ssc_code = s.c_code, // รหัสวิชา
            ssc_name = s.c_name, // ชื่อวิชา
            sTeacherName = s.Teacher.title.titleName + " " + s.Teacher.fname + " " + s.Teacher.lname, // รวมชื่อครู
            sgrade = s.grade // ผลการเรียน
        }).ToList()
    })
    .OrderByDescending(dr => dr.ssCount) // เรียงตามจำนวนนักเรียนที่ซ้ำ
    .ToListAsync();
            return Json(data);
        }
        [SessionCheck]

        [SessionCheck]
        [HttpPost]
        public IActionResult frmimportstudentsfall()
        {
            return View();
        }
        [SessionCheck]
        [DisableRequestSizeLimit]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> frmimportstudentsfall1(IFormFile formFile, CancellationToken cancellationToken, List<studentsfall> datastu)
        {
            int a = 0;
            int b = 0;
            int sum = 0;
            string msg = "";
            if (formFile == null)
            {
                return View();
            }
            var msgstu = new List<gennamestudentsfall>();
            var sqldata = await _context.studentsfall.Where(x => x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();
            var sqldatastu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").AsNoTracking().ToListAsync();
            var sqlT = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();
            //  ExcelPackage.LicenseContext = LicenseContext.Commercial;
            try
            {
                if (formFile.Length > 0)
                {
                    string wwwPath = this._env.WebRootPath;
                    string contentPath = this._env.ContentRootPath;
                    List<string> uploadedFiles = new List<string>();
                    var list = new List<student>();
                    if (!Path.GetExtension(formFile.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        Notify("ไฟล์ที่เลือกต้องเป็นนามสสกุล .xls หรือ .xlsx เท่านั้นกรุณาตรวจสอบ", notificationType: NotificationType.error);
                        return View(new student());
                    }

                    using (var stream = new MemoryStream())
                    {
                        await formFile.CopyToAsync(stream, cancellationToken);
                        using (var workbook = new XLWorkbook(stream))
                        {
                            var worksheet = workbook.Worksheet("Sheet1");
                            var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip header

                            await _context.Database.BeginTransactionAsync();

                            foreach (var row in rows)
                            {
                                var s_code = row.Cell(8).GetString().Trim();
                                var c_code = row.Cell(2).GetString().Trim();
                                var sqlstuff = sqldata.FirstOrDefault(x => x.s_code == s_code && x.c_code == c_code);
                                var u_id = "";
                                int scrose = 0;

                                try
                                {
                                    var scoreValue = row.Cell(17).GetString().Trim();
                                    if (!string.IsNullOrEmpty(scoreValue))
                                    {
                                        scrose = Convert.ToInt32(scoreValue);
                                    }
                                }
                                catch { scrose = 0; }

                                var sqlstu = sqldata.FirstOrDefault(x => x.s_code == s_code);
                                if (sqlstu != null)
                                {
                                    if (sqlstuff == null)
                                    {
                                        try
                                        {
                                            var name = row.Cell(7).GetString().Substring(2);
                                            var u_code = sqlT.FirstOrDefault(x => x.Fullname == name);
                                            string status = "";
                                            if (u_code != null)
                                            {
                                                u_id = u_code.idref;
                                                status = "1";
                                            }
                                            else
                                            {
                                                var dataerror = new gennamestudentsfall()
                                                {
                                                    s_code = s_code,
                                                    name = sqlstu.Student.titleId + " " + sqlstu.Student.s_fname + " " + sqlstu.Student.s_lname,
                                                    mdg = "ไม่สามารถเพิ่มข้อมูลได้เนื่องจากไม่พบข้อมูลครูในระบบ กรุณาตรวจสอบ"
                                                };
                                                msgstu.Add(dataerror);
                                                b += 1;
                                                status = "2";
                                                u_id = "";
                                            }

                                            string[] strroom = row.Cell(6).GetString().Trim().Split("/");
                                            var data = new studentsfall()
                                            {
                                                ss_code = HttpContext.Session.GetString("s_code"),
                                                s_code = s_code,
                                                year = row.Cell(11).GetString().Trim(),
                                                term = int.Parse(row.Cell(12).GetString().Trim()),
                                                s_floor = strroom[0],
                                                room_id = int.Parse(strroom[1]),
                                                c_code = row.Cell(2).GetString().Trim(),
                                                c_name = row.Cell(3).GetString(),
                                                u_code = u_id,
                                                score = scrose,
                                                grade = row.Cell(24).GetString().Trim(),
                                                status = status,
                                                text = "",
                                                u_update = HttpContext.Session.GetInt32("u_code"),
                                                lastupdate = DateTime.Now
                                            };

                                            datastu.Add(data);
                                            a += 1;

                                        }
                                        catch (Exception ex)
                                        {
                                            var dataerror = new gennamestudentsfall()
                                            {
                                                s_code = s_code,
                                                name = sqlstu.Student.titleId + " " + sqlstu.Student.s_fname + " " + sqlstu.Student.s_lname,
                                                mdg = "ไม่สามารถเพิ่มข้อมูลได้ในรายวิชา " + c_code + " ชื่อวิชา " + row.Cell(3).GetString() + " กรุณาตรวจสอบ"
                                            };
                                            msgstu.Add(dataerror);
                                            b += 1;
                                        }
                                    }
                                }
                                else
                                {
                                    var dataerror = new gennamestudentsfall()
                                    {
                                        s_code = s_code,
                                        name = row.Cell(9).GetString(),
                                        mdg = "ไม่พบข้อมูลนักเรียนคนนี้ในระบบ"
                                    };
                                    msgstu.Add(dataerror);
                                    b += 1;
                                }
                            }

                            await _context.Set<studentsfall>().AddRangeAsync(datastu);
                            await _context.SaveChangesAsync();
                            await _context.Database.CommitTransactionAsync();
                        }
                    }
                    Notify("บันทึกข้อมูลเรียบร้อย จำนวน " + a + " คน", notificationType: NotificationType.success);
                    if (b > 0)
                    {
                        foreach (var dr in msgstu)
                        {
                            msg += " รหัสนักเรียน" + dr.s_code;
                            msg += " " + dr.name;
                            msg += " " + " ปัญหา : " + dr.mdg + " ";
                        }
                        Notify("รายชื่อนักเรียนที่ไม่สามารถบันทึกข้อมูลกรุณาตรวจสอบ จำนวน " + b + " คน " + msg, notificationType: NotificationType.warning);
                    }

                    await _LineAlert.lineNotify(HttpContext.Session.GetString("Fullname") + " มีการลงทะเบียนนักเรียนที่ติด 0 ร จำนวน " + sum + " คน บันทึกสำเร็จ " + a + " คน ไม่สำเร็จ " + b + " คน", tokeline);
                    await _LineAlert.lineNotify(HttpContext.Session.GetString("Fullname") + " มีการลงทะเบียนนักเรียนที่ติด 0 ร จำนวน " + sum + " คน บันทึกสำเร็จ " + a + " คน ไม่สำเร็จ " + b + " คน", linecode);
                    return RedirectToAction("frmstudentsfall_list");
                }
            }
            catch (Exception ex)
            {
                await _context.Database.RollbackTransactionAsync();
                return new ObjectResult(ex.ToString()) { StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest) };
            }
            return View();
        }
        [HttpGet]
        public IActionResult DownloadFileStudentsfall()
        {
            // Since this is just and example, I am using a local file located inside wwwroot
            // Afterwards file is converted into a stream
            var path = Path.Combine(_env.WebRootPath, "Uploads/studentsfall.xlsx");
            var fs = new FileStream(path, FileMode.Open);

            // Return the file. A byte array can also be used instead of a stream
            return File(fs, "application/octet-stream", "studentsfall.xlsx");
        }
        [SessionCheck]
        public async Task<IActionResult> Deletestudentfall(int id, string text, decimal score, string grade, string status, string s_code)
        {
            if (status == "0")
            {
                text += " ลบข้อมูล";
            }
            await _context.studentsfall.Where(x => x.id == id)
                .ExecuteUpdateAsync(x => x.SetProperty(x => x.status, status)
                .SetProperty(x => x.text, text)
                .SetProperty(x => x.score, score)
                .SetProperty(x => x.grade, grade)
                .SetProperty(x => x.u_update, HttpContext.Session.GetInt32("u_code"))
                .SetProperty(x => x.lastupdate, DateTime.Now)
                );
            Notify("ลบข้อมูลเรียบร้อย", notificationType: NotificationType.success);
            var stu = await _context.student.Where(x => x.s_code == s_code && x.studentcol == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();
            var name = stu.titleId + "" + stu.s_fname + " " + stu.s_lname + " " + stu.s_floor + "/" + stu.room_id + " ";
            await _LineAlert.lineNotify(HttpContext.Session.GetString("Fullname") + " ได้ทำการ อัพเดทสถานะ" + name + text, tokeline);
            await _LineAlert.lineNotify(HttpContext.Session.GetString("Fullname") + " ได้ทำการ อัพเดทสถานะ" + name + text, linecode);
            return RedirectToAction("frmstudentsfall_list");
        }
        [SessionCheck]
        public async Task<IActionResult> frmstudentsfall_edit(int id)
        {
            ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
            var sql = await _context.studentsfall.FindAsync(id);
            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), sql.s_floor), "name", "name");


            ViewBag.currentTypelevel = sql.s_floor;
            ViewData["s_floor"] = sql.s_floor;
            ViewBag.currentTyperoom = Convert.ToInt32(sql.room_id);
            ViewData["room_id"] = Convert.ToInt32(sql.room_id);
            ViewBag.stuData = new SelectList(gennamestudents(HttpContext.Session.GetString("s_code"), sql.s_floor, sql.room_id), "s_code", "name");
            ViewBag.currentTypestu = sql.s_code;
            ViewBag.tescherData = new SelectList(gennametescher(HttpContext.Session.GetString("s_code"), ""), "s_code", "name");
            ViewBag.currentTypetescher = sql.u_code;



            ViewBag.ApprovalStatus = new List<SelectListItem>
    {
        new SelectListItem { Value = "4", Text = "อนุมัติ" },
        new SelectListItem { Value = "5", Text = "ไม่อนุมัติ" }
    };

            ViewBag.currentTypeApprovalStatus = "4"; // กำหนดค่าเริ่มต้นให้ "อนุมัติ"



            return View(sql);
        }
        ///ตามกลุ่มสาระ
        public ActionResult GetteacherC(string c_id)
        {
            // List<Account> data = _context..Where(s => s.categoryId == id && s.s_code == HttpContext.Session.GetString("s_code")).OrderBy(x => x.id).ToList();
            ViewBag.data = new SelectList(gennametescher(HttpContext.Session.GetString("s_code"), c_id), "s_code", "name");
            return PartialView("optionpartial");
        }
        public List<gennamestudentsfall> gennamestudents(string ss_code, string s_floor, int room)
        {
            var sql = _context.student.Where(z => z.s_floor == s_floor && z.room_id == room && z.studentcol == ss_code).ToList();


            var data = new List<gennamestudentsfall>();

            foreach (var dr in sql)
            {
                var d = new gennamestudentsfall()
                {
                    s_code = dr.s_code,
                    name = dr.s_code + " " + dr.titleId + "" + dr.s_fname + " " + dr.s_lname
                };
                data.Add(d);
            }

            return data;
        }
        public List<gennamestudentsfall> gennametescher(string ss_code, string c_id)
        {
            var sql = _context.teacher.Where(z => z.s_code == ss_code).Include(x => x.title).ToList();
            if (c_id != "")
            {
                sql = sql.Where(x => x.categoryId == c_id).ToList();
            }

            var data = new List<gennamestudentsfall>();

            foreach (var dr in sql)
            {
                var d = new gennamestudentsfall()
                {
                    s_code = dr.t_Code,
                    name = dr.title.titleName + "" + dr.fname + " " + dr.lname
                };
                data.Add(d);
            }

            return data;
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> frmstudentsfall_edit([Bind("id,s_floor,room_id,s_code,c_code,c_name,u_code,score,grade,text,status")] studentsfall data)
        {
            if (!ModelState.IsValid)
            {
                try
                {

                    if (data.id == 0)
                    {

                    }
                    else
                    {
                        if (data.u_code != "")
                        {
                            if (data.status == "2")
                            {
                                data.status = "1";
                            }
                        }
                        await _context.studentsfall.Where(x => x.id == data.id)
                             .ExecuteUpdateAsync(x => x.SetProperty(x => x.s_floor, data.s_floor)
                             .SetProperty(x => x.room_id, data.room_id)
                             .SetProperty(x => x.s_code, data.s_code)
                             .SetProperty(x => x.c_code, data.c_code)
                             .SetProperty(x => x.c_name, data.c_name)
                             .SetProperty(x => x.u_code, data.u_code)
                             .SetProperty(x => x.score, data.score)
                             .SetProperty(x => x.grade, data.grade)
                             .SetProperty(x => x.text, data.text)
                             .SetProperty(x => x.status, data.status)
                             .SetProperty(x => x.u_update, HttpContext.Session.GetInt32("u_code"))
                             .SetProperty(x => x.lastupdate, DateTime.Now)
                             );
                    }
                }
                catch { }
            }
            if (data.status == "4" || data.status == "5")
            {
                var stu = await _context.student.Where(x => x.s_code == data.s_code && x.studentcol == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();
                var acc = await _context.account.Where(x => x.idref == data.u_code && x.s_code == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();
                var name = stu.titleId + "" + stu.s_fname + " " + stu.s_lname + " " + stu.s_floor + "/" + stu.room_id + " ";

                var msg = HttpContext.Session.GetString("Fullname") + " ได้ทำการ ";

                if (data.status == "4")
                {
                    msg += " อนุมัติผล ";
                }
                else if (data.status == "2")
                {
                    msg += " ไม่อนุมัติผล ";
                }
                msg += " ของ " + name + " รหัสวิชา:" + data.c_code + " ชื่อวิชา" + data.c_name + " ครูผู้สอน " + acc.Fullname;

                await _LineAlert.lineNotify(msg, tokeline);
                await _LineAlert.lineNotify(msg, linecode);
            }

            Notify("บันข้อมูลเรียบร้อย", notificationType: NotificationType.success);
            return RedirectToAction("frmstudentsfall_list");
        }
        [SessionCheck]
        public async Task<IActionResult> frmstudentsfalltescher_list()
        {
            var data = await _context.studentsfall.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.u_code == HttpContext.Session.GetString("t_code")).Include(x => x.Teacher).Include(x => x.Student).Where(x => x.Student.studentcol == HttpContext.Session.GetString("s_code")).ToListAsync();

            return View(data.OrderBy(x => x.s_code));
        }
        [SessionCheck]
        public async Task<IActionResult> frmstudentsfalltescher_edit(int id)
        {
            var sql = await _context.studentsfall.Include(x => x.Student).Include(x => x.Teacher).Where(x => x.id == id).Where(x => x.Student.studentcol == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();
            if (sql.grade == "มผ")
            {
                List<SelectListItem> statusList = new List<SelectListItem>()
    {
        new SelectListItem { Text = "ผ่าน", Value = "ผ" }
    };

                // ส่งไปที่ View โดยใช้ ViewBag
                ViewBag.newgradeOptions = statusList;
            }
            else if (sql.grade == "0" || sql.grade == "มส")
            {
                List<SelectListItem> statusList = new List<SelectListItem>()
    {
        new SelectListItem { Text = "1", Value = "1" }
    };

                // ส่งไปที่ View โดยใช้ ViewBag
                ViewBag.newgradeOptions = statusList;
            }
            else if (sql.grade == "ร")
            {
                List<SelectListItem> statusList = new List<SelectListItem>()
    {
        new SelectListItem { Text = "0", Value = "0" },
        new SelectListItem { Text = "1", Value = "1" },
        new SelectListItem { Text = "1.5", Value = "1.5" },
        new SelectListItem { Text = "2", Value = "2" },
        new SelectListItem { Text = "2.5", Value = "2.5" },
        new SelectListItem { Text = "3", Value = "3" },
        new SelectListItem { Text = "3.5", Value = "3.5" },
        new SelectListItem { Text = "4", Value = "4" }
    };

                // ส่งไปที่ View โดยใช้ ViewBag
                ViewBag.newgradeOptions = statusList;
            }
            return View(sql);
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> frmstudentsfalltescher_edit([Bind("id,s_code,score,grade,newgrade,text,status")] studentsfall data)
        {
            if (!ModelState.IsValid)
            {
                if (data.id != 0)
                {
                    /*if (data.status == "3")
                    {
                        if (data.newgrade == ""||data.newgrade==null)
                        {
                            Notify("กรุณาใส่เกรดใหม่ที่ได้จากการแก้ไขก่อน", notificationType: NotificationType.warning);
                            return View(data);
                        }
                    }*/
                    await _context.studentsfall.Where(x => x.id == data.id)
                        .ExecuteUpdateAsync(x => x.SetProperty(x => x.score, data.score)
                        .SetProperty(x => x.grade, data.grade)
                        .SetProperty(x => x.newgrade, data.newgrade)
                        .SetProperty(x => x.text, data.text)
                        .SetProperty(x => x.status, data.status)
                        .SetProperty(x => x.u_update, HttpContext.Session.GetInt32("u_code"))
                        .SetProperty(x => x.lastupdate, DateTime.Now)
                        );
                }
            }
            if (data.status == "3" || data.status == "4")
            {
                var stu = await _context.student.Where(x => x.s_code == data.s_code && x.studentcol == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();
                var datas = await _context.studentsfall.Where(x => x.id == data.id).FirstOrDefaultAsync();
                var name = stu.titleId + "" + stu.s_fname + " " + stu.s_lname + " " + stu.s_floor + "/" + stu.room_id + " รหัสวิชา:" + datas.c_code + " ชื่อวิชา " + datas.c_name;
                await _LineAlert.lineNotify(HttpContext.Session.GetString("Fullname") + " ได้ทำการ อัพเดทสถานะ" + name + " ได้ทำการแก้ไขผลจาก " + data.grade + " เป็น " + data.newgrade, tokeline);
                await _LineAlert.lineNotify(HttpContext.Session.GetString("Fullname") + " ได้ทำการ อัพเดทสถานะ" + name + " ได้ทำการแก้ไขผลจาก " + data.grade + " เป็น " + data.newgrade, linecode);
                //  await _LineAlert.lineNotify(HttpContext.Session.GetString("Fullname") + " ได้ทำการ อัพเดทสถานะ" + name + data.text, linecode);
            }
            Notify("บันข้อมูลเรียบร้อย", notificationType: NotificationType.success);
            return RedirectToAction("frmstudentsfalltescher_list");
        }
        [HttpPost]
        public async Task<IActionResult> GetPartialViewcategory(string categoryId)
        {
            //get data
            ViewBag.studentsfall = await _context.studentsfall.Where(x => x.Teacher.categoryId == categoryId && x.ss_code == HttpContext.Session.GetString("s_code")).Include(x => x.Teacher).AsNoTracking().ToListAsync();
            var model = await _context.teacher.Where(x => x.categoryId == categoryId && x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.title).ToListAsync();
            return PartialView("_PopViewcategory", model);
        }
        [HttpGet]
        public IActionResult frmsummarynamechecking()
        {

            ViewBag.levelData = new SelectList(_context.category.Where(x => x.categoryId != 1).ToList(), "categoryId", "categoryName");
            ViewBag.currentTypelevel = "";
            ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            ViewBag.datepickerend = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

            return View();
        }

        public async Task<IActionResult> frmstudentsgroup(string level, int room, int group)
        {
            ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.id == 0).ToList(), "level_id", "name");
            ViewBag.currentTypelevel = level;
            ViewData["s_floor"] = level;


            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
            ViewBag.currentTyperoom = Convert.ToInt32(room);
            ViewData["room_id"] = Convert.ToInt32(room);

            ViewBag.groupData = new SelectList(_context.groups.Where(x => x.Grade == HttpContext.Session.GetString("s_code")).ToList(), "GroupID", "GroupName");
            ViewBag.currentTypegroup = group;
            ViewData["group"] = group;

            return View();
        }
        public ActionResult Getlevel()
        {
            List<level> level = _context.level.Where(s => s.s_code == HttpContext.Session.GetString("s_code")).OrderBy(x => x.id).ToList();
            ViewBag.level = new SelectList(level, "level_id", "name");
            return PartialView("groupoptionpartial");
        }
        [HttpPost]
        public JsonResult GetStudents(string level_id, int room_id)
        {
            // ดึงข้อมูลนักเรียนตามสายชั้นและห้องที่เลือก
            var students = _context.student
                .Where(s => s.s_floor == level_id && s.room_id == room_id && s.studentcol == HttpContext.Session.GetString("s_code") && s.s_staus == "1")
                .Select(s => new
                {
                    Id = s.s_code,
                    Name = s.titleId + "" + s.s_fname + " " + s.s_lname + " " + s.s_floor + "/" + s.room_id
                })
                .ToList();
            return Json(students, new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            // return Json(students);
        }
        [HttpPost]
        public IActionResult GetAvailableStudents(string level_id, int room_id, int groupId)
        {
            // ดึงข้อมูลนักเรียนที่ยังไม่ได้อยู่ใน StudentGroup
            var students = _context.student
                .Where(s => s.s_floor == level_id
                            && s.room_id == room_id
                            && s.studentcol == HttpContext.Session.GetString("s_code")
                            && s.s_staus == "1" &&
                           (!_context.studentgrades.Any() || // If no grades exist, skip this check
        !_context.studentgrades.Any(sg =>
            EF.Functions.Collate(sg.StudentID, "utf8mb4_general_ci") == EF.Functions.Collate(s.s_code, "utf8mb4_general_ci") &&
            sg.GroupID == groupId
        ))
    )
    .Select(s => new
    {
        Id = s.s_code,
        Name = s.titleId + "" + s.s_fname + " " + s.s_lname + " " + s.s_floor + "/" + s.room_id
    })
    .ToList();

            // ส่งข้อมูลกลับในรูปแบบ JSON
            return Json(students, new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
        }
        [HttpGet]
        public IActionResult GetSelectedStudents(int groupId)
        {
            var students = _context.studentgroup
                .Where(sg => sg.GroupID == groupId && sg.ss_code == HttpContext.Session.GetString("s_code") && sg.term == HttpContext.Session.GetInt32("term") && sg.Student.studentcol == HttpContext.Session.GetString("s_code"))
                .Select(sg => new
                {
                    Id = sg.StudentID,
                    Name = sg.Student.titleId + "" + sg.Student.s_fname + " " + sg.Student.s_lname + " " + sg.Student.s_floor + "/" + sg.Student.room_id
                })
                .ToList();

            return Json(students, new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
        }
        [HttpPost]
        public async Task<IActionResult> SaveSelectedStudents([FromBody] List<SelectedStudentModel> students)
        {
            if (students == null || !students.Any())
            {
                return BadRequest(new { message = "ไม่มีข้อมูลสำหรับบันทึก" });
            }

            try
            {
                foreach (var student in students)
                {
                    // ตรวจสอบว่ามีข้อมูลนี้อยู่แล้วในฐานข้อมูลหรือไม่
                    var existingRecord = await _context.LowAttendanceStudent
                        .FirstOrDefaultAsync(l => l.StudentCode == student.StudentId &&
                                                  l.SubjectCode == student.SubjectCode &&
                                                  l.TeacherCode == student.TeacherCode &&
                                                  l.SsCode == HttpContext.Session.GetString("s_code") &&
                                                  l.AcademicYear == HttpContext.Session.GetString("year") &&
                                                  l.Term == (int)HttpContext.Session.GetInt32("term")
                                                  );
                    if (existingRecord != null)
                    {
                        if (existingRecord.Status == "0")
                        {
                            await _context.LowAttendanceStudent.Where(x => x.Id == existingRecord.Id)
                                .ExecuteUpdateAsync(x => x.SetProperty(x => x.Status, "1"));
                        }
                        // ถ้ามีอยู่แล้วให้ข้ามการบันทึก
                        continue;
                    }

                    // ดึงข้อมูลเพิ่มเติมจากตารางที่เกี่ยวข้อง
                    var course = await _context.course
                        .Where(c => c.c_code == student.SubjectCode && c.s_code == HttpContext.Session.GetString("s_code") && c.year == HttpContext.Session.GetString("year") && c.term == HttpContext.Session.GetInt32("term"))
                        .Select(c => new
                        {
                            c.c_code,
                            c.c_name
                        })
                        .FirstOrDefaultAsync();

                    var studentInfo = await _context.student
                        .Where(s => s.s_code == student.StudentId && s.studentcol == HttpContext.Session.GetString("s_code") && s.s_staus == "1")
                        .Select(s => new
                        {
                            s.titleId,
                            s.s_fname,
                            s.s_lname,
                            s.s_floor,
                            s.room_id
                        })
                        .FirstOrDefaultAsync();

                    var teacher = await _context.account
                        .Where(a => a.id == Convert.ToInt64(student.TeacherCode))
                        .Select(a => new
                        {
                            a.Fullname
                        })
                        .FirstOrDefaultAsync();
                    if (studentInfo != null && teacher != null && course != null)
                    {
                        var record = new LowAttendanceStudent
                        {
                            SsCode = HttpContext.Session.GetString("s_code"),  // รหัสโรงเรียน
                            AcademicYear = HttpContext.Session.GetString("year"),  // ปีการศึกษา
                            Term = (int)HttpContext.Session.GetInt32("term"),       // เทอม
                            StudentCode = student.StudentId,                       // รหัสนักเรียน
                            SubjectCode = student.SubjectCode,                     // รหัสวิชา
                            SubjectName = course.c_name,
                            TeacherCode = student.TeacherCode,                     // รหัสครูผู้สอน
                            TeacherName = teacher.Fullname,
                            Title = studentInfo.titleId,  // ชื่อ-สกุลนักเรียน
                            FirstName = studentInfo.s_fname,
                            LastName = studentInfo.s_lname,
                            s_floor = studentInfo.s_floor,
                            room_id = studentInfo.room_id,
                            TotalCheckTime = student.TotalCheckTime,
                            TotalAttended = student.TotalAttended,
                            AttendancePercent = student.AttendancePercent,
                            Status = "1",
                            note = "",
                            lastupdate = DateTime.Now

                        };

                        // เพิ่มข้อมูลลงในฐานข้อมูล
                        _context.LowAttendanceStudent.Add(record);
                    }
                }

                await _context.SaveChangesAsync();
                return Ok(new { message = "บันทึกข้อมูลสำเร็จ" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดในการบันทึกข้อมูล", error = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> CancelStudentRecord([FromBody] CancelStudentModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.StudentId) || string.IsNullOrEmpty(model.SubjectId))
            {
                return BadRequest(new { message = "ข้อมูลไม่ครบถ้วน" });
            }

            try
            {
                // ดึงข้อมูลที่ต้องการแก้ไข
                var record = await _context.LowAttendanceStudent.FirstOrDefaultAsync(l =>
                    l.StudentCode == model.StudentId &&
                    l.SubjectCode == model.SubjectId &&
                    l.SsCode == HttpContext.Session.GetString("s_code") &&
                    l.AcademicYear == HttpContext.Session.GetString("year") &&
                    l.Term == (int)HttpContext.Session.GetInt32("term"));

                if (record == null)
                {
                    return NotFound(new { message = "ไม่พบข้อมูลที่ต้องการยกเลิก" });
                }

                // ยกเลิก (ลบหรือเปลี่ยนสถานะ)
                record.Status = "0"; // เปลี่ยนสถานะเป็น Inactive (หรือใช้ _context.Remove(record) เพื่อลบ)
                await _context.SaveChangesAsync();

                return Ok(new { message = "ยกเลิกข้อมูลสำเร็จ" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดในการยกเลิกข้อมูล", error = ex.Message });
            }
        }
        public async Task<IActionResult> frmLowAttendanceStudent(string level, int room, string status)
        {

            ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
            ViewBag.currentTypelevel = level;
            ViewData["s_floor"] = level;


            ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
            ViewBag.currentTyperoom = Convert.ToInt32(room);
            ViewData["room_id"] = Convert.ToInt32(room);
            ViewBag.statusData = new List<SelectListItem>
    {
        new SelectListItem { Text = "รอดำเนินการ", Value = "1" },
        new SelectListItem { Text = "ดำเนินการแล้ว", Value = "2" }
    };

            // กำหนดสถานะปัจจุบัน (ตัวอย่าง: แสดงค่า "รอดำเนินการ" เป็นค่าเริ่มต้น)
            ViewBag.currentTypestatus = 0; // หรือเปลี่ยนค่าตามต้องการ
            var data = _context.LowAttendanceStudent.Where(x => x.Status != "0" && x.SsCode == HttpContext.Session.GetString("s_code")).AsQueryable();
            if (level != null)
            {
                data = data.Where(x => x.s_floor == level);
            }
            if (room != 0)
            {
                data = data.Where(x => x.room_id == room);
            }
            if (status != null)
            {
                data = data.Where(x => x.Status == status);
            }
            var dataquly = await data.OrderBy(x => x.SsCode).ToListAsync();
            return View(dataquly);
        }

        [HttpGet]
        public async Task<IActionResult> GetLowAttendanceStudents()
        {
            int updatedCount = 0;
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
                        .Where(g => g.MatchedCount < g.TotalCount * 0.8M) // กรองเฉพาะคนที่ไม่ถึง 80%
                        .ToList();
                    if (studentsBelowThreshold.Count > 0)
                    {
                        // ดึงข้อมูลนักเรียนที่มีเวลาเรียนไม่ถึง 80% ทั้งหมดที่มีอยู่ในฐานข้อมูล
                        var existingRecords = await _context.LowAttendanceStudent
                            .Where(s => s.SsCode == HttpContext.Session.GetString("s_code") &&
                                        s.AcademicYear == HttpContext.Session.GetString("year") &&
                                        s.Term == HttpContext.Session.GetInt32("term") &&
                                        s.SubjectCode == drr.subject_id)
                            .ToListAsync();
                        // เตรียมรายการสำหรับบันทึกหรืออัปเดต
                        List<LowAttendanceStudent> newOrUpdatedStudents = new List<LowAttendanceStudent>();

                        int index = 1;
                        foreach (var student in studentsBelowThreshold)
                        {
                            var studentInfo = sqlstu.FirstOrDefault(s => s.s_code == student.StudentId);
                            if (studentInfo == null) continue; // ถ้าไม่เจอข้อมูลนักเรียน ข้ามไป

                            // ตรวจสอบว่ามีนักเรียนคนนี้อยู่ในฐานข้อมูลแล้วหรือยัง
                            var existingRecord = existingRecords.FirstOrDefault(s => s.StudentCode == studentInfo.s_code);

                            if (existingRecord != null)
                            {
                                // ถ้าพบข้อมูลเดิมและ Status เป็น "1" ให้ทำการอัปเดตค่าต่างๆ
                                if (existingRecord.Status == "1")
                                {
                                    existingRecord.TotalCheckTime = student.TotalCount;
                                    existingRecord.TotalAttended = student.MatchedCount;
                                    existingRecord.AttendancePercent = (student.MatchedCount * 100) / student.TotalCount;
                                    existingRecord.lastupdate = DateTime.Now;
                                }
                            }
                            else
                            {
                                // ถ้าไม่มีข้อมูล ให้เพิ่มข้อมูลใหม่
                                var newStudentRecord = new LowAttendanceStudent()
                                {
                                    SsCode = HttpContext.Session.GetString("s_code"),
                                    AcademicYear = HttpContext.Session.GetString("year"),
                                    Term = HttpContext.Session.GetInt32("term"),
                                    SubjectCode = drr.subject_id,
                                    SubjectName = drr.subject_name,
                                    TeacherCode = sqlacc.id.ToString(),
                                    TeacherName = sqlacc.Fullname,
                                    StudentCode = studentInfo.s_code,
                                    Title = studentInfo.titleId,
                                    FirstName = studentInfo.s_fname,
                                    LastName = studentInfo.s_lname,
                                    s_floor = studentInfo.s_floor,
                                    room_id = studentInfo.room_id,
                                    TotalCheckTime = student.TotalCount,
                                    TotalAttended = student.MatchedCount,
                                    AttendancePercent = (student.MatchedCount * 100) / student.TotalCount,
                                    note = "",
                                    Status = "1",
                                    lastupdate = DateTime.Now
                                };

                                newOrUpdatedStudents.Add(newStudentRecord);
                            }
                        }
                        // บันทึกการเปลี่ยนแปลงลงในฐานข้อมูล
                        await _context.LowAttendanceStudent.AddRangeAsync(newOrUpdatedStudents); // เพิ่มข้อมูลใหม่
                        updatedCount = await _context.SaveChangesAsync(); // บันทึกทุกการเปลี่ยนแปลงที่เกิดขึ้น
                    }
                }
            }

            return Json(updatedCount);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string details)
        {
            var record = await _context.LowAttendanceStudent.FindAsync(id);
            if (record != null)
            {
                record.Status = "2"; // เปลี่ยนเป็น "ดำเนินการแล้ว"
                record.note = details;
                record.lastupdate = DateTime.Now;

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
        public async Task<IActionResult> CalculateFinalGrades(int groupId)
        {
            var group = await _context.groups.FirstOrDefaultAsync(g => g.GroupID == groupId);
            if (group == null)
            {
                return NotFound();
            }

            var studentsInGroup = await _context.studentgroup
                .Include(sg => sg.Student)
                .Where(sg => sg.GroupID == groupId)
                .ToListAsync();
            ViewBag.subject_id = group.subject_id;
            ViewBag.subject_name = group.GroupName;
            ViewBag.s_floor = group.subject_id;
            ViewBag.room_id = group.GroupID;
            //ViewBag.term = group.;

            var studentGrades = new List<StudentFinalGradeViewModel>();

            foreach (var studentGroup in studentsInGroup)
            {
                // ดึงคะแนนทั้งหมดของนักเรียนแต่ละคนในกลุ่ม
                var grades = await _context.studentgrades
                    .Where(sg => sg.StudentID == studentGroup.StudentID && sg.GroupID == groupId)
                    .ToListAsync();

                string finalGrade = "";
                int totalScore = grades.Sum(g => g.Score);

                // Logic การคำนวณตามประเภทของวิชา
                if (group.SubjectType == "Activity")
                {
                    // สำหรับกิจกรรม: ตัดสินผลเป็น "ผ่าน" หรือ "ไม่ผ่าน"
                    // เกณฑ์: คะแนนรวมต้องมากกว่า 50
                    finalGrade = totalScore >= 50 ? "ผ่าน" : "ไม่ผ่าน";
                }
                else // 'Academic' (วิชาการ)
                {
                    // สำหรับวิชาการ: ตัดสินผลเป็นเกรด A, B, C, D, F
                    if (totalScore >= 80) finalGrade = "A";
                    else if (totalScore >= 70) finalGrade = "B";
                    else if (totalScore >= 60) finalGrade = "C";
                    else if (totalScore >= 50) finalGrade = "D";
                    else finalGrade = "F";
                }

                studentGrades.Add(new StudentFinalGradeViewModel
                {
                    StudentID = studentGroup.StudentID,
                    StudentName = studentGroup.Student.titleId + "" + studentGroup.Student.s_fname + " " + studentGroup.Student.s_lname + " " + studentGroup.Student.s_floor + "/" + studentGroup.Student.room_id,
                    TotalScore = totalScore, // เพิ่มคะแนนรวมเพื่อแสดงผล
                    FinalGrade = finalGrade
                });
            }

            ViewBag.GroupName = group.GroupName;
            return View(studentGrades.OrderByDescending(s => s.TotalScore));
        }
        public async Task<IActionResult> EnterScores(int groupId)
        {
            var studentsInGroup = await _context.studentgroup
                .Where(sg => sg.GroupID == groupId)
                .Include(sg => sg.Student)
                .ToListAsync();

            var existingScores = await _context.studentgrades
                .Where(g => g.GroupID == groupId)
                .ToListAsync();

            var viewModel = new EnterScoresViewModel
            {
                GroupID = groupId,
                GroupName = _context.groups.FirstOrDefault(g => g.GroupID == groupId)?.GroupName,
                Students = studentsInGroup.Select(sg => new StudentScoreEntry
                {
                    StudentID = sg.StudentID,
                    StudentName = $"{sg.Student.titleId}{sg.Student.s_fname} {sg.Student.s_lname} {sg.Student.s_floor}/{sg.Student.room_id}",
                    Score = existingScores.FirstOrDefault(s => s.StudentID == sg.StudentID)?.Score
                }).ToList()
            };

            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> SaveScoreAuto(string studentId, int groupId, int score)
        {
            var group = await _context.groups.FirstOrDefaultAsync(g => g.GroupID == groupId);
            string subjectName = group?.GroupName; // หรือใช้ group.subject_id

            string calculatedGrade = "";
            if (group?.SubjectType == "Activity")
            {
                calculatedGrade = score >= 50 ? "ผ่าน" : "ไม่ผ่าน";
            }
            else
            {
                // สำหรับวิชาการ: คำนวณเกรดตามช่วงคะแนนที่คุณกำหนด
                if (score >= 80)
                {
                    calculatedGrade = "4";
                }
                else if (score >= 75)
                {
                    calculatedGrade = "3.5";
                }
                else if (score >= 70)
                {
                    calculatedGrade = "3";
                }
                else if (score >= 65)
                {
                    calculatedGrade = "2.5";
                }
                else if (score >= 60)
                {
                    calculatedGrade = "2";
                }
                else if (score >= 55)
                {
                    calculatedGrade = "1.5";
                }
                else if (score >= 50)
                {
                    calculatedGrade = "1";
                }
                else
                {
                    calculatedGrade = "0";
                }
            }
            // ตรวจสอบว่ามีข้อมูลคะแนนของนักเรียนคนนี้ในกลุ่มนี้อยู่แล้วหรือไม่
            var existingGrade = await _context.studentgrades
                .FirstOrDefaultAsync(sg => sg.StudentID == studentId && sg.GroupID == groupId);


            if (existingGrade != null)
            {
                // ถ้ามีอยู่แล้ว ให้อัปเดตคะแนน
                existingGrade.Score = score;
                existingGrade.Subject = subjectName;
                existingGrade.Grade = calculatedGrade;
            }
            else
            {
                // ถ้ายังไม่มี ให้สร้างข้อมูลใหม่
                var newGrade = new StudentGrades
                {
                    StudentID = studentId,
                    GroupID = groupId,
                    Score = score,
                    Subject = subjectName,
                    Grade = calculatedGrade
                };
                _context.studentgrades.Add(newGrade);
            }

            await _context.SaveChangesAsync();

            // ส่งข้อมูลตอบกลับไปให้ JavaScript
            return Json(new { success = true, message = "บันทึกคะแนนเรียบร้อย" });
        }
        public async Task<IActionResult> Dashboard()
        {
            // ดึงข้อมูลเกรดทั้งหมดจากตาราง StudentGrades พร้อม Include ข้อมูลนักเรียนและกลุ่ม
            var allGrades = await _context.studentgrades
                .Include(sg => sg.Student)
                .Include(sg => sg.Group)
                .ToListAsync();

            var viewModel = new AnalyticsDashboardViewModel
            {
                AllStudentGrades = allGrades.Select(g => new StudentFinalGradeViewModel
                {
                    StudentID = g.StudentID,
                    StudentName = $"{g.Student?.s_fname} {g.Student?.s_lname}",
                    level = g.Student?.s_floor,
                    room = g.Student?.room_id,
                    SubjectName = g.Subject,
                    TotalScore = g.Score,
                    FinalGrade = g.Grade
                }).ToList(),
                SubjectList = allGrades.Select(g => g.Subject).Distinct().ToList(),
                GradeList = allGrades.Select(g => g.Grade).Distinct().ToList()
            };

            return View(viewModel);
        }
        public async Task<IActionResult> ExportToPdf()
        {
            // 1. Fetch the data for the report
            var allGrades = await _context.studentgrades
                .Include(sg => sg.Student)
                .ToListAsync();

            // 2. Create the PDF Document
            PdfDocument document = new PdfDocument();

            // Set up the font (adjust the path to your font file)
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(System.IO.Path.Combine(path), FileMode.Open, FileAccess.Read);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 12, PdfFontStyle.Regular);
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);


            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;

            graphics.DrawString("รายงานสรุปผลการเรียน", BFont, PdfBrushes.Black, new PointF(220, 20));

            // 4. เตรียม DataTable สำหรับตาราง
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("รหัสนักเรียน");
            dataTable.Columns.Add("ชื่อนักเรียน");
            dataTable.Columns.Add("ชั้น");
            dataTable.Columns.Add("ห้อง");
            dataTable.Columns.Add("วิชา");
            dataTable.Columns.Add("คะแนนรวม");
            dataTable.Columns.Add("เกรด");

            foreach (var item in allGrades)
            {
                dataTable.Rows.Add(new object[] {
            item.StudentID,
            $"{item.Student.titleId}{item.Student?.s_fname} {item.Student?.s_lname}",
            item.Student?.s_floor,
            item.Student?.room_id,
            item.Subject,
            item.Score,
            item.Grade
        });
            }

            // 5. สร้างและวาดตาราง
            PdfLightTable table = new PdfLightTable();
            table.DataSource = dataTable;

            table.Style.HeaderStyle = new PdfCellStyle();
            table.Style.DefaultStyle.Font = tFont;
            table.Style.HeaderStyle.Font = BFont;
            table.Style.HeaderStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            table.Style.ShowHeader = true;

            table.Columns[0].Width = 70;  // รหัสนักเรียน
            table.Columns[1].Width = 150; // ชื่อนักเรียน (ปรับให้กว้างขึ้น)
            table.Columns[2].Width = 40;  // ชั้น
            table.Columns[3].Width = 40;  // ห้อง
            table.Columns[4].Width = 100; // วิชา
            table.Columns[5].Width = 50;  // คะแนนรวม
            table.Columns[6].Width = 50;  // เกรด


            table.Draw(page, new PointF(10, 60));

            // 6. Save the PDF to a MemoryStream
            MemoryStream stream = new MemoryStream();
            document.Save(stream);
            stream.Position = 0;

            // 7. Return the file
            string pdfName = $"สรุปผลการเรียน_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(stream, "application/pdf", pdfName);
        }
        public async Task<IActionResult> ExportToExcel()
        {
            // 1. Fetch the data to be exported
            var allGrades = await _context.studentgrades
                .Include(sg => sg.Student)
                .ToListAsync();

            // 2. Prepare the data for the report
            var gradesToExport = allGrades.Select(g => new
            {
                StudentID = g.StudentID,
                StudentName = $"{g.Student?.s_fname} {g.Student?.s_lname}",
                level = g.Student?.s_floor,
                room = g.Student?.room_id,
                SubjectName = g.Subject,
                TotalScore = g.Score, // Use ?? to handle null values gracefully
                FinalGrade = g.Grade
            }).ToList();

            // 3. Create the Excel file using ClosedXML
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("สรุปผลการเรียน");

                // 4. Set the header row
                worksheet.Cell(1, 1).Value = "รหัสนักเรียน";
                worksheet.Cell(1, 2).Value = "ชื่อนักเรียน";
                worksheet.Cell(1, 3).Value = "ชั้น";
                worksheet.Cell(1, 4).Value = "ห้อง";
                worksheet.Cell(1, 5).Value = "วิชา";
                worksheet.Cell(1, 6).Value = "คะแนนรวม";
                worksheet.Cell(1, 7).Value = "เกรด";

                // Style the header row
                var headerRow = worksheet.Range("A1:E1");
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

                // 5. Populate the data rows
                int row = 2;
                foreach (var item in gradesToExport)
                {
                    worksheet.Cell(row, 1).Value = item.StudentID;
                    worksheet.Cell(row, 2).Value = item.StudentName;
                    worksheet.Cell(row, 3).Value = item.level;
                    worksheet.Cell(row, 4).Value = item.room;
                    worksheet.Cell(row, 5).Value = item.SubjectName;
                    worksheet.Cell(row, 6).Value = item.TotalScore;
                    worksheet.Cell(row, 7).Value = item.FinalGrade;
                    row++;
                }

                // 6. Autofit columns for better readability
                worksheet.Columns().AdjustToContents();

                // 7. Save the workbook to a MemoryStream
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    // 8. Return the file
                    string excelName = $"สรุปผลการเรียน_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
                }
            }
        }
        public static string CalculateModeAttributeGrade(AttributeEvaluation eval)
        {
            // นำคะแนน 8 ข้อมาใส่ใน List
            List<int> scores = new List<int>
    {
        eval.Attr1_รักชาติ, eval.Attr2_ซื่อสัตย์, eval.Attr3_มีวินัย, eval.Attr4_ใฝ่เรียนรู้,
        eval.Attr5_อยู่อย่างพอเพียง, eval.Attr6_มุ่งมั่นทำงาน, eval.Attr7_รักความเป็นไทย, eval.Attr8_มีจิตสาธารณะ
    };

            // กรองเฉพาะคะแนนที่ถูกต้อง (1, 2, 3)
            scores = scores.Where(s => s >= 1 && s <= 3).ToList();

            if (!scores.Any())
            {
                return "0"; // หากไม่มีการประเมิน ให้สรุปเป็น 0 (ไม่ผ่าน)
            }

            // หาฐานนิยม (ตัวเลขที่ถูกเลือกมากที่สุด)
            var modeResult = scores
                .GroupBy(n => n) // จัดกลุ่มตามตัวเลข (1, 2, หรือ 3)
                .OrderByDescending(g => g.Count()) // เรียงตามจำนวนที่ซ้ำกันมากที่สุด
                .FirstOrDefault(); // เลือกตัวที่มากที่สุด

            // ฐานนิยมคือ Key ของกลุ่มนั้น
            int modeScore = modeResult.Key;
            int modeCount = modeResult.Count();

            // หากฐานนิยมมีจำนวนน้อยกว่าครึ่งหนึ่งของจำนวนข้อทั้งหมดที่ถูกประเมิน (เช่น 8 ข้อ ฐานนิยมควรมี > 4) 
            // หรือคุณมีกฎการสรุปเกรดพิเศษ (เช่น ต้องมี 3 อย่างน้อย 6 ใน 8 ข้อ) 
            // คุณสามารถเพิ่มเงื่อนไขตรงนี้ได้ (แต่เพื่อความง่าย เราจะใช้ฐานนิยมที่พบมากที่สุด)

            return modeScore.ToString(); // คืนค่าฐานนิยม (3, 2, หรือ 1)
        }
        public async Task<IActionResult> EvaluateAttributes(int groupId)
        {
            // 1. ดึงข้อมูลนักเรียนในกลุ่ม
            // 2. ดึงข้อมูลคะแนนปัจจุบันจากตาราง AttributeEvaluation (ถ้ามี)
            // 3. สร้าง AttributeEvaluationViewModel

            var viewModel = await GetAttributeEvaluationViewModel(groupId);

            // (คุณต้องเขียน logic ในการดึงข้อมูลและแมปเข้าสู่ ViewModel)

            return View("EvaluateAttributes", viewModel); // <-- จะสร้าง View ใหม่ชื่อนี้
        }
    }
}
