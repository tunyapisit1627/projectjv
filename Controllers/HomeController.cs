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
using System.Data.Entity.SqlServer;
using System.Data;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System.Data.SqlTypes;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Net.Http.Headers;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using MySqlConnector;
using DocumentFormat.OpenXml.Office.Word;
using System.Drawing;
using System.Security.Policy;
using Microsoft.Extensions.Caching.Memory;
using DocumentFormat.OpenXml.Wordprocessing;
using EasyCaching.Core;
using DocumentFormat.OpenXml.InkML;
using System.Text;
using Mysqlx.Notice;
using static ClosedXML.Excel.XLPredefinedFormat;
using DateTime = System.DateTime;
using Microsoft.AspNetCore.SignalR.Protocol;
using System.ComponentModel;
using ClosedXML.Excel;

namespace projectjv.Controllers;
//[SessionCheck]
public class HomeController : BaseController
{
    DateTimeFormatInfo usDtfi = new CultureInfo("th-TH", false).DateTimeFormat;
    public const string SessionKeyName = "_s_code";
    public const string SessionUsername = "username";
    public const string SessionFullname = "Fullname";
    public const string Sessionrefid = "refid";
    public const string SessionPic = "Pic";
    public const string SessionGroup = "g_code";
    private readonly ILogger<HomeController> _logger;
    private readonly DotnetCoreDbContext _context;

    private readonly IWebHostEnvironment _env;
    private readonly LineAlert _LineAlert = new LineAlert();
    private readonly gendatapdf _genpdf;
    private readonly Dayof _Dayof = new Dayof();
    public const string linecode = "ldZKBLXgHFNLb9IvgjRAW3GMx5Wvxek6QyuRgiOgNfF";
    private readonly IEasyCachingProvider _provider;
    private readonly Telegramalert _telegramAlert;
    private static readonly string botTokenAdmin = "7763196787:AAFnU_LOXZVnuUuxSp6q054aOgBLqmg7mXw";
    private static readonly string chatIdAdmin = "5900486180";
  //  public const int PageSize = 10;
    public HomeController(ILogger<HomeController> logger, DotnetCoreDbContext context, IWebHostEnvironment env, IEasyCachingProvider provider, Telegramalert telegramAlert)
    {
        _logger = logger;
        _context = context;
        _env = env;
        this._provider = provider;
        _telegramAlert = telegramAlert;
        //  OnGet();
    }

    public ActionResult Menu()
    {
        var data = _context.menusub.ToList();
        return PartialView(data);
    }
    public PartialViewResult ViewTest()
    {
        return PartialView("ViewTest", _context.menusub.ToList());
    }
    public void OnGet()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString(SessionUsername)))
        {
            HttpContext.Session.SetString(SessionKeyName, "s001");
            // return RedirectToAction("");
            // HttpContext.Session.SetInt32(SessionKeyAge, 73);
        }
        var name = HttpContext.Session.GetString(SessionKeyName);
        // var age = HttpContext.Session.GetInt32(SessionKeyAge).ToString();

        _logger.LogInformation("Session Name: {Name}", name);
        //   _logger.LogInformation("Session Age: {Age}", age);
    }
    // [SessionCheck]
    //[ChildActionOnly]
    [NoCache]
    public IActionResult Index()
    {
        _provider.Remove("demo");

        //Set
        _provider.Set("demo", "123", TimeSpan.FromMinutes(1));

        //Get
        var res = _provider.Get("demo", () => "456", TimeSpan.FromMinutes(1));

        string d = DateTime.Now.Day.ToString();
        string m = DateTime.Now.Month.ToString();
        string y = Convert.ToString(DateTime.Now.Year + 543);
        DateTime dd = Convert.ToDateTime(d + "/" + m + "/" + y, usDtfi);
        IList<checkname> checkItems1 = new List<checkname>();
        var checknameData1 = _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.period == "0" && x.checkdate1 == dd && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id"));
        if (checknameData1 != null)
        {
            checkItems1 = checknameData1.ToList();
        }
        ViewBag.CheckName1 = checkItems1;
        IList<systemsetting> checkItems = new List<systemsetting>();
        var checknameData = _context.systemsetting.OrderBy(x => x.s_name);
        if (checknameData != null)
        {
            checkItems = checknameData.ToList();
        }
        ViewBag.CheckName = checkItems;



        return View(checkItems);
    }
    [HttpGet]
    public async Task<IActionResult> indexsub(string id)
    {
        if (id == null)
        {
            ViewBag.id = HttpContext.Session.GetString("s_id");
            id = HttpContext.Session.GetString("s_id") ?? "";
        }
        else
        {
            ViewBag.id = id;
            HttpContext.Session.SetString("s_id", id);
        }
        var sqlsetting = await _context.systemsetting.Where(x => x.s_code == id).FirstOrDefaultAsync();
        if (sqlsetting != null)
        {
            ViewBag.name = sqlsetting.s_name;
            ViewBag.logo = sqlsetting.PhotoUrl;
        }
        ViewBag.datetime = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));


        string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

        IList<checkname> checkItems = new List<checkname>();
        var checknameData = _context.checkname.Where(x => x.ss_code == id && x.period == "0" && x.checkdate == datethai);
        if (checknameData != null)
        {
            checkItems = checknameData.ToList();
        }
        ViewBag.CheckName = checkItems;

        IList<student> studentsItems = new List<student>();
        var studentsData = _context.student.Where(x => x.studentcol == id && x.s_staus == "1");
        if (studentsData != null)
        {
            studentsItems = studentsData.ToList();
        }
        ViewBag.studentsName = studentsItems;
        //level
        IList<level> levelItems = new List<level>();
        var levelData = _context.level.Where(x => x.s_code == id).OrderBy(x => x.id);
        if (levelData != null)
        {
            levelItems = levelData.ToList();
        }
        ViewBag.levelName = levelItems;

        IList<room> roomItems = new List<room>();
        var roomData = _context.room.Where(x => x.s_code == id).OrderBy(x => x.id);
        if (roomData != null)
        {
            roomItems = roomData.ToList();
        }
        ViewBag.RoomName = roomItems;

        return View();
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
    [SessionCheck]
    public async Task<IActionResult> categoryList(string searchString, int? pageNumber, string currentFilter, string sortOrder)
    {
        if (searchString != null)
        {
            pageNumber = 1;
        }
        else
        {
            searchString = currentFilter;
        }
        var scn = from m in _context.category select m;
        if (!String.IsNullOrEmpty(searchString))
        {
            scn = scn.Where(s => s.categoryName.Contains(searchString));
        }
        scn = scn.OrderBy(s => s.categoryId);
        int pageSize = 10;
        return View(await PaginatedList<category>.CreateAsync(scn.AsNoTracking(), pageNumber ?? 1, pageSize));
        // return View(await _context.category.ToListAsync());
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult categoryAddOrEdit(int Id = 0)
    {
        if (Id == 0)
            return View(new category());
        else
            return View(_context.category.Find(Id));
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> categoryAddOrEdit([Bind("categoryId,categoryName", "s_Code")] category data)
    {
        if (data.categoryId == 0)
        {
            _context.Add(data);
        }
        else
        {
            _context.Update(data);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("categoryList");
    }
    [SessionCheck]
    public async Task<IActionResult> Deletecategory(int? id)
    {
        var datadel = await _context.category.FindAsync(id);
        _context.category.Remove(datadel ?? throw new InvalidOperationException());
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(categoryList));

    }
    [SessionCheck]
    public async Task<IActionResult> groupuserList(string searchString, int? pageNumber, string currentFilter, string sortOrder)
    {
        if (searchString != null)
        {
            pageNumber = 1;
        }
        else
        {
            searchString = currentFilter;
        }
        var scn = from m in _context.groupuser select m;

        if (!String.IsNullOrEmpty(searchString))
        {
            scn = scn.Where(s => s.g_Name.Contains(searchString));
        }
        scn = scn.OrderBy(s => s.g_Code);
        int pageSize = 10;
        return View(await PaginatedList<groupuser>.CreateAsync(scn.AsNoTracking(), pageNumber ?? 1, pageSize));
        // return View(await _context.category.ToListAsync());
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult groupuserAddOrEdit(int Id = 0)
    {
        if (Id == 0)
            return View(new groupuser());
        else
            return View(_context.groupuser.Find(Id));
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> groupuserAddOrEdit([Bind("g_Code,g_Name", "s_Code")] groupuser data)
    {
        data.s_Code = HttpContext.Session.GetString("s_code") ?? "";
        if (data.g_Code == 0)
        {
            _context.Add(data);
        }
        else
        {
            _context.Update(data);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("groupuserList");
    }
    [SessionCheck]
    //ค้นหาครู
    public async Task<IActionResult> teacherList(string searchString, int? pageNumber, string currentFilter, string sortOrder)
    {

        if (searchString != null)
        {
            pageNumber = 1;
        }
        else
        {
            searchString = currentFilter;
        }
        IQueryable<teacher> teachers;
        if (!String.IsNullOrEmpty(searchString))
        {
            teachers = _context.teacher.Where(x => x.fname.Contains(searchString) || x.lname.Contains(searchString)).Include(x => x.title);
            teachers = teachers.Where(x => x.s_code == HttpContext.Session.GetString("s_code"));
        }
        else
        {
            teachers = _context.teacher.Include(x => x.title).Where(x => x.s_code == HttpContext.Session.GetString("s_code"));
        }

        int pageSize = 10;
        // return View(sql);
        return View(teachers.OrderBy(x => x.t_Code).ToList());
        //   return View(await PaginatedList<teacher>.CreateAsync(scn.AsNoTracking(), pageNumber ?? 1, pageSize)); ;
        // return View(await _context.category.ToListAsync());
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult teacherAddOrEdit(string Id)
    {
        ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
        ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
        var currentType = "";
        comboboxfind();
        if (Id == null)
            return View(new teacher());
        else
            return View(_context.teacher.Find(Id));
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult teacherEdit(string Id)
    {
        var datat = _context.teacher.Where(x => x.t_Code == Id && x.s_code == HttpContext.Session.GetString("s_code")).First();
        var data = _context.account.Where(x => x.idref == Id && x.s_code == HttpContext.Session.GetString("s_code")).First();
        ViewBag.CheckName = _context.account.Where(x => x.idref == Id && x.s_code == HttpContext.Session.GetString("s_code")).ToList();
        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = data.s_floor.ToString().Trim();

        ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), data.s_floor), "name", "name");
        ViewBag.currentTyperoom = Convert.ToInt32(data.room_id.ToString().Trim());
        comboboxfind();

        return View(datat);
    }
    [SessionCheck]
    public async Task<IActionResult> Deleteteacher(string? id)
    {
        var datadel = await _context.teacher.FindAsync(id);
        // var dataacc = await _context.Account.Where(x => x.idref == datadel.t_Code && x.s_code == HttpContext.Session.GetString("s_code")).FirstAsync();
        string wwwPath = this._env.WebRootPath;
        string contentPath = this._env.ContentRootPath;
        //  string path = Path.Combine(this._env.WebRootPath, "Uploads");
        await _context.Database.BeginTransactionAsync();
        try
        {
            string pathdel = Path.Combine(this._env.WebRootPath, "Uploads/teacher/" + HttpContext.Session.GetString("s_code") + "/profile", datadel.PhotoUrl);
            //  string pathdel = Path.Combine(this._env.WebRootPath, "Uploads", datadel.PhotoUrl);
            if (System.IO.File.Exists(pathdel))
            {
                System.IO.File.Copy(pathdel, "~/temp");
            }
            System.IO.File.Delete(pathdel);//ลบ
        }
        catch
        {

        }
        try
        {
            await _context.account.Where(x => x.idref == datadel.t_Code && x.s_code == HttpContext.Session.GetString("s_code"))
                .ExecuteDeleteAsync();
            await _context.teacher.Where(x => x.t_Code == datadel.t_Code && x.s_code == HttpContext.Session.GetString("s_code")).ExecuteDeleteAsync();
            await _context.SaveChangesAsync();
            await _context.Database.CommitTransactionAsync();
        }
        catch
        {
            // string path = Path.Combine(this._env.WebRootPath, "Uploads/teacher/" + HttpContext.Session.GetString("s_code") + "/profile", datadel.PhotoUrl);
            try
            {
                string pathdel = Path.Combine(this._env.WebRootPath, "temp", datadel.PhotoUrl);
                System.IO.File.Copy(pathdel, "~/Uploads/teacher/" + HttpContext.Session.GetString("s_code") + "/profile");
            }
            catch { }
            await _context.Database.RollbackTransactionAsync();
        }

        return RedirectToAction(nameof(teacherList));

    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> teacherEdit(List<IFormFile> postedFiles, [Bind("t_Code,s_code,categoryId,titleId,fname,lname,user,pass,PhotoUrl,g_code,status")] teacher data, string s_floor, int room_id, Account account1)
    {
        if (!ModelState.IsValid)
        {
            if (postedFiles.Count > 0)
            {
                try
                {
                    string wwwPath = this._env.WebRootPath;
                    string contentPath = this._env.ContentRootPath;
                    string path = Path.Combine(this._env.WebRootPath, "Uploads/teacher/" + HttpContext.Session.GetString("s_code") + "/profile");
                    string pathdel = Path.Combine(this._env.WebRootPath, "Uploads/teacher/" + HttpContext.Session.GetString("s_code") + "/profile", data.PhotoUrl);
                    System.IO.File.Delete(pathdel);//ลบ
                    await _context.Database.BeginTransactionAsync();
                    //อัพใหม่
                    List<string> uploadedFiles = new List<string>();
                    foreach (IFormFile postedFile in postedFiles)
                    {
                        string fileName = data.t_Code + "-" + Path.GetFileName(postedFile.FileName);
                        //  string refilename = "t1";
                        using (FileStream stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                        {
                            var titlename = _context.title.Where(x => x.titleId == data.titleId).ToList();
                            data.t_Code = data.t_Code.Replace("-", "");
                            data.PhotoUrl = fileName;
                            //  data.s_code = HttpContext.Session.GetString("s_code");
                            postedFile.CopyTo(stream);
                            uploadedFiles.Add(fileName);
                            _context.Update(data);
                            // await _context.SaveChangesAsync();
                            Account account = new Account();
                            account.g_Code = Convert.ToInt32(data.g_code);
                            account.idref = data.t_Code;
                            account.Fullname = titlename[0].titleName + "" + data.fname + " " + data.lname;
                            account.s_code = HttpContext.Session.GetString("s_code");
                            account.status = "1";
                            account.username = data.user;
                            account.password = data.pass;
                            if (s_floor == null)
                            {
                                account.s_floor = "0";
                            }
                            else
                            {
                                account.s_floor = s_floor;
                            }
                            if (room_id == null)
                            {
                                account.room_id = 0;
                            }
                            else
                            {
                                account.room_id = room_id;
                            }

                            _context.Update(account);
                            await _context.SaveChangesAsync();
                            await _context.Database.CommitTransactionAsync();
                            ViewBag.Message += string.Format("<b>{0}</b> uploaded.<br />", fileName);
                        }
                    }

                }
                catch
                {
                    string pathdel = Path.Combine(this._env.WebRootPath, "Uploads", data.PhotoUrl);
                    System.IO.File.Delete(pathdel);//ลบ
                    await _context.Database.RollbackTransactionAsync();
                    ViewBag.FileStatus = "เกิดข้อผิดพลาดในการอัพโหลดรูป";
                }
            }
            else
            {
                _context.Update(data);
                await _context.SaveChangesAsync();
            }

        }
        return RedirectToAction("teacherList");
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> teacherAddOrEdit(List<IFormFile> postedFiles, [Bind("t_Code,s_code,categoryId,titleId,fname,lname,user,pass,PhotoUrl,g_code,status")] teacher data, string s_floor, int room_id)
    {
        if (!ModelState.IsValid)
        {
            var result = await _context.teacher.AsNoTracking().FirstOrDefaultAsync(x => x.t_Code == data.t_Code);
            if (result == null)
            {
                var result1 = await _context.teacher.AsNoTracking().FirstOrDefaultAsync(x => x.user == data.user && x.s_code == HttpContext.Session.GetString("s_code"));
                if (result1 == null)
                {
                    string wwwPath = this._env.WebRootPath;
                    string contentPath = this._env.ContentRootPath;
                    // string path = Path.Combine(this._env.WebRootPath, "Uploads");
                    string path = Path.Combine(this._env.WebRootPath, "Uploads/teacher/" + HttpContext.Session.GetString("s_code") + "/profile");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    try
                    {
                        await _context.Database.BeginTransactionAsync();
                        List<string> uploadedFiles = new List<string>();
                        foreach (IFormFile postedFile in postedFiles)
                        {
                            string fileName = data.t_Code + "-" + Path.GetFileName(postedFile.FileName);
                            //  string refilename = "t1";
                            using (FileStream stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                            {
                                var titlename = _context.title.Where(x => x.titleId == data.titleId).ToList();
                                data.t_Code = data.t_Code.Replace("-", "");
                                data.s_code = HttpContext.Session.GetString("s_code");
                                data.PhotoUrl = fileName;
                                postedFile.CopyTo(stream);
                                uploadedFiles.Add(fileName);

                                await _context.AddAsync(data);
                                //  await _context.SaveChangesAsync();
                                Account account = new Account();
                                account.g_Code = Convert.ToInt32(data.g_code);
                                account.idref = data.t_Code;
                                account.Fullname = titlename[0].titleName + "" + data.fname + " " + data.lname;
                                account.s_code = HttpContext.Session.GetString("s_code");
                                account.status = "1";
                                account.username = data.user;
                                account.password = data.pass;
                                if (s_floor == null)
                                {
                                    account.s_floor = "0";
                                }
                                else
                                {
                                    account.s_floor = s_floor;
                                }
                                if (room_id == null)
                                {
                                    account.room_id = 0;
                                }
                                else
                                {
                                    account.room_id = room_id;
                                }

                                await _context.AddAsync(account);
                                await _context.SaveChangesAsync();
                                await _context.Database.CommitTransactionAsync();
                                ViewBag.Message += string.Format("<b>{0}</b> uploaded.<br />", fileName);
                            }
                        }
                    }
                    catch
                    {
                        string pathdel = Path.Combine(this._env.WebRootPath, "Uploads/teacher/" + HttpContext.Session.GetString("s_code") + "/profile", data.PhotoUrl);
                        System.IO.File.Delete(pathdel);//ลบ
                        await _context.Database.RollbackTransactionAsync();
                        ViewBag.FileStatus = "เกิดข้อผิดพลาดในการอัพโหลดรูป";
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "userName : " + data.t_Code + " นี้มีผู้ใช้งานอื่นใช้ไปแล้วกรุณาเปลี่ยนใหม่");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "รหัสผู้ใช้งาน : " + data.t_Code + " มีผู้ใช้งานอื่นใช้ไปแล้วกรุณาเปลี่ยนใหม่");
            }
        }
        // await _context.SaveChangesAsync();
        return RedirectToAction("teacherList");
    }
    [SessionCheck]
    //ค้นหานักเรียน
    public async Task<IActionResult> studentList(string SearchString, string level, int room)
    {
        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = level;

        ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
        ViewBag.currentTyperoom = Convert.ToInt32(room);


        var data = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
        if (level != null && room == null)
        {
            data = data.Where(x => x.s_floor == level).ToList();
        }
        if (level != null && room != null)
        {
            data = data.Where(x => x.s_floor == level && x.room_id == room).ToList();
        }



        return View(data.OrderBy(x => x.s_code));

    }
    [SessionCheck]
    [HttpGet]
    public IActionResult studentAdd()
    {
        comboboxfind();
        ViewBag.Provinces = new SelectList(GetProvinces(), "id", "name_in_thai");
        ViewBag.Year = new SelectList(Getsetting(HttpContext.Session.GetString("s_code")), "s_year", "s_year");
        ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
        ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
        return View(new student());
    }
    [SessionCheck]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> studentAdd(List<IFormFile> postedFiles, [Bind("Idcard,s_code,year,s_floor,room_id,s_number,titleId,s_fname,s_lname,s_sex,s_address,s_district,s_prefecture,s_province,s_zipcode,s_tel,s_parent,s_relevant,s_telparent,s_staus,PhotoUrl")] student data)
    {
        if (!ModelState.IsValid)
        {
            data.Idcard = data.Idcard.Replace("-", "");
            var result = await _context.student.FirstOrDefaultAsync(x => x.Idcard == data.Idcard);
            if (result == null)
            {
                var result1 = await _context.student.FirstOrDefaultAsync(x => x.s_floor == data.s_floor && x.room_id == data.room_id && x.s_number == data.s_number && x.studentcol == HttpContext.Session.GetString("s_code"));
                if (result1 == null)
                {
                    //  data.studentcol = HttpContext.Session.GetString(SessionKeyName);
                    string wwwPath = this._env.WebRootPath;
                    string contentPath = this._env.ContentRootPath;
                    string path = Path.Combine(this._env.WebRootPath, "Uploads/student");
                    string url = "";
                    try
                    {
                        List<string> uploadedFiles = new List<string>();
                        foreach (IFormFile postedFile in postedFiles)
                        {
                            string fileName = data.Idcard + "-" + Path.GetFileName(postedFile.FileName);
                            url = fileName;
                            //  string refilename = "t1";
                            using (FileStream stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                            {
                                data.PhotoUrl = fileName;
                                data.studentcol = HttpContext.Session.GetString("s_code");
                                data.s_lastupdate = DateTime.Now;
                                postedFile.CopyTo(stream);
                                uploadedFiles.Add(fileName);
                                _context.Add(data);
                                await _context.SaveChangesAsync();
                                //  ViewBag.Message += string.Format("<b>{0}</b> uploaded.<br />", fileName);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        string pathdel = Path.Combine(this._env.WebRootPath, "Uploads/student", url);
                        System.IO.File.Delete(pathdel);//ลบ
                        Notify("เกิดข้อผิดพลาดในการอัพโหลดรูป " + ex.ToString(), "ตรวจสอบ", notificationType: NotificationType.error);
                        goto exit;
                        //ViewBag.FileStatus = "เกิดข้อผิดพลาดในการอัพโหลดรูป";
                    }
                }
                else
                {
                    // ModelState.AddModelError(string.Empty, "เลขที่ : " + data.s_number + " นี้มีการใช้ไปแล้วกรุณาเปลี่ยนใหม่");
                    Notify("เลขที่ : " + data.s_number + " นี้มีการใช้ไปแล้วกรุณาเปลี่ยนใหม่", "ตรวจสอบ", notificationType: NotificationType.error);
                    goto exit;
                }
            }
            else
            {
                // ModelState.AddModelError(string.Empty, "เลขบัตรประจำตัวประชาชน : " + data.Idcard + " มีการบันทึกข้อมูลไปแล้วกรุณาเปลี่ยนใหม่");
                Notify("เลขบัตรประจำตัวประชาชน : " + data.Idcard + " มีการบันทึกข้อมูลไปแล้วกรุณาเปลี่ยนใหม่", "ตรวจสอบ", notificationType: NotificationType.error);
                goto exit;
            }
        }
        // await _context.SaveChangesAsync();
        return RedirectToAction("studentList");
    exit:
        comboboxfind();
        ViewBag.Provinces = new SelectList(GetProvinces(), "id", "name_in_thai");
        ViewBag.Year = new SelectList(Getsetting(HttpContext.Session.GetString("s_code")), "s_year", "s_year");
        ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
        // ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString(SessionKeyName), 0), "level_id", "name");

        int aa = Convert.ToInt32(data.s_province);
        int bb = Convert.ToInt32(data.s_prefecture);
        string levelid = Convert.ToString(data.s_floor);
        ViewBag.Districts = new SelectList(GetDistricts1(aa), "id", "name_in_thai");
        ViewBag.subDistricts = new SelectList(GetsubDistricts1(bb), "id", "name_in_thai");
        ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), levelid), "level_id", "name");
        //  ViewBag.Year = new SelectList(Getsetting(HttpContext.Session.GetString("s_code")), "s_year", "s_year");

        // ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
        return View(data);
        // return NotFound();
    }
    [SessionCheck]
    [HttpGet]
    public async Task<IActionResult> studentUpdate(string Id)
    {
        var data = await _context.student.Where(x => x.s_code == Id && x.studentcol == HttpContext.Session.GetString("s_code")).AsNoTracking().FirstOrDefaultAsync();
        comboboxfind();
        ViewBag.Provinces = new SelectList(GetProvinces(), "id", "name_in_thai");
        ViewBag.Year = new SelectList(Getsetting(HttpContext.Session.GetString("s_code")), "s_year", "s_year");
        ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
        //  ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), data.s_floor), "name", "name");
        List<student> datadel = await _context.student.Where(s => s.s_code == Id && s.studentcol == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();
        int aa = 0;
        int bb = 0;
        try
        {
            aa = Convert.ToInt32(datadel[0].s_province);
            bb = Convert.ToInt32(datadel[0].s_prefecture);
        }
        catch
        {
            aa = 0;
            bb = 0;
        }

        string levelid = Convert.ToString(datadel[0].s_floor);
        ViewBag.Districts = new SelectList(GetDistricts1(aa), "id", "name_in_thai");
        ViewBag.subDistricts = new SelectList(GetsubDistricts1(bb), "id", "name_in_thai");
        ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), levelid), "name", "name");
        return View(data);
    }
    [SessionCheck]
    public async Task<IActionResult> studentUpdate(List<IFormFile> postedFiles, [Bind("Idcard,s_code,year,s_floor,room_id,s_number,titleId,s_fname,s_lname,s_sex,s_address,s_district,s_prefecture,s_province,s_zipcode,s_tel,s_parent,s_relevant,s_telparent,s_staus,PhotoUrl")] student data)
    {

        if (!ModelState.IsValid)
        {
            data.Idcard = data.Idcard.Replace("-", "");
            try
            {
                await _context.Database.BeginTransactionAsync();
                //data.studentcol = HttpContext.Session.GetString("s_code");
                if (postedFiles.Count > 0)
                {

                    try
                    {

                        string wwwPath = this._env.WebRootPath;
                        string contentPath = this._env.ContentRootPath;
                        string path = Path.Combine(this._env.WebRootPath, "Uploads/student");
                        try
                        {
                            string pathdel = Path.Combine(this._env.WebRootPath, "Uploads/student", data.PhotoUrl);
                            System.IO.File.Delete(pathdel);//ลบ
                        }
                        catch { }



                        //อัพใหม่
                        List<string> uploadedFiles = new List<string>();
                        foreach (IFormFile postedFile in postedFiles)
                        {
                            string fileName = data.Idcard + "-" + Path.GetFileName(postedFile.FileName);
                            //  string refilename = "t1";
                            using (FileStream stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                            {
                                data.PhotoUrl = fileName;
                                data.studentcol = HttpContext.Session.GetString("s_code");
                                postedFile.CopyTo(stream);
                                uploadedFiles.Add(fileName);
                                _context.Update(data);
                                //  await _context.SaveChangesAsync();
                                // ViewBag.Message += string.Format("<b>{0}</b> uploaded.<br />", fileName);
                            }
                        }

                    }
                    catch
                    {
                        ViewBag.FileStatus = "เกิดข้อผิดพลาดในการอัพโหลดรูป";
                    }
                }
                else
                {
                    data.studentcol = HttpContext.Session.GetString("s_code");

                    var dataacc = await _context.account.Where(x => x.idref == data.s_code && x.s_code == HttpContext.Session.GetString("s_code")).AsNoTracking().FirstOrDefaultAsync();
                    if (dataacc != null)
                    {
                        dataacc.s_floor = data.s_floor;
                        dataacc.room_id = data.room_id ?? 0;
                        dataacc.Fullname = data.titleId + data.s_fname + " " + data.s_lname;
                        _context.Update(dataacc);
                    }
                    _context.Update(data);
                }
                await _context.SaveChangesAsync();
                await _context.Database.CommitTransactionAsync();
            }
            catch
            {
                await _context.Database.RollbackTransactionAsync();
            }
        }

        Notify("แก้ไขข้อมูลเรียบร้อยแล้ว", "update");
        string url = "";
        string con = "";
        if (HttpContext.Session.GetInt32("g_code") == 1)
        {
            con = "Home";
            url = "studentList";
        }
        else if (HttpContext.Session.GetInt32("g_code") == 2)
        {
            con = "Visit";
            url = "profilestudentslist";
        }
        return RedirectToAction(url, con, new { level = data.s_floor, room = data.room_id });
        //return View(data);
        //  return RedirectToAction("studentUpdate");
    }
    [SessionCheck]
    public async Task<IActionResult> Deletestudent(string id, string reason)
    {
        if (string.IsNullOrEmpty(reason))
        {
            return Json(new { success = false, message = "กรุณาใส่เหตุผลในการลบข้อมูล" });
        }
        // var datadel = await _context.student.FindAsync(new object[] { id, HttpContext.Session.GetString("s_code") });
        // student data = new student();
        var data = await _context.student.Where(x => x.s_code == id && x.studentcol == HttpContext.Session.GetString("s_code")).AsNoTracking().FirstOrDefaultAsync();
        var dataacc = await _context.account.Where(x => x.idref == id && x.s_code == HttpContext.Session.GetString("s_code")).AsNoTracking().FirstOrDefaultAsync();
        var datacheck = await _context.checkname.Where(x => x.s_code == id && x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();
        var databehavior = await _context.behavior.Where(x => x.s_code == id && x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();
        var databehaviorDetail = await _context.behaviordetail.Where(x => x.s_code == id && x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();
        string wwwPath = this._env.WebRootPath;
        string contentPath = this._env.ContentRootPath;
        //  string path = Path.Combine(this._env.WebRootPath, "Uploads");
        await _context.Database.BeginTransactionAsync();
        try
        {
            /* string pathdel = Path.Combine(this._env.WebRootPath, "Uploads/student", data.PhotoUrl);
             if (data.PhotoUrl != "")
             {
                 try
                 {
                     System.IO.File.Delete(pathdel);//ลบ
                 }
                 catch { }

             }
            */
            if (dataacc != null)
            {
                // _context.Account.Remove(dataacc);
                await _context.account.Where(x => x.idref == id && x.s_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ExecuteDeleteAsync();
            }
            if (data != null)
            {
                //_context.student.Remove(data);
                await _context.student.Where(x => x.s_code == id && x.studentcol == HttpContext.Session.GetString("s_code")).AsNoTracking()
                    .ExecuteUpdateAsync(
                    x => x.SetProperty(x => x.s_staus, "0")
                    );
                string schoolId = HttpContext.Session.GetString("s_code"); // ดึง SchoolId จากระบบของคุณ
                int userId = (int)HttpContext.Session.GetInt32("u_code"); // ดึง UserId จากระบบของคุณ
                var deleteReason = new StudentDeleteReason
                {
                    s_code = id,
                    SchoolId = schoolId,
                    DeletedByUserId = userId,
                    Reason = reason,
                    DeletedAt = DateTime.Now
                };

                await _context.studentdeletereasons.AddAsync(deleteReason);
                //_context.SaveChanges();
            }
            if (datacheck.Count > 0)
            {
                // _context.checkname.RemoveRange(datacheck);
                await _context.checkname.Where(x => x.s_code == id && x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking()
                    .ExecuteUpdateAsync(x => x.SetProperty(
                      x => x.status, "0")
                    );

            }
            if (databehavior.Count > 0)
            {
                //  _context.behavior.RemoveRange(databehavior);
                await _context.behavior.Where(x => x.s_code == id && x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking()
                    .ExecuteUpdateAsync(x => x.SetProperty(x => x.status, "0"));
            }
            if (databehaviorDetail.Count > 0)
            {
                //_context.behaviorDetail.RemoveRange(databehaviorDetail);
                await _context.behaviordetail.Where(x => x.s_code == id && x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking()
                    .ExecuteUpdateAsync(x => x.SetProperty(x => x.status, "0"));
            }

            await _context.SaveChangesAsync();
            await _context.Database.CommitTransactionAsync();
        }
        catch (Exception ex)
        {
            await _context.Database.RollbackTransactionAsync();
            Notify(ex.ToString(), notificationType: NotificationType.error);
        }
        return Json(new { success = true });
        // return RedirectToAction(nameof(studentList), "Home", new { level = data.s_floor, room = data.room_id });

    }
    // แสดงนักเรียนที่ถูกลบทั้งหมด
    [SessionCheck]
    public IActionResult DeletedStudents()
    {
        var deletedStudents = _context.studentdeletereasons
            .Include(x => x.Student)
            .Where(x => x.Student.studentcol == HttpContext.Session.GetString("s_code"));
        return View(deletedStudents.OrderBy(x => x.DeletedAt).ToList());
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

    public ActionResult GetRoom(string level_id)
    {
        List<room> room = _context.room.Where(s => s.level_id == level_id && s.s_code == HttpContext.Session.GetString("s_code")).OrderBy(x => x.id).ToList();
        ViewBag.room = new SelectList(room, "name", "name");
        return PartialView("roomoptionpartial");
    }
    public ActionResult Getstudents(string s, int r)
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
        ViewBag.room = new SelectList(studentsnames, "s_code", "s_name");
        return PartialView("studentsoptionpartial");
    }
    public List<systemsetting> Getsetting(string s_code)
    {
        List<systemsetting> setting = _context.systemsetting.Where(z => z.s_code == s_code).ToList();
        return setting;
    }
    public List<provinces> GetProvinces()
    {
        List<provinces> provinces = _context.provinces.ToList();
        return provinces;
    }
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
    public IActionResult systemsetting(string Id)
    {

        if (Id == null)
        {
            ViewBag.Provinces = new SelectList(GetProvinces(), "id", "name_in_thai");
            ViewBag.Districts = new SelectList(GetDistricts1(0), "id", "name_in_thai");
            ViewBag.subDistricts = new SelectList(GetsubDistricts1(0), "id", "name_in_thai");
            ViewBag.tt = "0";
            ViewBag.level = _context.level.Where(x => x.s_code == Id).ToList();
            ViewBag.levelDb = _context.levelDb.ToList();
            return View(new systemsetting());
        }
        else
        {
            ViewBag.Provinces = new SelectList(GetProvinces(), "id", "name_in_thai");
            ViewBag.tt = "1";
            List<systemsetting> datadel = _context.systemsetting.Where(s => s.s_code == Id).ToList();
            int aa = Convert.ToInt32(datadel[0].s_provinces);
            int bb = Convert.ToInt32(datadel[0].s_districts);
            ViewBag.Districts = new SelectList(GetDistricts1(aa), "id", "name_in_thai");
            ViewBag.subDistricts = new SelectList(GetsubDistricts1(bb), "id", "name_in_thai");
            ViewBag.level = _context.level.Where(x => x.s_code == Id).ToList();
            ViewBag.levelDb = _context.levelDb.ToList();

            return View(_context.systemsetting.Find(Id));
        }


    }
    [SessionCheck]
    public IActionResult systemsettinglist()
    {
        IQueryable<systemsetting> data;

        data = _context.systemsetting;
        ViewBag.menumain = _context.menumain.ToList();
        ViewBag.menumainregister = _context.menumainregister.ToList();

        return View(data.OrderBy(x => x.s_code).ToList());
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> systemsetting(List<IFormFile> postedFiles, [Bind("s_code,s_name", "s_address", "s_subdistricts", "s_districts", "s_provinces", "s_zipcode", "s_tel", "s_email", "s_year", "term", "titlename1", "name1", "name2", "titlename2", "name3", "titlename3", "nameboss", "PhotoUrl", "alertline", "Affiliation", "statusupdatefloor", "Token", "botToken", "chatId", "orderByNo", "MaxBehaviorScorePerDay", "status")] systemsetting data, string[] cb)
    {
        var sqldata = _context.systemsetting.Count(x => x.s_code == data.s_code);
        try
        {
            data.status = "1";
            await _context.Database.BeginTransactionAsync();
            if (postedFiles.Count > 0)
            {
                string wwwPath = this._env.WebRootPath;
                string contentPath = this._env.ContentRootPath;
                string path = Path.Combine(this._env.WebRootPath, "Uploads/logo");
                if (data.PhotoUrl == null)
                {
                    try
                    {
                        string pathdel = Path.Combine(this._env.WebRootPath, "Uploads/logo", data.PhotoUrl);
                        System.IO.File.Delete(pathdel);//ลบ
                    }
                    catch { }

                }

                // //อัพใหม่

                List<string> uploadedFiles = new List<string>();
                foreach (IFormFile postedFile in postedFiles)
                {
                    string fileName = data.s_code + "-" + Path.GetFileName(postedFile.FileName);
                    //  string refilename = "t1";
                    using (FileStream stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                    {
                        data.PhotoUrl = fileName;
                        postedFile.CopyTo(stream);
                        uploadedFiles.Add(fileName);
                        if (sqldata == 0)
                        {
                            await _context.AddAsync(data);
                        }
                        else
                        {
                            await _context.level.Where(x => x.s_code == data.s_code).ExecuteDeleteAsync();
                            _context.Update(data);
                        }

                        //  await _context.SaveChangesAsync();
                        ViewBag.Message += string.Format("<b>{0}</b> uploaded.<br />", fileName);
                    }
                }
            }
            else
            {
                if (sqldata == 0)
                {
                    await _context.AddAsync(data);
                }
                else
                {
                    // await _context.level.Where(x => x.s_code == data.s_code).ExecuteDeleteAsync();
                    _context.Update(data);
                }
                // await _context.SaveChangesAsync();
            }
            if (sqldata == 0)
            {
                var insertdatauser = new teacher();
                insertdatauser.titleId = 3;
                insertdatauser.fname = "ผู้ดูแลระบบ";
                insertdatauser.lname = "โรงเรียน" + data.s_name;
                insertdatauser.categoryId = "1";
                insertdatauser.user = "admin" + data.s_code;
                insertdatauser.pass = data.s_code;
                insertdatauser.PhotoUrl = "";
                insertdatauser.g_code = "1";
                insertdatauser.status = "1";
                insertdatauser.s_code = data.s_code;
                insertdatauser.t_Code = data.s_code;


                var insertdataacc = new Account();
                insertdataacc.s_code = data.s_code;
                insertdataacc.idref = data.s_code;
                insertdataacc.Fullname = "ผู้ดูแลระบบ" + "โรงเรียน" + data.s_name;
                insertdataacc.g_Code = 1;
                insertdataacc.username = "admin" + data.s_code;
                insertdataacc.password = data.s_code;
                insertdataacc.s_floor = "0";
                insertdataacc.room_id = 0;
                insertdataacc.lastupdate = DateTime.Now;
                insertdataacc.status = "1";

                await _context.AddAsync(insertdatauser);
                await _context.AddAsync(insertdataacc);
            }

            for (int i = 0; i < cb.Length; i++)
            {
                var datalevelDb = await _context.levelDb.Where(x => x.level_id == cb[i]).AsNoTracking().SingleOrDefaultAsync();
                string ss_code = HttpContext.Session.GetString("s_code");
                var leveldata = await _context.level.Where(x => x.s_code == ss_code && x.level_id == cb[i]).AsTracking().SingleOrDefaultAsync();
                if (leveldata == null)
                {
                    var insertlevel = new level();
                    insertlevel.name = datalevelDb.fullname;
                    insertlevel.level_id = cb[i];
                    insertlevel.s_code = data.s_code;
                    insertlevel.Token = "";
                    await _context.AddRangeAsync(insertlevel);
                }
                else
                {
                    await _context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.level_id == cb[i])
                          .ExecuteUpdateAsync(x => x.SetProperty(i => i.level_id, cb[i])
                          .SetProperty(i => i.name, datalevelDb.fullname)
                          );
                }

            }
            await _context.SaveChangesAsync();
            await _context.Database.CommitTransactionAsync();
        }
        catch
        {
            ViewBag.FileStatus = "เกิดข้อผิดพลาดในการอัพโหลดรูป";
        }
        if (sqldata == 0)
        {
            return RedirectToAction("systemsettinglist");
        }
        else
        {
            return RedirectToAction("systemsetting");
        }

    }
    [SessionCheck]
    public async Task<IActionResult> roomlist(string searchString, int? page, string currentFilter, string sortOrder)
    {
        IQueryable<room> data;
        data = _context.room.Include(x => x.level).Where(x => x.s_code == HttpContext.Session.GetString("s_code"));
        return View(data.OrderBy(x => x.id).ToList());
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult roomadd(int Id = 0)
    {
        ViewBag.level = new SelectList(Getlevel(HttpContext.Session.GetString("s_code")), "level_id", "name");
        if (Id == 0)
            return View(new room());
        else
            return View(_context.room.Find(Id));
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> roomadd([Bind("id", "name", "level_id", "token", "botToken", "chatId")] room data)
    {
        data.s_code = HttpContext.Session.GetString("s_code");
        var aa = await _context.level.Where(x => x.level_id == data.level_id && x.s_code == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();
        int a = Convert.ToInt32(aa.id);

        data.levelid = a;
        if (data.id == 0)
        {
            _context.Add(data);
        }
        else
        {
            _context.Update(data);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("roomlist");
    }
    [SessionCheck]
    public async Task<IActionResult> roomdelete(int? id)
    {
        var datadel = await _context.room.FindAsync(id);
        _context.room.Remove(datadel);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(roomlist));

    }
    public List<level> Getlevel(string s_code)
    {
        List<level> level = _context.level.Where(x => x.s_code == s_code).ToList();
        return level;
    }

    public IActionResult Test()
    {
        // ViewBag.Message = String.Format("Hello{0}.\\ncurrent Date and time:{1}", "Test", DateTime.Now.ToString());

        return View();
    }
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult Save()
    {
        try
        {
            //try save data into database
            Notify("Data saved successfully");
        }
        catch (Exception)
        {

        }
        return RedirectToAction(nameof(Index));
    }
    public IActionResult Delete()
    {
        try
        {
            throw new UnauthorizedAccessException();
        }
        catch (Exception)
        {
            Notify("Could not delete data!", notificationType: NotificationType.error);
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public JsonResult LoginUser(Account data, string password)
    {
        string result = "fail";
        if (data.username == null)
        {
            result = "failuser";
        }
        else if (data.password == null)
        {
            result = "failpass";
        }
        else
        {
            var accounts = _context.account.Where(s => s.username == data.username && s.password == data.password && s.status == "1").FirstOrDefault();

            if (accounts != null)
            {
                if (accounts.status == "1")
                {
                    HttpContext.Session.SetString(SessionUsername, accounts.username);
                    HttpContext.Session.SetString(Sessionrefid, accounts.idref);
                    HttpContext.Session.SetString(SessionFullname, accounts.Fullname);
                    HttpContext.Session.SetString("Fullname", accounts.Fullname);
                    HttpContext.Session.SetString("f_name", accounts.Fullname);
                    HttpContext.Session.SetInt32(SessionGroup, accounts.g_Code);
                    HttpContext.Session.SetInt32("g_code", accounts.g_Code);
                    HttpContext.Session.SetString("s_code", accounts.s_code);
                    HttpContext.Session.SetString("t_code", accounts.idref);
                    HttpContext.Session.SetString("u_name", accounts.username);
                    HttpContext.Session.SetString("s_floor", accounts.s_floor);
                    HttpContext.Session.SetInt32("room_id", accounts.room_id);
                    HttpContext.Session.SetInt32("u_code", accounts.id);
                    if (accounts.g_Code == 1 || accounts.g_Code == 2 || accounts.g_Code == 4)
                    {
                        var sqlt = _context.teacher.Where(x => x.t_Code == accounts.idref).FirstOrDefault();
                        HttpContext.Session.SetInt32("categoryId", Convert.ToInt32(sqlt.categoryId));
                    }

                    var rr = _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).FirstOrDefault();
                    if (rr != null)
                    {
                        HttpContext.Session.SetString("year", rr.s_year);
                        HttpContext.Session.SetString("logo", rr.PhotoUrl);
                        HttpContext.Session.SetString("s_name", rr.s_name);
                        HttpContext.Session.SetInt32("term", rr.term);
                        HttpContext.Session.SetString("lines_code", rr.Token);
                        HttpContext.Session.SetString("alertline", rr.alertline);
                    }
                    if (accounts.g_Code != 1 && accounts.g_Code != 4)
                    {
                        var ll = _context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.level_id == accounts.s_floor).FirstOrDefault();
                        if (ll != null)
                        {
                            HttpContext.Session.SetString("linecode", ll.Token.ToString());
                        }
                    }

                    if (accounts.g_Code == 1 || accounts.g_Code == 2 || accounts.g_Code == 4)
                    {
                        List<teacher> teachers = _context.teacher.Where(x => x.t_Code == accounts.idref).ToList();
                        HttpContext.Session.SetString(SessionPic, teachers[0].PhotoUrl);

                    }
                    if (accounts.g_Code == 5)
                    {
                        var studata = _context.student.Where(x => x.s_code == accounts.idref && x.studentcol == accounts.s_code).FirstOrDefault();
                        HttpContext.Session.SetString(SessionPic, "student/" + studata.PhotoUrl);
                        HttpContext.Session.SetString("idref", accounts.idref);
                        HttpContext.Session.SetString("username", accounts.username);
                    }
                    result = "ok";
                }
                else
                {
                    result = "status";
                }

            }
            else
            {
                result = "no";
            }
        }

        return Json(result);
    }
    [SessionCheck]
    public async Task<IActionResult> accounList(string SearchString, string level, string searchBy, int? page, string sortBy)
    {
        var pageNumber = page ?? 1;
        var pageSize = 10; //Show 10 rows every time

        IQueryable<Account> data;

        data = _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Groupuser);

        return View(data.OrderBy(x => x.id).ToList());
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult accountAdd(int Id)
    {
        ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
        ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), "0"), "level_id", "name");
        var currentType = "";
        ViewBag.GroupData = new SelectList(_context.groupuser.OrderBy(x => x.g_Code).ToList(), "g_Code", "g_Name");
        ViewBag.currentType = currentType;
        return View();
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> accountAdd([Bind("s_code,idref,g_Code,username,password,status,s_floor,room_id,Fullname,")] Account data)
    {
        if (!ModelState.IsValid)
        {
            try
            {
                if (data.s_floor == null)
                {
                    data.s_floor = "0";
                }
                if (data.room_id == null)
                {
                    data.room_id = 0;
                }
                data.s_code = HttpContext.Session.GetString("s_code");
                data.status = "1";
                _context.Add(data);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Notify("มีข้อผิดพลาด " + ex.ToString(), notificationType: NotificationType.error);
            }
        }
        return RedirectToAction("accounList");
    }
    [SessionCheck]
    [HttpGet]
    public async Task<IActionResult> accountEdit(int Id)
    {
        ViewBag.u_coce = HttpContext.Session.GetInt32("g_code").ToString();
        var data = await _context.account.Where(x => x.id == Id).ToListAsync();
        ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString("s_code")), "level_id", "name");
        ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), data[0].s_floor), "name", "name");
        var currentType = data[0].g_Code;
        ViewBag.GroupData = new SelectList(_context.groupuser.OrderBy(x => x.g_Code).ToList(), "g_Code", "g_Name");
        ViewBag.currentType = currentType.ToString();
        var datasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).SingleOrDefaultAsync();
        ViewBag.statusupdatefloor = datasetting.statusupdatefloor;
        return View(_context.account.Find(Id));
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> accountEdit([Bind("id,s_code,idref,g_Code,username,password,status,s_floor,room_id,Fullname,")] Account data)
    {
        if (!ModelState.IsValid)
        {
            _context.Update(data);
            await _context.SaveChangesAsync();

        }
        string url = "";
        if (HttpContext.Session.GetInt32("g_code") == 2)
        {
            url = "index";
        }
        else
        {
            url = "accounList";
        }
        return RedirectToAction(url);
    exit:;
        ViewBag.floor = new SelectList(Getlevel1(HttpContext.Session.GetString(SessionKeyName)), "level_id", "name");
        ViewBag.room = new SelectList(Getlrrom1(HttpContext.Session.GetString(SessionKeyName), "0"), "level_id", "name");
        return View(data);
    }
    [SessionCheck]
    public async Task<IActionResult> DeleteAccount(int? id)
    {
        var datadel = await _context.account.FindAsync(id);
        _context.account.Remove(datadel);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(accounList));

    }
    [SessionCheck]
    [HttpGet]
    public IActionResult ImportFromExcel()
    {
        return View();
    }
    /// <summary>
    /// DownloadExcel
    /// </summary>
    [DisableRequestSizeLimit]
    [HttpPost]
    public async Task<IActionResult> ImportFromExcel(IFormFile formFile, CancellationToken cancellationToken, student data)
    {
        var sqldata = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();

        try
        {
            if (formFile.Length > 0)
            {
                string wwwPath = this._env.WebRootPath;
                string contentPath = this._env.ContentRootPath;
                string path = Path.Combine(this._env.ContentRootPath, "Uploads/excel/2564-2-student-2.xlsx");
                /* if (!Directory.Exists(path))
                 {
                     Directory.CreateDirectory(path);
                 }*/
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
                            var s_code = row.Cell(6).GetString().Trim();
                            if (!string.IsNullOrEmpty(s_code))
                            {
                                var sqlstu = sqldata.FirstOrDefault(x => x.s_code == s_code);
                                if (sqlstu == null)
                                {
                                    try
                                    {
                                        data.studentcol = HttpContext.Session.GetString("s_code");
                                        data.Idcard = row.Cell(3).GetString().Trim();
                                        data.s_code = s_code;
                                        data.year = HttpContext.Session.GetString("year");
                                        data.s_floor = row.Cell(4).GetString().Trim();
                                        data.room_id = int.Parse(row.Cell(5).GetString().Trim());
                                        data.s_number = "";
                                        data.titleId = row.Cell(8).GetString().Trim();
                                        data.s_fname = row.Cell(9).GetString().Trim();
                                        data.s_lname = row.Cell(10).GetString().Trim();
                                        data.s_sex = row.Cell(7).GetString().Trim();
                                        data.s_address = "0"; data.s_district = "0"; data.s_prefecture = ""; data.s_province = "0"; data.s_zipcode = ""; data.s_tel = "";
                                        data.s_staus = "1"; data.PhotoUrl = "no.png";
                                        data.s_parent = "";
                                        data.s_relevant = "";
                                        data.s_telparent = "";

                                        await _context.student.AddAsync(data);
                                        await _context.SaveChangesAsync();
                                    }
                                    catch (Exception ex)
                                    {
                                        // handle or log
                                    }
                                }
                                else
                                {
                                    await _context.student.Where(x => x.s_code == s_code)
                                        .ExecuteUpdateAsync(x => x
                                            .SetProperty(i => i.Idcard, row.Cell(3).GetString().Trim())
                                            .SetProperty(i => i.year, HttpContext.Session.GetString("year"))
                                            .SetProperty(i => i.s_floor, row.Cell(4).GetString().Trim())
                                            .SetProperty(i => i.room_id, int.Parse(row.Cell(5).GetString().Trim()))
                                            .SetProperty(i => i.titleId, row.Cell(8).GetString().Trim())
                                            .SetProperty(i => i.s_fname, row.Cell(9).GetString().Trim())
                                            .SetProperty(i => i.s_lname, row.Cell(10).GetString().Trim())
                                            .SetProperty(i => i.s_parent, row.Cell(25).GetString().Trim() + " " + row.Cell(26).GetString().Trim())
                                            .SetProperty(i => i.s_relevant, row.Cell(28).GetString().Trim())
                                        );
                                }
                            }
                        }

                        await _context.Database.CommitTransactionAsync();
                    }

                }
                Notify("บันทึกข้อมูลเรียบร้อย", notificationType: NotificationType.success);
                return RedirectToAction("studentList");

            }
            else
            {
                Notify("กรุณาเลือกไฟล์ Excel ก่อน", notificationType: NotificationType.error);
                return View(new student());
            }
        }
        catch (Exception ex)
        {
            await _context.Database.RollbackTransactionAsync();
            return new ObjectResult(ex.ToString()) { StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest) };
        }
        return View();
        // return Json("no files were selected !");
    }

    [SessionCheck]
    [HttpGet]
    public IActionResult importtecher()
    {
        return View();
    }
    [DisableRequestSizeLimit]
    [HttpPost]
    public async Task<IActionResult> importtecher(IFormFile formFile, CancellationToken cancellationToken)
    {

        var datatecher = await _context.teacher.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();
        // ExcelPackage.LicenseContext = LicenseContext.Commercial;
        try
        {
            if (formFile.Length > 0)
            {
                string wwwPath = this._env.WebRootPath;
                string contentPath = this._env.ContentRootPath;
                string path = Path.Combine(this._env.ContentRootPath, "Uploads/excel/2564-2-student-2.xlsx");
                /* if (!Directory.Exists(path))
                 {
                     Directory.CreateDirectory(path);
                 }*/
                List<string> uploadedFiles = new List<string>();
                var list = new List<student>();
                if (!Path.GetExtension(formFile.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    Notify("ไฟล์ที่เลือกต้องเป็นนามสสกุล .xls หรือ .xlsx เท่านั้นกรุณาตรวจสอบ", notificationType: NotificationType.error);
                    return View(new teacher());
                }
                using (var stream = new MemoryStream())
                {
                    await formFile.CopyToAsync(stream, cancellationToken);
                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet("Sheet1");
                        var rowCount = worksheet.RangeUsed().RowCount();

                        await _context.Database.BeginTransactionAsync();

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var tt = datatecher.FirstOrDefault(x => x.t_Code == worksheet.Cell(row, 1).GetString().Trim());
                            if (tt == null)
                            {
                                try
                                {
                                    var data = new teacher
                                    {
                                        s_code = HttpContext.Session.GetString("s_code"),
                                        t_Code = worksheet.Cell(row, 1).GetString().Trim(),
                                        categoryId = "",
                                        titleId = worksheet.Cell(row, 5).GetString().Trim() == "ช" ? 3 : 4,
                                        fname = worksheet.Cell(row, 3).GetString().Trim(),
                                        lname = worksheet.Cell(row, 4).GetString().Trim(),
                                        user = worksheet.Cell(row, 1).GetString().Trim(),
                                        pass = "1234",
                                        g_code = "2",
                                        status = "1",
                                        PhotoUrl = "no.png"
                                    };

                                    var account = new Account
                                    {
                                        g_Code = 2,
                                        s_code = HttpContext.Session.GetString("s_code"),
                                        idref = worksheet.Cell(row, 1).GetString().Trim(),
                                        username = worksheet.Cell(row, 1).GetString().Trim(),
                                        password = "1234",
                                        Fullname = worksheet.Cell(row, 3).GetString().Trim() + " " + worksheet.Cell(row, 4).GetString().Trim(),
                                        lastupdate = DateTime.Now,
                                        s_floor = worksheet.Cell(row, 6).GetString().Trim(),
                                        room_id = int.Parse(worksheet.Cell(row, 7).GetString().Trim()),
                                        status = "1"
                                    };

                                    await _context.account.AddAsync(account);
                                    await _context.teacher.AddAsync(data);
                                }
                                catch (Exception ex)
                                {
                                    // Log error if necessary
                                }
                            }
                        }

                        await _context.SaveChangesAsync();
                        await _context.Database.CommitTransactionAsync();
                    }
                }
                Notify("บันทึกข้อมูลเรียบร้อย", notificationType: NotificationType.success);
                return RedirectToAction("teacherList");

            }
            else
            {
                Notify("กรุณาเลือกไฟล์ Excel ก่อน", notificationType: NotificationType.error);
                return View(new student());
            }
        }
        catch (Exception ex)
        {
            return new ObjectResult(ex.ToString()) { StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest) };
            await _context.Database.RollbackTransactionAsync();
        }
        return View();
        // return Json("no files were selected !");
    }
    [SessionCheck]
    public async Task<IActionResult> DownloadFile(string fileName)
    {
        if (string.IsNullOrEmpty(fileName) || fileName == null)
        {
            return Content("File Name is Empty...");
        }

        // get the filePath

        var filePath = Path.Combine(Directory.GetCurrentDirectory(),
            "ServerFiles", fileName);

        // create a memorystream
        var memoryStream = new MemoryStream();

        using (var stream = new FileStream(filePath, FileMode.Open))
        {
            await stream.CopyToAsync(memoryStream);
        }
        // set the position to return the file from
        memoryStream.Position = 0;

        // Get the MIMEType for the File
        var mimeType = (string file) =>
        {
            var mimeTypes = MimeTypes.GetMimeTypes();
            var extension = Path.GetExtension(file).ToLowerInvariant();
            return mimeTypes[extension];
        };

        return File(memoryStream, mimeType(filePath), Path.GetFileName(filePath));
    }
    [HttpGet]
    public IActionResult DownloadFile()
    {
        // Since this is just and example, I am using a local file located inside wwwroot
        // Afterwards file is converted into a stream
        var path = Path.Combine(_env.WebRootPath, "Uploads/Sample.xlsx");
        var fs = new FileStream(path, FileMode.Open);

        // Return the file. A byte array can also be used instead of a stream
        return File(fs, "application/octet-stream", "Sample.xlsx");
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult Importaccount()
    {
        return View();
    }
    [DisableRequestSizeLimit]
    [HttpPost]
    public async Task<IActionResult> Importaccount(IFormFile formFile, CancellationToken cancellationToken)
    {
        // ExcelPackage.LicenseContext = LicenseContext.Commercial;
        try
        {
            if (formFile.Length > 0)
            {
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
                        var rowCount = worksheet.RangeUsed().RowCount(); // Get the row count of used data

                        for (int row = 2; row <= rowCount; row++)
                        {
                            Account data = new Account
                            {
                                s_code = HttpContext.Session.GetString("s_code"),
                                idref = worksheet.Cell(row, 1).GetString().Trim(),
                                Fullname = worksheet.Cell(row, 2).GetString(),
                                g_Code = 3,
                                s_floor = worksheet.Cell(row, 3).GetString().Trim(),
                                room_id = int.Parse(worksheet.Cell(row, 4).GetString().Trim()),
                                username = worksheet.Cell(row, 1).GetString().Trim(),
                                password = worksheet.Cell(row, 1).GetString().Trim(),
                                status = "1"
                            };

                            _context.Add(data);
                            await _context.SaveChangesAsync();
                        }
                    }
                }
                Notify("บันทึกข้อมูลเรียบร้อย", notificationType: NotificationType.success);
                return RedirectToAction("accounList");

            }
            else
            {
                Notify("กรุณาเลือกไฟล์ Excel ก่อน", notificationType: NotificationType.error);
                return View(new student());
            }
        }
        catch (Exception ex)
        {
            return new ObjectResult(ex.ToString()) { StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest) };
        }
        return View();
        // return Json("no files were selected !");
    }
    [SessionCheck]

    public IActionResult checkname(int id, string datepicker)
    {
        ViewData["s_floor"] = HttpContext.Session.GetString("s_floor");
        ViewData["room_id"] = HttpContext.Session.GetInt32("room_id");
        ViewBag.id = id;
        if (datepicker == null)
        {
            ViewBag.datetime = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        }
        else
        {
            ViewBag.datetime = datepicker;
        }

        return View();
    }
    [SessionCheck]
    //ค้นหานักเรียน
    [HttpGet]
    public async Task<IActionResult> checkname(string level, string sortBy, string datepicker, string id, string type, string level1, string room1, string c_code)
    {
        // ViewBag.datetime = datepicker;
        IQueryable<student> data;
        IEnumerable<student> model = null;
        data = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1");

        ViewBag.id = id;
        string dd = "";
        if (datepicker == null)
        {
            ViewBag.datetime = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            dd = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        }
        else
        {
            ViewBag.datetime = datepicker;
            dd = datepicker;
        }
        var result = Convert.ToDateTime(dd, usDtfi);
        if (result > DateTime.Now)
        {
            Notify("วันที่ต้องเป็นวันปัจจุบันหรือน้อยกว่าปัจจุบันเท่านั้นไม่สามารถเช็คล่วงหน้าได้", notificationType: NotificationType.warning);
            ViewBag.datetime = dd;
            ViewBag.id = id;
            return View();
        }

        ViewBag.level_id = level;
        ViewBag.id = id;
        string _level;
        int _room;
        if (type == "1")
        {
            ViewData["s_floor"] = level1;
            ViewData["room_id"] = room1;
            ViewData["c_code"] = c_code;
            _level = level1;
            _room = Convert.ToInt32(room1);
            data = data.Where(x => x.s_floor == _level
                                            && x.room_id == _room);
            ViewData["type"] = type;
        }
        else if (type == "2")
        {
            ViewData["s_floor"] = level1;
            ViewData["room_id"] = room1;
            ViewData["c_code"] = c_code;
            _level = level1;
            _room = Convert.ToInt32(room1);
            ViewData["type"] = type;

            data = data
   .Where(x => x.studentcol == HttpContext.Session.GetString("s_code")
               && x.s_staus == "1"
               && _context.studentgroup.Any(g => g.StudentID == x.s_code && g.GroupID == _room));
        }
        else
        {
            _level = HttpContext.Session.GetString("s_floor");
            _room = Convert.ToInt32(HttpContext.Session.GetInt32("room_id"));
            ViewData["s_floor"] = HttpContext.Session.GetString("s_floor");
            ViewData["room_id"] = HttpContext.Session.GetInt32("room_id");
            ViewData["type"] = "0";
            data = data.Where(x => x.s_floor == _level
                                           && x.room_id == _room);
        }



        // get checkname
        IList<checkname> checkItems = new List<checkname>();
        var checknameData = _context.checkname.Where(x => x.checkdate == dd && x.period == id && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == _level && x.room_id == Convert.ToInt32(_room));

        if (checknameData != null)
        {

            if (checknameData.Count() > 0)
            {
                checkItems = checknameData.ToList();
                ViewBag.saveall = "1";
            }
            else
            {
                var sqlcheckname0 = _context.checkname.Where(x => x.checkdate == dd && x.period == "0" && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == _level && x.room_id == Convert.ToInt32(_room));
                checkItems = sqlcheckname0.ToList();
                ViewBag.saveall = "1";
            }
        }
        else
        {
            var sqlcheckname0 = _context.checkname.Where(x => x.checkdate == dd && x.period == "0" && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == _level && x.room_id == Convert.ToInt32(_room));
            checkItems = sqlcheckname0.ToList();
            ViewBag.saveall = "1";
        }
        ViewBag.CheckName = checkItems;



        // data = _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code")&& x.checkdate==datepicker&& x.period==id);

        // int pageSize = 10;

        var datachk = await _context.checkname.Where(x => x.checkdate == dd && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == _level && x.room_id == Convert.ToInt32(_room)).ToListAsync();
        ViewBag.data = datachk;
        if (id != "0")
        {
            datachk = datachk.Where(x => x.period == id).ToList();
            try
            {
                if (datachk?.Count > 0)
                {
                    var account = await _context.account
                        .Where(x => x.id == Convert.ToInt64(datachk[0].u_code))
                        .FirstOrDefaultAsync();

                    ViewBag.accname = account?.Fullname ?? string.Empty;
                }
                else
                {
                    ViewBag.accname = string.Empty;
                }
            }
            catch
            {
                ViewBag.accname = string.Empty;
            }
        }
        //return View(await PaginatedList<student>.CreateAsync(data, pageNumber ?? 1, pageSize));
        //  ViewBag.level = ;"2";
        // return View(data.ToPagedList(pageNumber, pageSize));
        var datasetting = await _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).FirstOrDefaultAsync();
        if (datasetting.orderByNo == 0)
        {
            data = data.OrderBy(x => x.s_number);
        }
        else if (datasetting.orderByNo == 2)
        {
            data = data.OrderBy(x => x.s_code);
        }
        return View(data.ToList());
        //   return View(await PaginatedList<teacher>.CreateAsync(scn.AsNoTracking(), pageNumber ?? 1, pageSize)); ;
        // return View(await _context.category.ToListAsync());
    }
    public async Task<IActionResult> InsertCheckname([FromBody] List<checkname> data)
    {

        string statusck = data[0].s_year;
        int countN = 1;
        int Pcheck = (int)Convert.ToInt64(data[0].period);
        int insertedRecords = 0;
        if (statusck == "1")
        {
            countN = 2;
        }
        string[] startdate;
        startdate = data[0].checkdate.ToString().Split('/');
        DateTime startDateNow = new DateTime(Convert.ToInt16(startdate[2]), Convert.ToInt16(startdate[1]),
                Convert.ToInt16(startdate[0]));
        if (startDateNow.Year > 2500)
        {
            startDateNow = startDateNow.AddYears(-543);
        }
        if (Pcheck != 0)
        {
            int g_code = (int)HttpContext.Session.GetInt32("g_code");
            if (g_code != 3)
            {
                var datap = await _context.period.AsNoTracking()
            .Where(x => x.subject_id == data[0].c_code &&
                        x.year == HttpContext.Session.GetString("year") &&
                        x.term == HttpContext.Session.GetInt32("term") &&
                        x.s_floor == data[0].s_floor &&
                        x.room_id == data[0].room_id)
            .Include(x => x.Teacher)
                .ThenInclude(t => t.Account.Where(a => a.id == Convert.ToInt16(data[0].u_code)))
            .ToListAsync();

                if (datap == null || !datap.Any())
                {
                    return Json(new { success = false, message = "ไม่พบข้อมูลในระบบ กรุณาตรวจสอบข้อมูลอีกครั้ง" });
                }

                string today = _Dayof.genDay(startDateNow);
                var checkdate = datap.FirstOrDefault(x => x.period_day == today && x.period_id == Pcheck);

                if (checkdate == null)
                {
                    var msg = new StringBuilder();
                    foreach (var dr in datap)
                    {
                        msg.Append($" วัน{dr.period_day} คาบ {dr.period_id}");
                    }
                    return Json(new { success = false, message = $"เนื่องจากวันที่ท่านเช็คคือวัน {today} คาบที่ {Pcheck} แต่รหัสวิชา {data[0].c_code} นี้ {data[0].s_floor} ห้อง {data[0].room_id} ที่ท่านลงทะเบียนไว้คือ {msg.ToString()} กรุณาตรวจสอบข้อมูลใหม่อีกครั้ง" });
                }
                else if (statusck == "1")
                {
                    var nextPeriodId = Pcheck + 1;
                    var checkdate1 = datap.FirstOrDefault(x => x.period_day == today && x.period_id == nextPeriodId);

                    if (checkdate1 == null)
                    {
                        var msg = new StringBuilder();
                        foreach (var dr in datap)
                        {
                            msg.Append($" วัน{dr.period_day} คาบ {dr.period_id}");
                        }
                        return Json(new { success = false, message = $"เนื่องจากวันที่ท่านเช็คคือวัน {today} คาบที่ {nextPeriodId} แต่รหัสวิชา {data[0].c_code} นี้ {data[0].s_floor} ห้อง {data[0].room_id} ที่ท่านลงทะเบียนไว้คือ {msg.ToString()} กรุณาตรวจสอบข้อมูลใหม่อีกครั้ง" });
                    }
                }
            }

        }
        var scoredata = await _context.typebehavior.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();
        decimal b1 = 0, b2 = 0, b3 = 0;
        // b1 =  _context.typebehavior.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.name == "สาย").First().score;
        try
        {

            var sak = scoredata.FirstOrDefault(x => x.name == "สาย");
            var sad = scoredata.FirstOrDefault(x => x.name == "ขาด");
            var ni = scoredata.FirstOrDefault(x => x.name == "หนี");

            b1 = sak?.score ?? 0;
            b2 = sad?.score ?? 0;
            b3 = ni?.score ?? 0;
            if (sak == null) _logger.LogWarning("ไม่พบข้อมูลพฤติกรรม 'สาย'");
            if (sad == null) _logger.LogWarning("ไม่พบข้อมูลพฤติกรรม 'ขาด'");
            if (ni == null) _logger.LogWarning("ไม่พบข้อมูลพฤติกรรม 'หนี'");

        }
        catch
        {

        }
        if (data[0].s_floor == "กิจกรรม")
        {
            string msg = "";
            var studentsInGroup = await _context.student
                .Include(x => x.Room)
                .Where(x => x.studentcol == HttpContext.Session.GetString("s_code")
                            && x.s_staus == "1"
                            && _context.studentgroup.Any(g => g.StudentID == x.s_code && g.GroupID == data[0].room_id))
                .AsNoTracking()
                .ToListAsync();

            foreach (var dr in data)
            {
                var datastudents = studentsInGroup.Where(x => x.s_code == dr.s_code).FirstOrDefault();
                var existingRecord = await _context.checkname
        .FirstOrDefaultAsync(cn =>
            cn.s_code == dr.s_code &&
            cn.checkdate == dr.checkdate &&
            cn.period == dr.period &&
            cn.s_floor == dr.s_floor &&
            cn.room_id == dr.room_id &&
            cn.s_year == HttpContext.Session.GetString("year") &&
            cn.term == HttpContext.Session.GetInt32("term"));

                var attendanceRecord = new checkname
                {
                    c_id = null, // หรือกำหนดตามต้องการ
                    s_code = dr.s_code,
                    checkdate = dr.checkdate, // วันที่เช็คชื่อ
                    period = dr.period, // คาบเรียน
                    s_year = HttpContext.Session.GetString("year"),
                    term = HttpContext.Session.GetInt32("term"),
                    checkdate1 = startDateNow,
                    c1 = dr.c1, // สถานะการเช็คชื่อ
                    u_code = HttpContext.Session.GetInt32("u_code").ToString(), // รหัสผู้ใช้
                    ss_code = HttpContext.Session.GetString("s_code"), // รหัสโรงเรียน
                    s_floor = dr.s_floor,
                    room_id = dr.room_id,
                    c_code = dr.c_code,
                    status = "1", // หรือสถานะอื่นตามต้องการ
                    lastupdate = DateTime.Now
                };

                if (existingRecord != null)
                {
                    // อัปเดตข้อมูลที่มีอยู่
                    existingRecord.c1 = dr.c1;
                    existingRecord.lastupdate = DateTime.Now;
                    //  _context.checkname.Update(existingRecord);
                    await _context.checkname.Where(x => x.c_id == existingRecord.c_id)
                          .ExecuteUpdateAsync(x => x.SetProperty(x => x.c1, dr.c1)
                          .SetProperty(x => x.lastupdate, DateTime.Now)
                          .SetProperty(x => x.u_code, HttpContext.Session.GetInt32("u_code").ToString())
                          .SetProperty(x => x.c_code, dr.c_code)
                          );
                    await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == existingRecord.s_code &&
                    x.period == existingRecord.period && x.checkdate == existingRecord.checkdate && x.s_year == HttpContext.Session.GetString("year") &&
                    x.term == HttpContext.Session.GetInt32("term")
                    )
                        .ExecuteDeleteAsync()
                        ;
                    msg += "แก้ไข";
                }
                else
                {
                    // เพิ่มข้อมูลเช็คชื่อ
                    await _context.checkname.AddAsync(attendanceRecord);

                }
                string behaviorTitle = attendanceRecord.c1 switch
                {
                    "1" => "การมาเรียน",
                    "2" => "การขาดเรียน",
                    "3" => "การลาเรียน",
                    "4" => "การมาสาย",
                    "5" => "การหนีเรียน",
                    "6" => "กิจกรรม",
                    "7" => "ติดโควิด",
                    "8" => "วันหยุด",
                    _ => "พฤติกรรม"
                };

                decimal scorePenalty = attendanceRecord.c1 switch
                {
                    "2" => b2,  // ขาด
                    "4" => b1,  // มาสาย
                    "5" => b3, // หนี
                    _ => 0
                };
                // ถ้านักเรียน ขาด/หนี/สาย ให้ตัดคะแนน
                if (attendanceRecord.c1 == "2" || attendanceRecord.c1 == "4" || attendanceRecord.c1 == "5")
                {

                    var behaviorRecord = new behavior
                    {
                        ss_code = HttpContext.Session.GetString("s_code"), // รหัสโรงเรียน
                        s_code = dr.s_code,
                        s_year = HttpContext.Session.GetString("year"),
                        term = HttpContext.Session.GetInt32("term"),
                        checkdate1 = startDateNow,
                        checkdate = dr.checkdate,
                        s_floor = datastudents.s_floor,
                        room_id = datastudents.room_id,
                        period = dr.period,
                        c1 = attendanceRecord.c1,
                        titlebehavior = $"{behaviorTitle}", // หัวข้อพฤติกรรม
                        textbehavior = $"สถานะ {behaviorTitle} ในคาบที่ {attendanceRecord.period}",
                        score = scorePenalty, // คะแนนที่ถูกตัด
                        u_id = (int)HttpContext.Session.GetInt32("u_code"),
                        status = "1",
                        lastupdate = DateTime.Now
                    };

                    // เพิ่มข้อมูลพฤติกรรม
                    await _context.behavior.AddAsync(behaviorRecord);

                    // แจ้งเตือนผ่านไลน์
                    var lineMessage = $"🔔 แจ้งเตือน {msg}\n"
                                    + $"นักเรียน: {datastudents.s_fname} {datastudents.s_lname}\n"
                                    + $"สถานะ: {behaviorTitle}\n"
                                    + $"คาบที่: {attendanceRecord.period}\n"
                                    + $"คะแนนถูกตัด: {behaviorRecord.score}";
                    //  await _LineAlert.lineNotify(lineMessage, datastudents.Room.token); // LineToken ของห้อง
                    // await _LineAlert.lineNotify(lineMessage, linecode);
                    await _telegramAlert.SendMessageAsync(lineMessage, datastudents.Room.botToken, datastudents.Room.chatId);

                }
                var lineMessage1 = $"🔔 แจ้งเตือนการเช็คชื่อ {msg}\n"
                                    + $"นักเรียน: {datastudents.s_fname} {datastudents.s_lname}\n"
                                    + $"สถานะ: {attendanceRecord.c1}\n"
                                    + $"คาบที่: {attendanceRecord.period}\n"
                                    + $"วันที่: {attendanceRecord.checkdate}\n"
                                    + $"สถานะ: {behaviorTitle}";
                //await _LineAlert.lineNotify(lineMessage1, datastudents.Room.token); // LineToken ของห้อง
                //await _LineAlert.lineNotify(lineMessage1, linecode);
                await _telegramAlert.SendMessageAsync(lineMessage1, datastudents.Room.botToken, datastudents.Room.chatId);
            }

            // บันทึกข้อมูลทั้งหมดลงฐานข้อมูล
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "บันทึกข้อมูลเรียบร้อย" });

        }

        for (int xx = 1; xx <= countN; xx++)
        {
            await _context.Database.BeginTransactionAsync();
            insertedRecords = 0;
            string level = "";
            string room = "";

            string datanow = "";
            string cc1 = "";
            string ccc1 = "";
            int m1 = 0;
            int m2 = 0;
            int m3 = 0;
            int m4 = 0;
            int m5 = 0;
            int m6 = 0;
            int m7 = 0;
            int m8 = 0;

            int m11 = 0;
            int m22 = 0;

            string stuname2 = "";
            string stuname3 = "";
            string stuname4 = ""; string stuname5 = ""; string stuname6 = ""; string stuname7 = ""; string stuname8 = ""; string stuname11 = ""; string stuname22 = "";
            IList<checkname> checkItems = new List<checkname>();




            //เช็คนักเรียน
            IList<student> checkstudents = new List<student>();
            checkstudents = await _context.student.Where(x => x.s_floor == data[0].s_floor && x.room_id == data[0].room_id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").AsNoTracking().ToListAsync();


            //เช็คชื่อ
            var cnCheckname = await _context.checkname.Where(x => x.checkdate == data[0].checkdate && x.s_floor == data[0].s_floor && x.room_id == data[0].room_id && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking().ToListAsync();

            //เช็คพฤติกรรม
            var sqlbehavior = await _context.behavior.AsNoTracking().Where(x => x.checkdate == data[0].checkdate && x.s_floor == data[0].s_floor && x.room_id == data[0].room_id && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).AsNoTracking().ToListAsync();

            //lineห้อง
            var datalineroom = await _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.level_id == data[0].s_floor && x.name == data[0].room_id.ToString()).AsNoTracking().FirstAsync();

            // 1. เตรียม key ที่จะใช้ตรวจสอบความซ้ำ
            var inputKeys = data.Select(x => new
            {
                s_code = x.s_code.Trim(),
                checkdate = x.checkdate,
                period = Pcheck.ToString()
            }).ToList();
            var keys = inputKeys.Select(x => new { x.s_code, x.checkdate, x.period }).ToList();

            // 2. ดึงข้อมูลจาก DB ที่ซ้ำกับข้อมูลใหม่
            var sessionSsCode = HttpContext.Session.GetString("s_code");
            IQueryable<checkname> query = _context.checkname.Where(cn => false); // เริ่มต้นด้วย false

            foreach (var input in inputKeys)
            {
                var s_code = input.s_code;
                var checkdate = input.checkdate;
                var period = input.period;

                query = query
                    .Union(_context.checkname.Where(cn =>
                        cn.s_code == s_code &&
                        cn.checkdate == checkdate &&
                        cn.period == period &&
                        cn.ss_code == sessionSsCode));
            }

            /*var duplicates = await query.ToListAsync();
            // 3. ลบข้อมูลที่ซ้ำก่อน
            if (duplicates.Any())
            {
                _context.checkname.RemoveRange(duplicates);
                await _context.SaveChangesAsync();
            }
            */
            foreach (var item in data)
            {

                ///ตัดคะแนนความประพฤติ
                ///
                behavior behavior = new behavior();


                behavior.checkdate = item.checkdate;
                behavior.checkdate1 = Convert.ToDateTime(item.checkdate, usDtfi);
                behavior.s_floor = item.s_floor;
                behavior.room_id = item.room_id;
                behavior.ss_code = HttpContext.Session.GetString("s_code");
                behavior.s_code = item.s_code;
                behavior.period = Pcheck.ToString();
                behavior.s_year = HttpContext.Session.GetString("year");
                behavior.term = HttpContext.Session.GetInt32("term");
                behavior.u_id = (int)HttpContext.Session.GetInt32("u_code");
                behavior.status = "1";
                behavior.lastupdate = DateTime.Now;
                behavior.c1 = item.c1;



                var sqlb = sqlbehavior.FirstOrDefault(x => x.checkdate == item.checkdate && x.period == Pcheck.ToString() && x.s_code == item.s_code && x.s_floor == item.s_floor && x.room_id == item.room_id && x.ss_code == HttpContext.Session.GetString("s_code"));
                if (sqlb != null)
                {
                    if (sqlb.c1 == "2" || sqlb.c1 == "4" || sqlb.c1 == "5")
                    {
                        await _context.behavior.Where(x => x.checkdate == item.checkdate && x.period == Pcheck.ToString() && x.s_code == item.s_code && x.s_floor == item.s_floor && x.room_id == item.room_id && x.ss_code == HttpContext.Session.GetString("s_code")).AsNoTracking()
                        .ExecuteDeleteAsync();
                    }

                    // _context.behavior.Remove(sqlb);
                    //await _context.SaveChangesAsync();
                }


                ccc1 = item.c1;
                datanow = item.checkdate;
                if (item.period == "0")
                {

                    cc1 = "คาบเข้าแถว";
                    if (item.c1 == "2")
                    {
                        behavior.titlebehavior = "ขาดเรียน";
                        behavior.textbehavior = "ขาดเรียน โดยไม่ทราบสาเหตุ วันที่" + item.checkdate;
                        behavior.score = b2;
                        _context.behavior.Add(behavior);
                        //  await _context.SaveChangesAsync();
                    }
                    else if (item.c1 == "4")
                    {
                        behavior.titlebehavior = "มาสาย";
                        behavior.textbehavior = "มาสาย วันที่" + item.checkdate + cc1;
                        behavior.score = b1;
                        _context.behavior.Add(behavior);
                        //  await _context.SaveChangesAsync();
                    }
                    else if (item.c1 == "5")
                    {
                        behavior.titlebehavior = "หนี";
                        behavior.textbehavior = "หนี วันที่" + item.checkdate + cc1;
                        behavior.score = b3;
                        _context.behavior.Add(behavior);
                        //  await _context.SaveChangesAsync();
                    }

                }
                else
                {
                    cc1 = "คาบ " + Pcheck.ToString();
                    if (item.c1 == "4")
                    {
                        behavior.titlebehavior = "มาสาย";
                        behavior.textbehavior = "มาสาย วันที่" + item.checkdate + cc1;
                        behavior.score = b1;
                        _context.behavior.Add(behavior);
                        // await _context.SaveChangesAsync();
                    }
                    else if (item.c1 == "5")
                    {
                        behavior.titlebehavior = "หนี";
                        behavior.textbehavior = "หนี วันที่" + item.checkdate + cc1;
                        behavior.score = b3;
                        _context.behavior.Add(behavior);
                        // await _context.SaveChangesAsync();
                    }
                }
                // IList<student> checkstudents = new List<student>();
                // checkstudents = await _context.student.Where(x => x.s_code == item.s_code && x.studentcol == HttpContext.Session.GetString("s_code")).ToListAsync();

                var checkstudentsd = checkstudents.Where(x => x.s_code == item.s_code && x.s_staus == "1").First();
                if (item.c1 == "1")
                {
                    m1 += 1;
                }
                else if (item.c1 == "2")
                {
                    m2 += 1;
                    stuname2 += " " + checkstudentsd.s_code + "" + checkstudentsd.titleId + "" + checkstudentsd.s_fname + " " + checkstudentsd.s_lname;

                }
                else if (item.c1 == "3")
                {
                    m3 += 1;
                    stuname3 += " " + checkstudentsd.s_code + "" + checkstudentsd.titleId + "" + checkstudentsd.s_fname + " " + checkstudentsd.s_lname;
                }
                else if (item.c1 == "4")
                {
                    m4 += 1;
                    stuname4 += " " + checkstudentsd.s_code + "" + checkstudentsd.titleId + "" + checkstudentsd.s_fname + " " + checkstudentsd.s_lname;
                }
                else if (item.c1 == "5")
                {
                    m5 += 1;
                    stuname5 += " " + checkstudentsd.s_code + "" + checkstudentsd.titleId + "" + checkstudentsd.s_fname + " " + checkstudentsd.s_lname;
                }
                else if (item.c1 == "6")
                {
                    m6 += 1;
                    stuname6 += " " + checkstudentsd.s_code + "" + checkstudentsd.titleId + "" + checkstudentsd.s_fname + " " + checkstudentsd.s_lname;
                }
                else if (item.c1 == "7")
                {
                    m7 += 1;
                    stuname7 += " " + checkstudentsd.s_code + "" + checkstudentsd.titleId + "" + checkstudentsd.s_fname + " " + checkstudentsd.s_lname;
                }
                else if (item.c1 == "8")
                {
                    m8 += 1;
                    stuname8 += " " + checkstudentsd.s_code + "" + checkstudentsd.titleId + "" + checkstudentsd.s_fname + " " + checkstudentsd.s_lname;
                }
                else if (item.c1 == "11")
                {
                    m11 += 1;
                    //stuname8 += " " + checkstudentsd.s_code + "" + checkstudentsd.titleId + "" + checkstudentsd.s_fname + " " + checkstudentsd.s_lname;
                }
                else if (item.c1 == "22")
                {
                    m22 += 1;
                    stuname22 += " " + checkstudentsd.s_code + "" + checkstudentsd.titleId + "" + checkstudentsd.s_fname + " " + checkstudentsd.s_lname;
                }
                checkname checkname = new checkname();
                insertedRecords += 1;
                try
                {
                    var cn0 = cnCheckname.SingleOrDefault(x => x.c1 == "2" && x.period == "0" && x.checkdate == item.checkdate && x.s_floor == item.s_floor && x.room_id == item.room_id && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_code == item.s_code && x.ss_code == HttpContext.Session.GetString("s_code"));
                    if (cn0 != null)
                    {
                        if (item.c1 == "1" || item.c1 == "4" || item.c1 == "5")
                        {
                            cn0.c1 = "4";
                            _context.checkname.Update(cn0);
                            //  await _context.SaveChangesAsync();

                            var sqlbb = sqlbehavior.FirstOrDefault(x => x.checkdate == item.checkdate && x.period == "0" && x.s_code == item.s_code && x.s_floor == item.s_floor && x.room_id == item.room_id && x.ss_code == HttpContext.Session.GetString("s_code") && x.c1 == "2");
                            if (sqlbb != null)
                            {
                                sqlbb.titlebehavior = "มาสาย";
                                sqlbb.textbehavior = "มาสาย วันที่" + item.checkdate + "คาบเข้าแถว";
                                sqlbb.score = b1;
                                sqlbb.c1 = "4";
                                sqlbb.lastupdate = DateTime.Now;
                                _context.Update(sqlbb);
                                // await _context.SaveChangesAsync();
                            }

                        }
                    }


                    //Task.Delay(100).Wait();
                    //  checkItems =  _context.checkname.Where(w => w.s_code == item.s_code && w.checkdate == item.checkdate && w.period == item.period && w.ss_code == HttpContext.Session.GetString("s_code")).ToList();
                    var checkItems1 = cnCheckname.SingleOrDefault(w => w.s_code == item.s_code && w.checkdate == item.checkdate && w.period == Pcheck.ToString() && w.ss_code == HttpContext.Session.GetString("s_code"));
                    if (checkItems1 == null)
                    {
                        checkname.s_floor = item.s_floor;
                        checkname.room_id = item.room_id;
                        checkname.period = Pcheck.ToString();
                        checkname.s_code = item.s_code.Trim();
                        checkname.checkdate = item.checkdate;
                        checkname.c1 = item.c1;
                        checkname.c_code = item.c_code;
                        checkname.checkdate1 = startDateNow;
                        checkname.ss_code = HttpContext.Session.GetString("s_code");
                        checkname.u_code = HttpContext.Session.GetInt32("u_code").ToString();
                        checkname.s_year = HttpContext.Session.GetString("year");
                        checkname.term = HttpContext.Session.GetInt32("term");
                        checkname.status = "1";
                        await _context.AddRangeAsync(checkname);
                        //  await _context.SaveChangesAsync();

                    }
                    else
                    {
                        await _context.checkname.Where(x => x.c_id == checkItems1.c_id)
                            .ExecuteUpdateAsync(i => i.SetProperty(y => y.c1, item.c1)
                            .SetProperty(y => y.c_code, item.c_code)
                            .SetProperty(y => y.u_code, HttpContext.Session.GetInt32("u_code").ToString())
                            .SetProperty(y => y.checkdate1, startDateNow)
                            );

                        //_context.Update(checkname);
                        //  await _context.SaveChangesAsync();
                    }
                    // 5. บันทึกข้อมูลทั้งหมด

                }
                catch (Exception ex)
                {

                }

            }
            try
            {
                await _context.SaveChangesAsync();
                await _context.Database.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _context.Database.RollbackTransactionAsync();

                Notify("เกิดข้อผิดพลาด: " + ex.Message, notificationType: NotificationType.error);
                Console.WriteLine("Error: " + ex);
                throw;
            }
            level = data[0].s_floor;
            room = data[0].room_id.ToString();

            string msgline = "" + HttpContext.Session.GetString("s_name") + " วันที่ :" + datanow + " " + cc1 + " " + HttpContext.Session.GetString("Fullname") + " เช็คชื่อนักเรียนชั้น" + checkstudents[0].s_floor + " ห้อง " + checkstudents[0].room_id;
            msgline += "จำนวนนักเรียนทั้งหมด" + insertedRecords.ToString() + "คน ";
            if (m1 > 0)
            {
                msgline += "มา " + m1 + "คน ";
            }
            if (m2 > 0)
            {
                msgline += " ขาด " + m2 + "คน คือ" + stuname2;
            }
            if (m3 > 0)
            {
                msgline += " ลา " + m3 + "คน คือ" + stuname3;
            }
            if (m4 > 0)
            {
                msgline += " มาสาย " + m4 + "คน คือ" + stuname4;
            }
            if (m5 > 0)
            {
                // เตรียมค่าจาก Session ไว้ใช้งานหลายจุด
                var s_code = HttpContext.Session.GetString("s_code");
                var year = HttpContext.Session.GetString("year");
                var term = HttpContext.Session.GetInt32("term");
                var alertline = HttpContext.Session.GetString("alertline");

                // สร้างข้อความแจ้งเตือนหลัก
                string msgline_ = $"📚 *รายงานการหนีเรียน*\n";
                msgline_ += $"👥 ชั้น {level} ห้อง {room}\n";
                msgline_ += $"🚫 พบการหนีเรียน {m5} คน\n";
                msgline_ += $"🧑‍🎓 รายชื่อ: {stuname5}\n";

                // ดึงข้อมูลรายวิชา
                var subjectInfo = await _context.period
                    .Where(x => x.s_floor == level
                                && x.room_id == Convert.ToInt32(room)
                                && x.year == year
                                && x.term == term
                                && x.s_code == s_code
                                && x.subject_id == data[0].c_code)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (subjectInfo != null)
                {
                    msgline_ += $"📖 รายวิชา: {subjectInfo.subject_name}\n";
                    msgline_ += $"👨‍🏫 ครูผู้สอน: {subjectInfo.teacher_name}\n";
                }
                else
                {
                    msgline_ += $"🕘 คาบเข้าแถว\n";
                }

                // ดึงข้อมูลครูที่ปรึกษา
                var advisors = await _context.account
                    .Where(x => x.s_floor == level
                                && x.room_id == Convert.ToInt32(room)
                                && x.s_code == s_code
                                && x.g_Code == 2)
                    .AsNoTracking()
                    .ToListAsync();

                if (advisors.Any())
                {
                    msgline_ += $"👩‍🏫 ครูที่ปรึกษา: {string.Join(", ", advisors.Select(a => a.Fullname))}\n";
                }

                // ส่งข้อความไปยังห้องเรียน
                await _telegramAlert.SendMessageAsync(msgline_, datalineroom.botToken, datalineroom.chatId);

                // ถ้าระบบเปิดแจ้งเตือนซ้ำไปยังกลุ่มหลัก
                if (alertline == "1")
                {
                    var setting = await _context.systemsetting
                        .FirstOrDefaultAsync(x => x.s_code == s_code);

                    if (setting != null)
                    {
                        await _telegramAlert.SendMessageAsync(msgline_, setting.botToken, setting.chatId);
                    }
                }

            }
            if (m6 > 0)
            {
                msgline += " กิจกรรม " + m6 + "คน คือ" + stuname6;
            }
            if (m7 > 0)
            {
                msgline += " ติดโควิด " + m7 + "คน คือ" + stuname7;
            }
            if (m8 > 0)
            {
                msgline += " วันหยุด " + m8 + "คน คือ" + stuname8;
            }
            if (m11 > 0)
            {
                msgline += " สแกนกลับบ้าน " + m11 + "คน คือ" + stuname11;
            }
            if (m22 > 0)
            {
                msgline += " ยังไม่ได้สแกนกลับบ้าน " + m22 + "คน คือ" + stuname22;
            }
            // _LineAlert.lineNotify(msgline, HttpContext.Session.GetString("linecode"));
            // _LineAlert.lineNotify(msgline, linecode);
            //  _LineAlert.lineNotify(msgline, datalineroom.token);
            await _telegramAlert.SendMessageAsync(msgline, botTokenAdmin, chatIdAdmin);
            await _telegramAlert.SendMessageAsync(msgline, datalineroom.botToken, datalineroom.chatId);
            ////ส่งไลน์รายห้อง
            ///
            Pcheck += 1;
        }
        return Json(new { success = true, message = "บันทึกข้อมูลเรียบร้อย" });

    }
    private string ExtractDuplicateKey(string message)
    {
        var pattern = @"Duplicate entry '([^']+)'";
        var match = System.Text.RegularExpressions.Regex.Match(message, pattern);
        if (match.Success)
        {
            return match.Groups[1].Value;
        }
        return null;
    }
    public async Task<IActionResult> DetailsRoom(int id)
    {
        var data = await _context.room.Where(x => x.id == id).FirstOrDefaultAsync();
        string msgline = $"ทดสอบการส่งข้อความไปของ {data.level_id}/{data.name}";
        await _telegramAlert.SendMessageAsync(msgline, data.botToken, data.chatId);

        // ดำเนินการอื่น ๆ ตามปกติ
        return View("");
    }
    [HttpPost]
    public async Task<IActionResult> SendTelegramMessage(int id)
    {
        try
        {
            var data = await _context.room.Where(x => x.id == id).FirstOrDefaultAsync();
            string msgline = $"ทดสอบการส่งข้อความไปของ {data.level_id}/{data.name}";
            await _telegramAlert.SendMessageAsync(msgline, data.botToken, data.chatId);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.ToString() });
        }
        return Json("");

    }
    public async Task<IActionResult> DeleteCheckname([FromBody] List<checkname> data)
    {
        int insertedRecords = 0;
        await _context.checkname.Where(x => x.s_floor == data[0].s_floor && x.room_id == data[0].room_id && x.checkdate == data[0].checkdate && x.period == data[0].period && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.ss_code == HttpContext.Session.GetString("s_code"))
             .ExecuteDeleteAsync();
        return Json(insertedRecords);
    }
    [SessionCheck]
    //ค้นหานักเรียน
    public async Task<IActionResult> checknamelist(string SearchString, string datepickerstart, string datepickerend, string period, string level, string room, string c1)
    {

        var currentType = period;
        ViewBag.contentData = new SelectList(_context.tutorial.Where(x => x.ss_code == HttpContext.Session.GetString("s_code")).ToList(), "period_id", "period_name");
        ViewBag.currentType = currentType;

        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = level;

        ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
        ViewBag.currentTyperoom = Convert.ToInt32(room);
        //  startdate = "12/05/2565";
        // enddate = "13/05/2565";
        System.DateTime sdate = Convert.ToDateTime(datepickerstart, usDtfi);
        System.DateTime edate = Convert.ToDateTime(datepickerend, usDtfi);
        ViewBag.period = period;

        List<SelectListItem> contentData = new List<SelectListItem>();
        contentData.Add(new SelectListItem
        {
            Text = "มา",
            Value = "1",
        });

        contentData.Add(new SelectListItem
        {
            Text = "ขาด",
            Value = "2",
        });
        contentData.Add(new SelectListItem
        {
            Text = "ลา",
            Value = "3",
        });
        contentData.Add(new SelectListItem
        {
            Text = "มาสาย",
            Value = "4",
        });
        contentData.Add(new SelectListItem
        {
            Text = "หนี",
            Value = "5",
        });
        contentData.Add(new SelectListItem
        {
            Text = "กิจกรรม",
            Value = "6",
        });
        contentData.Add(new SelectListItem
        {
            Text = "ติดโควิด",
            Value = "7",
        });
        ViewBag.c1Data = contentData;
        ViewBag.currentTypec1 = c1;
        if (datepickerstart == null)
        {
            ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        }
        else
        {
            ViewBag.datetimesatrt = datepickerstart;
        }
        if (datepickerend == null)
        {
            ViewBag.datepickerend = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        }
        else
        {
            ViewBag.datepickerend = datepickerend;
        }

        IQueryable<checkname> data;
        var sqldata = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).Include(x => x.Student).ToListAsync();
        if (datepickerstart != "")
        {
            if (datepickerend != "")
            {

                if (period == null)
                {
                    data = _context.checkname.Include(x => x.Student).Where(x => x.checkdate1 >= sdate && x.checkdate1 <= edate);
                    // await sqldata.Where(x => x.checkdate1 >= sdate && x.checkdate1 <= edate);
                }
                else
                {
                    data = _context.checkname.Include(x => x.Student).Where(x => x.checkdate1 >= sdate && x.checkdate1 <= edate && x.period == period);

                }
            }
            else
            {
                Notify("กรุณาเลือกวันที่สิ้นสุดด้วย", notificationType: NotificationType.error);
                return View();
            }
        }
        else
        {
            data = _context.checkname.Include(x => x.Student);
        }
        if (level != null)
        {
            data = data.Where(x => x.s_floor == level);
        }
        if (room != null)
        {
            data = data.Where(x => x.room_id == Convert.ToInt32(room));
        }
        if (c1 != null)
        {
            data = data.Where(x => x.c1 == c1);
        }
        data = data.Where(x => x.term == HttpContext.Session.GetInt32("term") && x.s_year == HttpContext.Session.GetString("year") && x.ss_code == HttpContext.Session.GetString("s_code"));
        data = data.OrderBy(x => x.s_code);
        return View(data.OrderBy(x => x.period).ToList());
    }
    [SessionCheck]
    //ค้นหานักเรียน
    public async Task<IActionResult> reportstudentsdate(string SearchString, string datepickerstart, string datepickerend, string period, string level, string room, string c1)
    {
        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = level;
        if (datepickerstart == null)
        {
            ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            datepickerstart = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        }
        else
        {
            ViewBag.datetimesatrt = datepickerstart;
        }
        // get checkname
        IList<checkname> checkItems = new List<checkname>();
        var checknameData = _context.checkname.Where(x => x.checkdate == datepickerstart && x.ss_code == HttpContext.Session.GetString("s_code") && x.term == HttpContext.Session.GetInt32("term") && x.s_year == HttpContext.Session.GetString("year"));
        if (checknameData != null)
        {
            checkItems = checknameData.ToList();
        }
        ViewBag.CheckName = checkItems;

        IQueryable<room> data;
        data = _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code"));
        if (level != null)
        {
            data = data.Where(x => x.level_id == level);
        }

        return View(data.OrderBy(x => x.id).ToList());
    }
    public async Task<IActionResult> sendaccount(string idref)
    {
        decimal b = Convert.ToInt64(idref.Replace("-", ""));
        var a = _Dayof.IDPerson(b);
        if (a == true)
        {
            int i = _context.account.Count(x => x.idref == idref);
            if (i == 1)
            {
                return Json(new { success = true, responseText = "รหัส " + idref + " นี้มีการใช้งานแล้วกรุณาตรวจสอบ" });
            }
            else
            {
                return Json(new { success = false, responseText = "The attached file is not supported." });
            }
        }
        else
        {
            return Json(new { success = true, responseText = "เลขบัตรประชาชนไม่ถูกต้องกรุณาตรวจสอบ" });
        }
    }
    public async Task<IActionResult> sendastudentsIdcard(string idref)
    {
        decimal b = Convert.ToInt64(idref.Replace("-", ""));
        var a = _Dayof.IDPerson(b);
        if (a == true)
        {
            int i = _context.student.Count(x => x.Idcard == idref && x.s_staus == "1");
            if (i == 1)
            {
                return Json(new { success = true, responseText = "รหัส " + idref + " นี้มีการใช้งานแล้วกรุณาตรวจสอบ" });
            }
            else
            {
                return Json(new { success = false, responseText = "The attached file is not supported." });
            }
        }
        else
        {
            return Json(new { success = true, responseText = "เลขบัตรประชาชนไม่ถูกต้องกรุณาตรวจสอบ" });
        }
    }
    public async Task<IActionResult> checkidcard(string idref)
    {
        decimal b = Convert.ToInt64(idref.Replace("-", ""));
        var a = _Dayof.IDPerson(b);
        if (a == false)
        {
            return Json(new { success = true, responseText = "เลขบัตรประชาชนไม่ถูกต้องกรุณาตรวจสอบ" });
        }
        else
        {
            return Json(new { success = false, responseText = "รหัส " + idref + " นี้มีการใช้งานแล้วกรุณาตรวจสอบ" });
        }

    }
    public async Task<IActionResult> sendatausername(string username)
    {
        int i = _context.account.Count(x => x.username == username);
        if (i == 1)
        {
            return Json(new { success = true, responseText = "username " + username + " นี้มีการใช้งานแล้วกรุณาตรวจสอบ" });
        }
        else
        {
            return Json(new { success = false, responseText = "The attached file is not supported." });
        }
    }
    public async Task<IActionResult> sendastudentsscode(string s_code)
    {
        int i = _context.student.Count(x => x.s_code == s_code && x.s_staus == "1");
        if (i == 1)
        {
            return Json(new { success = true, responseText = "รหัสนักเรียน " + s_code + " นี้มีการใช้งานแล้วกรุณาตรวจสอบ" });
        }
        else
        {
            return Json(new { success = false, responseText = "The attached file is not supported." });
        }
    }
    public async Task<IActionResult> sendatasystemsetting(string s_code)
    {
        int i = _context.systemsetting.Count(x => x.s_code == s_code);
        if (i == 1)
        {
            return Json(new { success = true, responseText = "รหัสโรงเรียน " + s_code + " นี้มีการใช้งานแล้วกรุณาตรวจสอบ" });
        }
        else
        {
            return Json(new { success = false, responseText = "The attached file is not supported." });
        }
    }
    [SessionCheck]
    //ค้นหานักเรียน
    public async Task<IActionResult> studentscheck(string SearchString, string datepickerstart, string datepickerend, string period, string level, string room, string c1)
    {

        ViewBag.u_code = HttpContext.Session.GetInt32("g_code").ToString();
        IQueryable<checkname> data;
        data = _context.checkname.Where(x => x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.checkdate == datepickerstart && x.ss_code == HttpContext.Session.GetString("s_code"));

        // get checkname
        IList<checkname> checkItems = new List<checkname>();
        var checknameData = _context.checkname.Where(x => x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.checkdate == datepickerstart && x.term == HttpContext.Session.GetInt32("term") && x.s_year == HttpContext.Session.GetString("year") && x.ss_code == HttpContext.Session.GetString("s_code"));
        if (checknameData != null)
        {
            checkItems = checknameData.ToList();
        }
        if (datepickerstart == null)
        {
            ViewBag.CheckName = null;
            ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        }
        else
        {
            ViewBag.CheckName = checkItems;
            ViewBag.datetimesatrt = datepickerstart;
        }

        return View();
    }
    [SessionCheck]
    //ค้นหานักเรียน
    public async Task<IActionResult> periodlist(string SearchString, string datepickerstart, string datepickerend, string period, string level, string room, string c1)
    {

        IQueryable<period> data;
        data = _context.period.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.term == HttpContext.Session.GetInt32("term") && x.year == HttpContext.Session.GetString("year"));
        return View(data.OrderBy(x => x.period_id).ToList());
    }
    [HttpGet]
    public IActionResult periodAdd()
    {
        ViewBag.teacherData = new SelectList(_context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 4 || x.g_Code == 2).ToList(), "idref", "Fullname");
        ViewBag.currentType = "";
        return View();
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> periodAdd([Bind("period_day,period_id,subject_id,subject_name,teacher_code,type")] period data)
    {
        if (!ModelState.IsValid)
        {
            var sql = await _context.period.FirstOrDefaultAsync(x => x.period_day == data.period_day && x.period_id == data.period_id && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.term == HttpContext.Session.GetInt32("term") && x.year == HttpContext.Session.GetString("year") && x.s_code == HttpContext.Session.GetString("s_code"));
            if (sql == null)
            {
                if (data.type != 1)
                {
                    data.subject_id = "";
                    data.subject_name = "";
                    data.teacher_code = "";
                    data.teacher_name = "";
                }
                else
                {
                    var tt = _context.account.Where(x => x.idref == data.teacher_code).ToList();
                    data.teacher_name = tt[0].Fullname;
                }

                data.room_id = (int)HttpContext.Session.GetInt32("room_id");
                data.s_floor = HttpContext.Session.GetString("s_floor");
                data.s_code = HttpContext.Session.GetString("s_code");

                var rr = _context.systemsetting.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList();

                data.year = rr[0].s_year;
                data.term = rr[0].term;

                _context.Add(data);
                await _context.SaveChangesAsync();
            }
            else
            {
                Notify("วัน" + data.period_day + " คาบ " + data.period_id + " นี้มีการบันทึกข้อมูลแล้วกรุณาตรวจสอบ", notificationType: NotificationType.error);
                goto exit;
            }
        }
        return RedirectToAction("periodlist");
    exit:;
        ViewBag.teacherData = new SelectList(_context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToList(), "idref", "Fullname");
        ViewBag.currentType = data.period_id.ToString();
        return View(data);
    }
    [HttpGet]
    public IActionResult periodUpdate(int Id)
    {
        ViewBag.teacherData = new SelectList(_context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2 || x.g_Code == 4).ToList(), "idref", "Fullname");
        var t = _context.period.Find(Id).type;
        ViewBag.Type = t;
        return View(_context.period.Find(Id));
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> periodUpdate([Bind("id,period_day,period_id,subject_id,subject_name,teacher_code,teacher_name,year,term,type")] period data)
    {
        if (!ModelState.IsValid)
        {

            if (data.type != 1)
            {
                data.subject_id = "";
                data.subject_name = "";
                data.teacher_code = "";
                data.teacher_name = "";
            }
            else
            {
                var tt = _context.account.Where(x => x.idref == data.teacher_code).ToList();
                data.teacher_name = tt[0].Fullname;
            }
            data.room_id = (int)HttpContext.Session.GetInt32("room_id");
            data.s_floor = HttpContext.Session.GetString("s_floor");
            data.s_code = HttpContext.Session.GetString("s_code");
            _context.Update(data);
            await _context.SaveChangesAsync();

        }
        return RedirectToAction("periodlist");
    exit:;
        ViewBag.teacherData = new SelectList(_context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToList(), "idref", "Fullname");
        ViewBag.currentType = data.period_id.ToString();
        return View(data);
    }
    [SessionCheck]
    public async Task<IActionResult> periodDelete(int? id)
    {
        var datadel = await _context.period.FindAsync(id);
        _context.period.Remove(datadel);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(periodlist));

    }
    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Remove("g_code");
        HttpContext.Session.Remove("u_code");
        HttpContext.Session.Remove("s_code");
        HttpContext.Session.Remove("Pic");
        HttpContext.Session.Remove("Fullname");
        //   await HttpContext.SignOutAsync();
        return RedirectToAction("login", "Account");
    }
    public async Task<IActionResult> studentschecklist(string s_code)
    {

        IQueryable<checkname> data;
        if (s_code == null)
        {
            Notify("กรุณาใส่รหัสนักเรียนที่ท่านต้องการต้องการค้นหา", notificationType: NotificationType.warning);
            return View();
        }
        else
        {
            data = _context.checkname.Where(x => x.s_code == s_code).Include(x => x.Student);
            int count = data.Count();
            if (count == 0)
            {
                ViewBag.s_code = s_code;
                Notify("ไม่พบข้อมูลรหัสนักเรียน " + s_code + " นี้กรุณาตรวจสอบ", notificationType: NotificationType.warning);
                return View();
            }
        }
        return View(data.OrderBy(x => x.s_code).ToList());
    }
    [SessionCheck]
    public async Task<IActionResult> behaviorAdd_list(string id)
    {
        IQueryable<behavioradd> data;
        data = _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_code == id).Include(x => x.Student).Include(x => x.account);
        return View(data.OrderBy(x => x.lastupdate).ToList());
    }
    [SessionCheck]
    public async Task<IActionResult> behaviorAdddetails(int id)
    {
        ViewBag.behavioradd = await _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.id == id).ToListAsync();
        return View();
    }
    [SessionCheck]
    public async Task<IActionResult> behaviorlist(string level, int room)
    {
        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = level;
        ViewData["s_floor"] = level;


        ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
        ViewBag.currentTyperoom = Convert.ToInt32(room);
        ViewData["room_id"] = Convert.ToInt32(room);
        IQueryable<student> data;
        data = _context.student.AsNoTracking().Where(x => x.s_floor == level && x.studentcol == HttpContext.Session.GetString("s_code") && x.room_id == room && x.s_staus == "1");
        if (data != null)
        {
            ViewBag.behavior = await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.room_id == room && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.status == "1").AsNoTracking().ToListAsync();
            ViewBag.behavioradd = await _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.room_id == room && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).AsNoTracking().ToListAsync();
        }
        return View(data.OrderBy(x => x.s_code).ToList());
    }
    [SessionCheck]
    public async Task<IActionResult> behavioraddAll_add(string id)
    {
        ViewBag.datetime = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        var sqlstu = await _context.student.Where(x => x.s_code == id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
        if (sqlstu.Count == 0)
        {
            Notify("กรุณาเลือกนักเรียนที่ต้องการตัดคะแนนความประพฤติก่อน", notificationType: NotificationType.warning);
            return RedirectToAction("behavioraddAll");
        }
        else
        {
            ViewBag.name = sqlstu[0].titleId + "" + sqlstu[0].s_fname + " " + sqlstu[0].s_lname;
            ViewBag.s_code = id;
            ViewBag.s_floor = sqlstu[0].s_floor;
            ViewBag.room_id = sqlstu[0].room_id;
        }
        ViewBag.behaviorData = new SelectList(_context.typebehavior.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "id", "name");
        ViewBag.behaviorType = "";
        return View();
    }
    [SessionCheck]
    public async Task<IActionResult> behavior_add(string id)
    {
        ViewBag.datetime = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        var sqlstu = await _context.student.Where(x => x.s_code == id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
        if (sqlstu.Count == 0)
        {
            Notify("กรุณาเลือกนักเรียนที่ต้องการตัดคะแนนความประพฤติก่อน", notificationType: NotificationType.warning);
            return RedirectToAction("behavioraddAll");
        }
        else
        {
            ViewBag.name = sqlstu[0].titleId + "" + sqlstu[0].s_fname + " " + sqlstu[0].s_lname;
            ViewBag.s_code = id;
            ViewBag.s_floor = sqlstu[0].s_floor;
            ViewBag.room_id = sqlstu[0].room_id;
        }
        ViewBag.behaviorData = new SelectList(_context.typebehavior.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "id", "name");
        ViewBag.behaviorType = "";
        return View();
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> behavioraddAll_add([Bind("s_code,checkdate,period,s_floor,room_id,titlebehavior,textbehavior")] behavior data)
    {
        if (!ModelState.IsValid)
        {
            var typebehaviordata = await _context.typebehavior.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.id == Convert.ToInt32(data.titlebehavior)).FirstOrDefaultAsync();


            data.status = "1";
            data.lastupdate = DateTime.Now;
            data.ss_code = HttpContext.Session.GetString("s_code");
            data.s_year = HttpContext.Session.GetString("year");
            data.term = HttpContext.Session.GetInt32("term");
            data.checkdate1 = Convert.ToDateTime(data.checkdate, usDtfi);
            data.c1 = typebehaviordata.id.ToString();
            data.titlebehavior = typebehaviordata.name;
            data.score = typebehaviordata.score;
            data.u_id = (int)HttpContext.Session.GetInt32("u_code"); ;

            _context.Add(data);
            await _context.SaveChangesAsync();

        }
        return RedirectToAction("behaviorlist", "Home", new { level = data.s_floor, room = data.room_id });

    }

    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> behavior_add(List<IFormFile> FormFile, [Bind("s_code,checkdate,s_floor,room_id,titlebehavior,textbehavior,score,")] behavioradd data)
    {
        string urlimg = "";
        if (!ModelState.IsValid)
        {
            var g_user = HttpContext.Session.GetInt32("g_code");
            if (g_user != 4)
            {
                var systemSetting = await _context.systemsetting.FirstOrDefaultAsync(x => x.s_code == HttpContext.Session.GetString("s_code"));
                // คำนวณคะแนนที่เพิ่มไปแล้วในวันนั้น
                // var checkDate = Convert.ToDateTime(data.checkdate, usDtfi);
                var existingScoreSum = await _context.behavioradd
                    .Where(b => b.s_code == data.s_code && b.checkdate == data.checkdate)
                    .SumAsync(b => (int?)b.score) ?? 0;

                // หากเกินคะแนนที่กำหนดใน systemsetting
                if (systemSetting.MaxBehaviorScorePerDay.HasValue &&
                    (existingScoreSum + data.score) > systemSetting.MaxBehaviorScorePerDay.Value)
                {
                    TempData["Error"] = $"ไม่สามารถเพิ่มคะแนนได้ เนื่องจากเกินจำนวนคะแนนสูงสุดที่เพิ่มได้ในแต่ละวัน ({systemSetting.MaxBehaviorScorePerDay.Value} คะแนน)";
                    return RedirectToAction("behavior_add", new { s_code = data.s_code }); // หรือกลับไปหน้าเดิม
                }
            }

            int maxWidth = 1024;
            int maxHeight = 768;
            var newHeight = 0;
            var newWidth = 0;

            string wwwPath = this._env.WebRootPath;
            string contentPath = this._env.ContentRootPath;
            string path = Path.Combine(this._env.WebRootPath, "Uploads/student/" + HttpContext.Session.GetString("s_code") + "/behavior");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            int i = 1;
            long size = FormFile.Sum(f => f.Length);
            foreach (var formFile in FormFile)
            {
                if (formFile.Length > 0)
                {
                    // var filePath = Path.GetTempFileName();
                    string TransactionID = i + "-IMG" + DateTime.Now.Ticks.ToString().Substring(0, 10) + ".jpg";
                    using var image1 = SixLabors.ImageSharp.Image.Load(formFile.OpenReadStream());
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
                    await image1.SaveAsync(System.IO.Path.Combine(path, TransactionID));
                    if (i == 1)
                    {
                        urlimg += TransactionID;
                    }
                    else
                    {

                        urlimg += "," + TransactionID;
                    }

                }
                i += 1;
            }
            data.ss_code = HttpContext.Session.GetString("s_code");
            data.s_year = HttpContext.Session.GetString("year");
            data.term = HttpContext.Session.GetInt32("term");
            data.u_id = (int)HttpContext.Session.GetInt32("u_code");
            data.checkdate1 = Convert.ToDateTime(data.checkdate, usDtfi);
            data.status = "1";
            data.lastupdate = DateTime.Now;
            data.photourl = urlimg;

            await _context.AddAsync(data);
            await _context.SaveChangesAsync();

            return RedirectToAction("behaviorlist", "Home", new { level = data.s_floor, room = data.room_id });
        }
        return View();
    }
    [SessionCheck]
    public async Task<IActionResult> behavioraddAll(string s_code)
    {
        ViewBag.s_code = s_code;
        IQueryable<behavior> data;
        data = _context.behavior.Where(x => x.s_code == s_code && x.ss_code == HttpContext.Session.GetString("s_code") && x.term == HttpContext.Session.GetInt32("term") && x.s_year == HttpContext.Session.GetString("year")).Include(x => x.Student);

        return View(data.OrderBy(x => x.s_code).ToList());
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult behaviorAdd()
    {
        return View();
    }
    [SessionCheck]
    public async Task<IActionResult> typebehaviorlist()
    {
        IQueryable<typebehavior> data;
        data = _context.typebehavior.Where(x => x.s_code == HttpContext.Session.GetString("s_code"));

        return View(data.OrderBy(x => x.id).ToList());
    }
    [HttpGet]
    public IActionResult typebehaviorAdd()
    {
        return View();
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> typebehaviorAdd([Bind("name,score")] typebehavior data)
    {
        if (!ModelState.IsValid)
        {
            data.status = "1";
            data.lastupdate = DateTime.Now;
            data.s_code = HttpContext.Session.GetString("s_code");
            _context.Add(data);
            await _context.SaveChangesAsync();

        }
        return RedirectToAction("typebehaviorList");
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult typebehaviorUpdate(int Id)
    {
        return View(_context.typebehavior.Find(Id));
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> typebehaviorUpdate([Bind("name,score")] typebehavior data)
    {
        if (!ModelState.IsValid)
        {
            data.status = "1";
            data.lastupdate = DateTime.Now;
            data.s_code = HttpContext.Session.GetString("s_code");
            _context.Update(data);
            await _context.SaveChangesAsync();

        }
        return RedirectToAction("typebehaviorList");
    }
    [SessionCheck]
    public async Task<IActionResult> typebehaviorDel(int? id)
    {
        var datadel = await _context.typebehavior.FindAsync(id);
        _context.typebehavior.Remove(datadel);
        await _context.SaveChangesAsync();
        return RedirectToAction("typebehaviorList");

    }
    [SessionCheck]
    public async Task<IActionResult> headcheck(string level, string datepickerstart)
    {
        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = level;
        if (datepickerstart == null)
        {
            ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        }
        else
        {
            ViewBag.datetimesatrt = datepickerstart;
        }
        // get checkname
        IList<checkname> checkItems = new List<checkname>();
        var checknameData = _context.checkname.Where(x => x.s_floor == level && x.checkdate == datepickerstart && x.term == HttpContext.Session.GetInt32("term") && x.s_year == HttpContext.Session.GetString("year") && x.ss_code == HttpContext.Session.GetString("s_code"));
        if (checknameData != null)
        {
            checkItems = checknameData.ToList();
        }
        ViewBag.CheckName = checkItems;

        //get คาบสอน
        IList<period> checkpreiod = new List<period>();
        var result = Convert.ToDateTime(datepickerstart, usDtfi);
        var a = _Dayof.genDay(result);
        var periodData = _context.period.Where(x => x.s_floor == level && x.s_code == HttpContext.Session.GetString("s_code") && x.period_day == a);
        if (periodData != null)
        {
            checkpreiod = periodData.ToList();
        }
        ViewBag.Preiod = checkpreiod;


        IQueryable<room> data;
        data = _context.room.Where(x => x.level_id == level && x.s_code == HttpContext.Session.GetString("s_code"));
        data = data.OrderBy(x => x.lastupdate).ThenBy(x => x.id);
        return View(data.ToList());
    }
    [SessionCheck]
    public async Task<IActionResult> headcheck1(string datepickerstart)
    {

        if (datepickerstart == null)
        {
            ViewBag.datetimesatrt = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            datepickerstart = ViewBag.datetimesatrt;
        }
        else
        {
            ViewBag.datetimesatrt = datepickerstart;
        }
        // get checkname
        IList<checkname> checkItems = new List<checkname>();
        var checknameData = _context.checkname.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.checkdate == datepickerstart && x.term == HttpContext.Session.GetInt32("term") && x.s_year == HttpContext.Session.GetString("year") && x.ss_code == HttpContext.Session.GetString("s_code"));
        if (checknameData != null)
        {
            checkItems = checknameData.ToList();
        }
        ViewBag.CheckName = checkItems;

        //get คาบสอน
        IList<period> checkpreiod = new List<period>();
        var result = Convert.ToDateTime(datepickerstart, usDtfi);
        var a = _Dayof.genDay(result);
        var periodData = _context.period.Where(x => x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.s_code == HttpContext.Session.GetString("s_code") && x.period_day == a);
        if (periodData != null)
        {
            checkpreiod = periodData.ToList();
        }
        ViewBag.Preiod = checkpreiod;



        IQueryable<room> data;
        data = _context.room.Where(x => x.level_id == HttpContext.Session.GetString("s_floor") && x.name == HttpContext.Session.GetInt32("room_id").ToString() && x.s_code == HttpContext.Session.GetString("s_code"));
        data = data.OrderBy(x => x.lastupdate).ThenBy(x => x.id);
        return View(data.ToList());
    }
    public async Task<IActionResult> behaviorcheck(string level, string cb1)
    {
        // Initialize DataTable outside the loop for efficiency
        System.Data.DataTable dataTable = new System.Data.DataTable();
        dataTable.Columns.Add("ลำดับ", typeof(int)); // Use specific types for columns
        dataTable.Columns.Add("สาย", typeof(string));
        dataTable.Columns.Add("ห้อง", typeof(string));
        dataTable.Columns.Add("รหัส", typeof(string));
        dataTable.Columns.Add("ชื่อ-สกุล", typeof(string));
        dataTable.Columns.Add("รวมคะแนน", typeof(decimal));
        dataTable.Columns.Add("ผู้ปกครอง", typeof(string));
        dataTable.Columns.Add("เบอร์โทรผู้ปกครอง", typeof(string));
        dataTable.Columns.Add("สถานะ", typeof(string));

        ViewBag.levelData = new SelectList(await _context.level
            .Where(x => x.s_code == HttpContext.Session.GetString("s_code"))
            .ToListAsync(), "level_id", "name", level); // Pass 'level' for pre-selection

        ViewBag.currentTypelevel = level;

        // Retrieve common session variables once
        var sessionSCode = HttpContext.Session.GetString("s_code");
        var sessionYear = HttpContext.Session.GetString("year");
        var sessionTerm = HttpContext.Session.GetInt32("term");

        // Use LINQ to Objects for filtering after fetching data into memory,
        // or refine initial database query if possible for better performance
        var allBehaviorsInTerm = await _context.behavior
            .Where(x => x.ss_code == sessionSCode && x.s_year == sessionYear && x.term == sessionTerm)
            .ToListAsync();

        var students = await _context.student
            .Where(y => y.studentcol == sessionSCode && y.s_staus == "1")
            .ToListAsync(); // Fetch all relevant students once

        var behaviorDetailData = await _context.behaviordetail
            .Where(x => x.ss_code == sessionSCode && x.year == sessionYear && x.term == sessionTerm)
            .ToListAsync(); // Fetch all relevant behavior details once

        // Group behaviors that match the level and status filter
        var groupedBehaviors = allBehaviorsInTerm
            .Where(x => x.s_floor == level && x.status == cb1)
            .GroupBy(x => x.s_code)
            .Select(x => new
            {
                s_code = x.Key,
                TotalScore = x.Sum(b => Convert.ToDecimal(b.score))
            })
            .ToList();

        int counter = 0;
        foreach (var item in groupedBehaviors)
        {
            var student = students.FirstOrDefault(s => s.s_code == item.s_code);

            if (student == null)
            {
                // Log or handle cases where student is not found
                continue;
            }

            string studentFullName = $"{student.titleId}{student.s_fname} {student.s_lname}";
            string status = "รอดำเนินการ"; // Default status

            if (cb1 == "1") // Condition for scores >= 30
            {
                if (item.TotalScore >= 30)
                {
                    var bStatus = behaviorDetailData
                        .FirstOrDefault(x => x.s_code == item.s_code && x.year == sessionYear && x.term == sessionTerm);

                    status = (bStatus != null) ? "ดำเนินการแล้ว" : "รอดำเนินการ";
                    counter++;
                    dataTable.Rows.Add(counter, student.s_floor, student.room_id, item.s_code, studentFullName, item.TotalScore, student.s_parent, student.s_telparent, status);
                }
            }
            else if (cb1 == "2" || cb1 == "3" || cb1 == "4") // Conditions for scores >= 50 or >= 70
            {
                if (item.TotalScore >= 50)
                {
                    string type = (item.TotalScore >= 70) ? "70" : "50"; // Determine type based on score threshold
                    var bStatus = behaviorDetailData
                        .FirstOrDefault(x => x.s_code == item.s_code && x.type == type && x.year == sessionYear && x.term == sessionTerm);

                    if (item.TotalScore >= 70)
                    {
                        status = (bStatus != null) ? "เชิญแล้ว" : "รอเชิญผู้ปกครองเกิน70";
                    }
                    else // score >= 50 and < 70
                    {
                        status = (bStatus != null) ? "เชิญแล้ว" : "รอเชิญผู้ปกครองเกิน50";
                    }

                    counter++;
                    dataTable.Rows.Add(counter, student.s_floor, student.room_id, item.s_code, studentFullName, item.TotalScore, student.s_parent, student.s_telparent, status);
                }
            }
        }

        // Set ViewBag for radio button checked state
        ViewBag.cb1 = (cb1 == "1");
        ViewBag.cb2 = (cb1 == "2");
        ViewBag.cb3 = (cb1 == "3");
        ViewBag.cb4 = (cb1 == "4");

        // The 'data' variable was not used in the loop and seems redundant after the grouping.
        // If you need the original 'data' for other purposes, keep it, otherwise, consider removing it.
        // ViewBag.behavior = data.OrderBy(x => x.lastupdate).ToList();

        ViewBag.std = dataTable;
        return View();
    }
    [HttpPost]
    public IActionResult GetPartialViewbehavior(string s_code)
    {
        //get data
        var model = _context.behavior.Where(x => x.s_code == s_code && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.status == "1").AsNoTracking().ToList();
        ViewBag.datastu = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == s_code && x.s_staus == "1").ToList();
        ViewBag.sum = _context.behavior.Where(x => x.s_code == s_code && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.status == "1").AsNoTracking().Sum(i => i.score);
        return PartialView("_PopViewbehavior", model);
    }

    [HttpPost]
    public async Task<IActionResult> deletebehavior([FromBody] List<behaviordel> l)
    {
        try
        {

            await _context.Database.BeginTransactionAsync();
            foreach (var item in l)
            {
                //await _context.behavior.Where(x => x.b_id == Convert.ToInt32(item.Id)&&x.ss_code==HttpContext.Session.GetString("s_code")).ExecuteDeleteAsync();
                // await _context.behavior.Where(x => x.b_id == Convert.ToInt32(item.Id)).ExecuteUpdateAsync
                //  (y => y.SetProperty(i => i.status,"0"));
                var sql = await _context.behavior.AsNoTracking().Where(x => x.b_id == item.Id).FirstOrDefaultAsync();

                var person = _context.behavior.Attach(new behavior { b_id = sql.b_id });
                person.State = EntityState.Deleted;
                await _context.SaveChangesAsync(); // 1 database call
                                                   //  _context.behavior.ExecuteDeleteAsync()
                /*   var sql = await _context.behavior.AsNoTracking().Where(x=>x.b_id==item.Id).FirstOrDefaultAsync();
                   await _context.behavior.Where(x => x.b_id == Convert.ToInt64(item.Id)&&x.ss_code==HttpContext.Session.GetString("s_code")
                   &&x.s_floor==sql.s_floor&&x.room_id==sql.room_id&&x.s_year==HttpContext.Session.GetString("year")&&x.term==HttpContext.Session.GetInt32("term")).AsNoTracking().ExecuteDeleteAsync();
                   // _context.behavior.Remove(sql);
                   //  await _context.SaveChangesAsync();*/
            }
            await _context.Database.CommitTransactionAsync();

        }
        catch (Exception ex)
        {
            await _context.Database.RollbackTransactionAsync();
            Notify("เกิดข้อผิดพลาด " + ex.ToString(), notificationType: NotificationType.error);
        }
        try
        {
            var model = await _context.behavior.AsNoTracking().Where(x => x.s_code == l[0].s_code && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.status == "1").ToListAsync();
            ViewBag.datastu = await _context.student.AsNoTracking().Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == l[0].s_code && x.s_staus == "1").ToListAsync();
            ViewBag.sum = _context.behavior.AsNoTracking().Where(x => x.s_code == l[0].s_code && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.status == "1").Sum(i => i.score);
        }
        catch (Exception ex)
        {
            Notify("เกิดข้อผิดพลาด " + ex.ToString(), notificationType: NotificationType.error);
        }

        //  return PartialView("_PopViewbehavior", model);
        return Json("s");
    }
    [HttpPost]
    public IActionResult GetPartialViewheadcheck(int Id)
    {
        //get data
        var model = _context.period.Where(x => x.id == Id && x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).AsNoTracking().ToList();
        return PartialView("_PopViewheadcheck", model);
    }
    public async Task<IActionResult> sendlinecheck(string datadd)
    {
        var result = Convert.ToDateTime(datadd, usDtfi);
        var DateTH = result.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
        string msg = "สรุปการเช็คชื่อเข้าแถว ประจำวันที่ " + DateTH + " ห้องที่ยังไม่ได้เช็ค";
        var data = await _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
        var datacheckname = await _context.checkname.Where(x => x.checkdate == datadd && x.period == "0" && x.ss_code == HttpContext.Session.GetString("s_code")).ToListAsync();
        var dataAccount = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToListAsync();
        foreach (var i in data)
        {
            var datac = datacheckname.Count(x => x.checkdate == datadd && x.period == "0" && x.s_floor == i.level_id && x.room_id == Convert.ToInt32(i.name) && x.ss_code == HttpContext.Session.GetString("s_code"));

            if (datac == 0)
            {
                msg += i.level_id + "/" + i.name;
                var datat = dataAccount.Where(x => x.s_floor == i.level_id && x.room_id == Convert.ToInt32(i.name) && x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToList();
                foreach (var x in datat)
                {
                    msg += "ครูที่ปรึกษา " + x.Fullname;
                }
                msg += " ";

            }
        }
        _LineAlert.lineNotify(msg, linecode);
        _LineAlert.lineNotify(msg, HttpContext.Session.GetString("lines_code"));
        return Json("");
    }
    [SessionCheck]
    public async Task<IActionResult> sendlinecheck1(string datadd)
    {
        var result = Convert.ToDateTime(datadd, usDtfi);
        var DateTH = result.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
        string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

        var data = await _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
        var datacheckname = await _context.checkname.Where(x => x.checkdate == datadd && x.period == "0" && x.ss_code == HttpContext.Session.GetString("s_code")).ToListAsync();
        var datastudents = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
        //จำนวนนักเรียนทั้งหมด
        var sumstudents = await _context.student.CountAsync(x => x.studentcol == HttpContext.Session.GetString("s_code"));
        //จำนวนมา
        var t1 = datacheckname.Count(x => x.c1 == "1");
        //จำนวนขาด
        var t2 = datacheckname.Count(x => x.c1 == "2");
        //จำนวนลา
        var t3 = datacheckname.Count(x => x.c1 == "3");
        //จำนวนมาสาย
        var t4 = datacheckname.Count(x => x.c1 == "4");
        var sumt2 = sumstudents - (t1 + t3 + t4);
        //var dataAccount = await _context.Account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToListAsync();
        string msg = "สรุปการเช็คชื่อมาโรงเรียน ประจำวันที่ " + DateTH + "จำนวนนักเรียนทั้งหมด :" + sumstudents + " คน ";
        msg += " มา : " + t1 + " คน";
        msg += " ลา : " + t3 + " คน";
        msg += " มาสาย : " + t4 + " คน";
        msg += " ขาด : " + sumt2 + " คน ";
        msg += "รายละเอียดเพิ่มเติม ";
        msg += "https://www.korwill.com/Home/indexsub/" + HttpContext.Session.GetString("s_code");
        await _LineAlert.lineNotify(msg, linecode);
        await _LineAlert.lineNotify(msg, HttpContext.Session.GetString("lines_code"));


        foreach (var dr in data)
        {
            //จำนวนนักเรียนทั้งหมด
            var sumstudents11 = await _context.student.CountAsync(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name) && x.s_staus == "1");
            //จำนวนมา
            var t11 = datacheckname.Count(x => x.c1 == "1" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
            //จำนวนขาด
            var t22 = datacheckname.Count(x => x.c1 == "2" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
            //จำนวนลา
            var t33 = datacheckname.Count(x => x.c1 == "3" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
            //จำนวนมาสาย
            var t44 = datacheckname.Count(x => x.c1 == "4" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
            var sumt22 = sumstudents11 - (t11 + t33 + t44);
            string msglineroom = "สรุปการมาโรงเรียน " + dr.level_id + "/" + dr.name + " จำนวนทั้งหมด " + sumstudents11 + " คน";
            var datastu = datastudents.Where(x => x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name)).ToList();


            //ชื่อคนขาด
            string name_t22 = "";//คนที่ขาด
            string name_t33 = "";
            string name_t44 = "";
            foreach (var drr in datastu)
            {
                var datacn = datacheckname.Where(x => x.s_code == drr.s_code).FirstOrDefault();
                if (datacn == null)
                {
                    var sql = new checkname();
                    sql.s_code = drr.s_code;
                    sql.s_floor = drr.s_floor;
                    sql.room_id = drr.room_id;
                    sql.s_year = HttpContext.Session.GetString("year");
                    sql.term = HttpContext.Session.GetInt32("term");
                    sql.checkdate = datethai;
                    sql.period = "0";
                    sql.checkdate1 = DateTime.Now;
                    sql.c1 = "2";
                    // string st = "";
                    sql.u_code = "";
                    sql.ss_code = HttpContext.Session.GetString("s_code");
                    sql.lastupdate = DateTime.Now;


                    await _context.AddAsync(sql);

                    await _context.SaveChangesAsync();
                    name_t22 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                }
                else
                {
                    if (datacn.c1 == "2")//ขาด
                    {
                        name_t22 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                    }
                    else if (datacn.c1 == "4")//สาย
                    {
                        name_t44 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                    }
                    else if (datacn.c1 == "3")//ลา
                    {
                        name_t33 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                    }
                }
            }

            msglineroom += "ขาด " + sumt22 + " คน คือ" + name_t22;
            msglineroom += "สาย " + t44 + " คน คือ" + name_t44;
            msglineroom += "ลา " + t33 + " คน คือ" + name_t33;

            await _LineAlert.lineNotify(msglineroom, dr.token);
            await _LineAlert.lineNotify(msglineroom, linecode);
        }


        return Json("");
    }
    [SessionCheck]
    public async Task<IActionResult> sendlinecheck2(string datadd)
    {
        var result = Convert.ToDateTime(datadd, usDtfi);
        var DateTH = result.ToString("d MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
        string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

        var data = await _context.room.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
        var datacheckname = await _context.checkname.Where(x => x.checkdate == datadd && x.period == "0" && x.ss_code == HttpContext.Session.GetString("s_code")).ToListAsync();
        var datacheckname1 = await _context.checkname.Where(x => x.checkdate == datadd && x.period == "10" && x.ss_code == HttpContext.Session.GetString("s_code")).ToListAsync();
        var datastudents = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
        //จำนวนนักเรียนทั้งหมด
        var sumstudents = await _context.student.CountAsync(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1");
        //จำนวนมา
        var t1 = datacheckname.Count(x => x.c1 == "1");
        //จำนวนขาด
        var t2 = datacheckname.Count(x => x.c1 == "2");
        //จำนวนลา
        var t3 = datacheckname.Count(x => x.c1 == "3");
        //จำนวนมาสาย
        var t4 = datacheckname.Count(x => x.c1 == "4");
        var sumt2 = sumstudents - (t1 + t3 + t4);
        var t_1 = datacheckname1.Count(x => x.c1 == "8");
        //var dataAccount = await _context.Account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 2).ToListAsync();
        string msg = "สรุปการสแกนกลับบ้าน ประจำวันที่ " + DateTH + "จำนวนนักเรียนทั้งหมด :" + sumstudents + " คน ";
        msg += " มา : " + (t1 + t4) + " คน";
        msg += " สแกนกลับ : " + t_1 + " คน";
        await _LineAlert.lineNotify(msg, linecode);
        await _LineAlert.lineNotify(msg, HttpContext.Session.GetString("lines_code"));


        foreach (var dr in data)
        {
            var sumt55 = 0;
            //จำนวนนักเรียนทั้งหมด
            var sumstudents11 = await _context.student.CountAsync(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name) && x.s_staus == "1");
            //จำนวนมา
            var t11 = datacheckname.Count(x => x.c1 == "1" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
            //จำนวนขาด
            var t22 = datacheckname.Count(x => x.c1 == "2" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
            //จำนวนลา
            var t33 = datacheckname.Count(x => x.c1 == "3" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
            //จำนวนมาสาย
            var t44 = datacheckname.Count(x => x.c1 == "4" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
            var sumt22 = sumstudents11 - (t11 + t33 + t44);
            string msglineroom = "สรุปการสแกนกลับบ้าน " + dr.level_id + "/" + dr.name + " จำนวนทั้งหมด " + sumstudents11 + " คน";
            var datastu = datastudents.Where(x => x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name) && x.s_staus == "1").ToList();



            ///จำนวนที่สแกนกลับ
            ///
            var sumturn = datacheckname1.Count(x => x.c1 == "8" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));

            //ชื่อคนขาด
            string name_t22 = "";
            string name_t33 = "";
            string name_t44 = "";
            string name_t55 = "";///ไม่สแกนกลับ

            foreach (var drr in datastu)
            {
                var datacn = datacheckname.Where(x => x.s_code == drr.s_code).FirstOrDefault();
                if (datacn == null)
                {
                    name_t22 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                }
                else
                {
                    if (datacn.c1 == "2")//ขาด
                    {
                        name_t22 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                    }
                    else if (datacn.c1 == "4")//สาย
                    {
                        name_t44 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                    }
                    else if (datacn.c1 == "3")//ลา
                    {
                        name_t33 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                    }
                }

                ///เช็คสแกนกลับ
                var datacnturn = datacheckname1.Where(x => x.s_code == drr.s_code).FirstOrDefault();
                if (datacnturn == null)
                {
                    var data55 = datacheckname.Where(x => x.s_code == drr.s_code).FirstOrDefault();
                    if (data55.c1 == "1" || data55.c1 == "4")
                    {
                        name_t55 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                        sumt55 += 1;
                    }

                }

            }

            msglineroom += "ขาด " + sumt22 + " คน คือ" + name_t22;
            msglineroom += "ลา " + t33 + " คน คือ" + name_t33;
            msglineroom += "มา " + (t11 + t44) + " คน ";
            msglineroom += "สแกนกลับ " + sumturn + " คน";
            msglineroom += "ไม่สแกนกลับ " + sumt55 + " คน คือ" + name_t55;

            await _LineAlert.lineNotify(msglineroom, dr.token);
            await _LineAlert.lineNotify(msglineroom, linecode);
        }


        return Json("");
    }
    [SessionCheck]
    public async Task<IActionResult> sendlinecheck3(string datadd)
    {
        string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        string c1 = "2";
        string url = "getPdfstudet";
        string con = "Pdf";
        string mssg = "รายชื่อนักเรียนที่ไม่สแกนบัตร";
        showdataimageline sdl = new showdataimageline();
        sdl.date = DateTime.Now.ToString();
        sdl.totol = "2500";
        sdl.ma = "2000";
        sdl.la = "50";
        sdl.say = "100";
        sdl.kad = "350";


        List<showlevelcheck> showlevelchecks2 = new List<showlevelcheck>();
        List<showlevelcheck> showlevelchecks3 = new List<showlevelcheck>();
        for (int i = 1; i <= 12; i++)
        {
            showlevelcheck dt = new showlevelcheck();
            dt.name = "ม.1/" + i;
            dt.unit = "40";
            dt.totol = "35";
            dt.ma = "30";
            dt.la = "3";
            dt.say = "5";
            dt.kad = "2";
            showlevelchecks2.Add(dt);
        }
        for (int i = 1; i <= 12; i++)
        {
            showlevelcheck dt = new showlevelcheck();
            dt.name = "ม.1/" + i;
            dt.unit = "40";
            dt.totol = "35";
            dt.ma = "30";
            dt.la = "3";
            dt.say = "0";
            dt.kad = "0";
            showlevelchecks3.Add(dt);
        }
        mssg += "https://www.korwill.com/Pdf/getPdfstudet?s_code=30022001";
        //return RedirectToAction(url, con, new { c1 =c1, datadd = datadd });
        //   await _LineAlert.lineNotify(mssg, linecode);
        _LineAlert.getimg1(_env.WebRootPath, datethai, DateTime.Now, sdl, showlevelchecks2, showlevelchecks3);
        return Json("1");
    }
    [SessionCheck]
    public async Task<IActionResult> sendlinecheck4(string datadd)
    {
        datadd = "07/06/2567";
        var data = await _context.checkname.Where(x => x.checkdate == datadd && x.s_floor == "ม.4" && x.room_id == 1).ToListAsync();
        var datastu = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") & x.s_floor == "ม.4" && x.room_id == 1 && x.s_staus == "1").ToListAsync();
        var datab = await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") & x.s_floor == "ม.4" && x.room_id == 1 && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
        var databadd = await _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == "ม.4" && x.room_id == 1 && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
        var datap = await _context.period.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == "ม.4" && x.room_id == 1).ToListAsync();
        _LineAlert.getImagecheckClassroom(HttpContext.Session.GetString("s_code"), _env.WebRootPath, data, datastu, datab, databadd, datap);
        return Json("1");

    }
    [SessionCheck]
    public async Task<IActionResult> updatestatusbehavior(string? id, string status)
    {

        var sqlb = await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_code == id && x.status == status && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
        string cb1 = status;
        string level = sqlb[0].s_floor;


        //update behavior
        behaviorDetail behavior = new behaviorDetail();
        await _context.Database.BeginTransactionAsync();
        foreach (var item in sqlb)
        {
            item.status = "2";
            //  var data = sqlb.SingleOrDefault();
            _context.behavior.UpdateRange(item);
        }
        behavior.ss_code = HttpContext.Session.GetString("s_code");
        behavior.s_code = id;
        behavior.type = "30";
        behavior.tile = "ตัด 30 คะแนน";
        behavior.detail = "แจ้งให้ผู้ปกครองทราบ ว่ากล่าวตักเตือน และ ปฏิบัติกิจกรรมเป็นเวลา 3 ชั่วโมง";
        behavior.dateb = DateTime.Now;
        behavior.lastupdate = DateTime.Now;
        behavior.status = "1";
        behavior.year = HttpContext.Session.GetString("year");
        behavior.term = (int)HttpContext.Session.GetInt32("term");
        await _context.behaviordetail.AddAsync(behavior);
        await _context.SaveChangesAsync();
        await _context.Database.CommitTransactionAsync();

        if (cb1 == "1")
        {
            ViewBag.cb1 = true;
            ViewBag.cb2 = false;
            ViewBag.cb3 = false;
            ViewBag.cb4 = false;
        }
        if (cb1 == "2")
        {
            ViewBag.cb1 = false;
            ViewBag.cb2 = true;
            ViewBag.cb3 = false;
            ViewBag.cb4 = false;
        }
        if (cb1 == "3")
        {
            ViewBag.cb1 = false;
            ViewBag.cb2 = false;
            ViewBag.cb3 = true;
            ViewBag.cb4 = false;
        }
        if (cb1 == "4")
        {
            ViewBag.cb1 = false;
            ViewBag.cb2 = false;
            ViewBag.cb3 = false;
            ViewBag.cb4 = true;
        }

        System.Data.DataTable dataTable = new System.Data.DataTable();
        dataTable.Columns.Add("ลำดับ");
        dataTable.Columns.Add("สาย");
        dataTable.Columns.Add("ห้อง");
        dataTable.Columns.Add("รหัส");
        dataTable.Columns.Add("ชื่อ-สกุล");
        dataTable.Columns.Add("รวมคะแนน");
        dataTable.Columns.Add("ผู้ปกครอง");
        dataTable.Columns.Add("เบอร์โทรผู้ปกครอง");
        dataTable.Columns.Add("สถานะ");
        int c = 0;
        var b = _context.behavior.Where(x => x.s_floor == level && x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).GroupBy(x => x.s_code).Select(x => new
        {
            s_code = x.Key,
            Count = x.Count() > 1
        }).Where(z => z.Count == true).ToList();
        //ข้อมูลเชิญผู้ปกครอง
        var behaviorDetaildata = await _context.behaviordetail.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
        //var sqlstd = _context.student.Where(y => y.s_code == item.s_code && y.studentcol == HttpContext.Session.GetString("s_code")).First();
        foreach (var item in b)
        {
            try
            {
                var std = _context.student.Where(y => y.s_code == item.s_code && y.studentcol == HttpContext.Session.GetString("s_code") && y.s_staus == "1").First();
                string name = std.titleId + "" + std.s_fname + " " + std.s_lname;
                decimal totalall;


                if (cb1 == "1")
                {
                    decimal total = _context.behavior
              .Where(p => p.status == cb1 && p.s_code == item.s_code && p.ss_code == HttpContext.Session.GetString("s_code") && p.s_year == HttpContext.Session.GetString("year") && p.term == HttpContext.Session.GetInt32("term"))
              .Select(i => Convert.ToDecimal(i.score)).Sum();
                    if (total >= 30)
                    {

                        string bbb = "";
                        var bstatus = behaviorDetaildata.Where(x => x.s_code == item.s_code && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).FirstOrDefault();
                        if (bstatus != null)
                        {
                            bbb = "ดำเนินการแล้ว";
                        }
                        else
                        {
                            bbb = "รอดำเนินการ";
                        }
                        dataTable.Rows.Add(new object[] { c, std.s_floor, std.room_id, item.s_code, name, total, std.s_parent, std.s_telparent, bbb });
                    }


                }
                else if (cb1 == "2" || cb1 == "3" || cb1 == "4")
                {
                    decimal total = _context.behavior
             .Where(p => p.s_code == item.s_code && p.ss_code == HttpContext.Session.GetString("s_code") && p.s_year == HttpContext.Session.GetString("year") && p.term == HttpContext.Session.GetInt32("term"))
             .Select(i => Convert.ToDecimal(i.score)).Sum();
                    if (total >= 50)
                    {

                        string bbb = "";
                        var bstatus = behaviorDetaildata.Where(x => x.s_code == item.s_code && x.type == "50" && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).FirstOrDefault();
                        if (bstatus == null)
                        {
                            bbb = "รอเชิญผู้ปกครองเกิน50";
                        }
                        else
                        {
                            bbb = "เชิญแล้ว";
                        }
                        dataTable.Rows.Add(new object[] { c, std.s_floor, std.room_id, item.s_code, name, total, std.s_parent, std.s_telparent, bbb });
                    }
                    else if (total >= 70)
                    {

                        string bbb = "";
                        var bstatus = behaviorDetaildata.Where(x => x.s_code == item.s_code && x.type == "70" && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).FirstOrDefault();
                        if (bstatus != null)
                        {
                            bbb = "รอเชิญผู้ปกครองเกิน70";
                        }
                        else
                        {
                            bbb = "เชิญแล้ว";
                        }
                        dataTable.Rows.Add(new object[] { c, std.s_floor, std.room_id, item.s_code, name, total, std.s_parent, std.s_telparent, bbb });
                    }
                }
            }
            catch { }



            c += 1;
        }
        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = level;
        ViewBag.std = dataTable;
        return View("behaviorcheck");
    }
    public async Task<IActionResult> adduserstudents()
    {
        var sqldata = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
        var sqlAcc = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 5).ToListAsync();

        string msg = "";
        await _context.Database.BeginTransactionAsync();
        foreach (var x in sqldata)
        {
            var sqlinsert = new Account();
            var dataacc = sqlAcc.Where(x => x.idref == x.s_code).FirstOrDefault();
            if (dataacc == null)
            {
                sqlinsert.g_Code = 5;
                sqlinsert.idref = x.s_code;
                sqlinsert.s_code = HttpContext.Session.GetString("s_code");
                sqlinsert.s_floor = x.s_floor;
                sqlinsert.room_id = x.room_id ?? 0;
                sqlinsert.username = x.Idcard;
                sqlinsert.password = x.s_code;
                sqlinsert.Fullname = x.titleId + "" + x.s_fname + " " + x.s_lname;
                sqlinsert.status = "1";
                sqlinsert.lastupdate = DateTime.Now;
                await _context.AddRangeAsync(sqlinsert);
                msg = "1";
            }
            else
            {
                await _context.account.Where(x => x.idref == x.s_code && x.s_code == HttpContext.Session.GetString("s_code"))
                    .ExecuteUpdateAsync(y => y.SetProperty(i => i.s_floor, x.s_floor)
                    .SetProperty(i => i.room_id, x.room_id)
                    );
            }
        }
        try
        {
            await _context.SaveChangesAsync();
            await _context.Database.CommitTransactionAsync();

        }
        catch (Exception ex)
        {
            await _context.Database.RollbackTransactionAsync();
            msg = ex.ToString();
        }

        return Json(msg); ;
    }
    [SessionCheck]
    public async Task<IActionResult> typevehiclelist()
    {
        IQueryable<typevehicle> data;

        data = _context.typevehicle.Where(x => x.ss_code == HttpContext.Session.GetString("s_code"));

        return View(data.OrderBy(x => x.Id).ToList());
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult typevehicleAdd()
    {
        return View();
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> typevehicleAdd([Bind("name")] typevehicle data)
    {
        if (!ModelState.IsValid)
        {
            data.status = "1";
            data.lastupdate = DateTime.Now;
            data.ss_code = HttpContext.Session.GetString("s_code");
            data.u_id = HttpContext.Session.GetInt32("u_code");
            _context.Add(data);
            await _context.SaveChangesAsync();

        }
        return RedirectToAction("typevehiclelist");
    }
    [SessionCheck]
    [HttpGet]
    public IActionResult typevehicleUpdate(int Id)
    {
        return View(_context.typevehicle.Find(Id));
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> typevehicleUpdate([Bind("Id,name")] typevehicle data)
    {
        if (!ModelState.IsValid)
        {
            data.status = "1";
            data.lastupdate = DateTime.Now;
            data.ss_code = HttpContext.Session.GetString("s_code");
            data.u_id = HttpContext.Session.GetInt32("u_code");
            _context.Update(data);
            await _context.SaveChangesAsync();

        }
        return RedirectToAction("typevehiclelist");
    }
    [SessionCheck]
    public async Task<IActionResult> typevehicleDelete(int? id)
    {
        var datadel = await _context.typevehicle.FindAsync(id);
        _context.typevehicle.Remove(datadel);
        await _context.SaveChangesAsync();
        return RedirectToAction("typebehaviorList");

    }
    [SessionCheck]
    [HttpGet]
    public IActionResult Homeroomlist()
    {
        IQueryable<Homeroom> data;

        data = _context.homeroom.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term"));

        return View(data.OrderBy(x => x.checkdate1).ToList());
    }
    [SessionCheck]
    [HttpGet]
    public async Task<IActionResult> Homeroom(string checkdate, int id)
    {
        if (checkdate == null)
        {
            ViewBag.checkdate = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            checkdate = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        }
        else
        {
            ViewBag.checkdate = checkdate;
        }
        var datahomeroom = await _context.homeroom.Where(x => x.checkdate == checkdate && x.s_floor == HttpContext.Session.GetString("s_floor") && x.room_id == HttpContext.Session.GetInt32("room_id") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).FirstOrDefaultAsync();
        if (id == 0)
        {
            if (datahomeroom == null)
            {
                //  checkdate = ViewBag.checkdate;
                return View();
            }
            else
            {
                id = datahomeroom.id;
                return View(_context.homeroom.Find(id));
            }

        }
        else
        {
            //ViewBag.checkdate
            return View(_context.homeroom.Find(id));
        }
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> Homeroom([Bind("id,checkdate,text")] Homeroom data)
    {
        if (!ModelState.IsValid)
        {
            data.status = "1";
            data.lastupdate = DateTime.Now;
            data.s_code = HttpContext.Session.GetString("s_code");
            data.u_id = (int)HttpContext.Session.GetInt32("u_code");
            data.year = HttpContext.Session.GetString("year");
            data.term = (int)HttpContext.Session.GetInt32("term");
            data.s_floor = HttpContext.Session.GetString("s_floor");
            data.room_id = (int)HttpContext.Session.GetInt32("room_id");
            data.checkdate1 = Convert.ToDateTime(data.checkdate, usDtfi);


            try
            {
                if (data.id == 0)
                {
                    _context.Add(data);
                }
                else
                {
                    _context.Update(data);
                }
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                Notify("เกิดข้อผิดพลาด " + ex.ToString(), notificationType: NotificationType.error);
                return View();
            }
        }
        return RedirectToAction("Homeroomlist");
    }
    [SessionCheck]

    public async Task<IActionResult> behaviorlistedit(string level, int room)
    {
        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = level;

        ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
        ViewBag.currentTyperoom = Convert.ToInt32(room);
        IQueryable<student> data;
        data = _context.student.Where(x => x.s_floor == level && x.room_id == room && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1");

        ViewBag.behavior = _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == level && x.room_id == room && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToList();

        return View(data.OrderBy(x => x.s_code).ToList());
    }
    [SessionCheck]
    public async Task<IActionResult> DeletebehaviorAdddetails(int? id)
    {
        var datadel = await _context.behavioradd.FindAsync(id);
        await _context.Database.BeginTransactionAsync();
        try
        {

            string[] strurl = datadel.photourl.Split(',');
            for (int i = 0; i < strurl.Length; i++)
            {
                string pathdel = Path.Combine(this._env.WebRootPath, "Uploads/student/" + HttpContext.Session.GetString("s_code") + "/behavior", strurl[i]);
                System.IO.File.Delete(pathdel);//ลบ
            }
            _context.behavioradd.Remove(datadel);
            await _context.SaveChangesAsync();
            await _context.Database.CommitTransactionAsync();
        }
        catch (Exception ex)
        {
            await _context.Database.RollbackTransactionAsync();
        }

        return RedirectToAction("behaviorAdd_list", new { id = datadel.s_code });

    }
    public async Task<IActionResult> timeline(string id)
    {

        string b = "";
        if (id != null)
        {
            b = id.Replace("-", "");
            var sqlstu = await _context.student.Where(x => x.Idcard == b && x.s_staus == "1").AsNoTracking().FirstOrDefaultAsync();
            var sqlsetting = await _context.systemsetting.Where(x => x.s_code == sqlstu.studentcol).Include(x => x.Subdistricts).Include(x => x.Districts).Include(x => x.Provinces).AsNoTracking().FirstOrDefaultAsync();
            ViewBag.sqlstu = sqlstu;
            ViewBag.sqlsetting = sqlsetting;
            ViewBag.id = id;
            ViewBag.behavior = await _context.behavior.Where(x => x.ss_code == sqlstu.studentcol && x.s_floor == sqlstu.s_floor && x.room_id == sqlstu.room_id && x.s_year == sqlsetting.s_year && x.term == sqlsetting.term && x.s_code == sqlstu.s_code).ToListAsync();
            ViewBag.behavioradd = await _context.behavioradd.Where(x => x.ss_code == sqlstu.studentcol && x.s_floor == sqlstu.s_floor && x.room_id == sqlstu.room_id && x.s_year == sqlsetting.s_year && x.term == sqlsetting.term && x.s_code == sqlstu.s_code).ToListAsync();
            ViewBag.checkname = await _context.checkname.Where(x => x.ss_code == sqlstu.studentcol && x.s_year == sqlsetting.s_year && x.term == sqlsetting.term && x.s_code == sqlstu.s_code).ToListAsync();
            ViewBag.period = await _context.period.Where(x => x.s_code == sqlstu.studentcol && x.year == sqlsetting.s_year && x.term == sqlsetting.term && x.s_floor == sqlstu.s_floor && x.room_id == sqlstu.room_id).ToListAsync();
            ViewBag.teacher = await _context.teacher.Where(x => x.s_code == sqlstu.studentcol).ToListAsync();

            ViewBag.Hcouseregister = await _context.hcouseregister.Where(x => x.ss_code == sqlstu.studentcol && x.year == sqlsetting.s_year && x.term == sqlsetting.term && x.s_code == sqlstu.s_code).ToListAsync();


            ViewBag.Dcouseregister = await _context.dcouseregister.Where(x => x.ss_code == sqlstu.studentcol).ToListAsync();
            ViewBag.dcourses = await _context.dcourse.Where(x => x.s_code == sqlstu.studentcol).ToListAsync();

        }
        else
        {
            ViewBag.sqlstu = null;
            ViewBag.sqlsetting = null;
            ViewBag.id = null;
            ViewBag.checkname = null;
            ViewBag.teacher = null;
            ViewBag.Hcouseregister = null;
            ViewBag.Dcouseregister = null;
        }


        return View();
    }
    [SessionCheck]
    public async Task<IActionResult> behaviorlistdel(string level, int room)
    {
        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = level;

        ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), level), "name", "name");
        ViewBag.currentTyperoom = Convert.ToInt32(room);
        var sqldata = await _context.behavior.Where(x => x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.ss_code == HttpContext.Session.GetString("s_code")).Include(x => x.Student).Include(x => x.Account).ToListAsync();
        var data = sqldata;
        if (level != null)
        {
            data = data.Where(x => x.s_floor == level).ToList();
        }
        if (room != 0)
        {
            data = data.Where(x => x.room_id == room).ToList();
        }

        return View(data.OrderBy(x => x.s_code));
    }
    [SessionCheck]
    public async Task<IActionResult> behaviorlistdel_Delete(int? id)
    {
        var datadel = await _context.behavior.AsNoTracking().Where(x => x.b_id == id).FirstOrDefaultAsync();
        _context.behavior.Remove(datadel);
        await _context.SaveChangesAsync();
        ViewBag.levelData = new SelectList(_context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "level_id", "name");
        ViewBag.currentTypelevel = datadel.s_floor;

        ViewBag.roomData = new SelectList(Getlrrom1(HttpContext.Session.GetString("s_code"), datadel.s_floor), "name", "name");
        ViewBag.currentTyperoom = Convert.ToInt32(datadel.room_id);
        return RedirectToAction("behaviorlistdel");

    }
    [SessionCheck]
    public async Task<IActionResult> studentListuplevel()
    {
        var sqldata = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();
        sqldata = sqldata.OrderBy(x => x.s_floor).ToList();

        return View(sqldata.OrderBy(x => x.room_id));

    }
    [SessionCheck]
    public async Task<IActionResult> Insertstudentsuplevel(string data)
    {
        var sqllevel = await _context.level.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).OrderByDescending(x => x.id).ToListAsync();
        await _context.Database.BeginTransactionAsync();
        try
        {
            foreach (var a in sqllevel)
            {

                string[] str = a.level_id.Split('.');
                int l = Convert.ToInt32(str[1]) + 1;
                string namelevelnew = str[0] + "." + l;
                if (a.level_id == "ม.3")
                {
                    await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();
                    await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();
                    await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id && x.g_Code == 5).ExecuteDeleteAsync();
                    await _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();
                    await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).AsNoTracking()
               .ExecuteUpdateAsync(x => x.SetProperty(i => i.room_id, 0));
                }
                else if (a.level_id == "ม.6" || a.level_id == "ป.6")
                {
                    await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();
                    await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();
                    await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();
                    await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id && x.g_Code == 5).ExecuteDeleteAsync();
                    await _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();

                }
                else
                {
                    await _context.behavior.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();
                    await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();
                    await _context.behavioradd.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).ExecuteDeleteAsync();
                    await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id && x.g_Code == 5)
                        .ExecuteUpdateAsync(x => x.SetProperty(i => i.s_floor, namelevelnew));
                    await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_floor == a.level_id).AsNoTracking()
               .ExecuteUpdateAsync(x => x.SetProperty(i => i.s_floor, namelevelnew));
                }


            }
            await _context.behaviordetail.Where(x => x.ss_code == HttpContext.Session.GetString("s_code")).ExecuteDeleteAsync();
            await _context.homeroom.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ExecuteDeleteAsync();
            await _context.SaveChangesAsync();
            await _context.Database.CommitTransactionAsync();
            data = "ทำการเลื่อนชั้นเสร็จแล้ว";
        }
        catch (Exception ex)
        {
            await _context.Database.RollbackTransactionAsync();
            data = "ไม่สามารถเลื่อนชั้นได้กรุณาตรวจสอบ" + ex.ToString();
        }

        return Json(data);
    }
    [SessionCheck]
    public async Task<JsonResult> getUpdatesystemseting(string s_code, Boolean t, int m_id)
    {
        var data = new menumainregister();
        if (t == true)
        {
            data.s_code = s_code;
            data.m_id = m_id;
            data.status = "1";
            data.lastupdate = DateTime.Now;
            await _context.menumainregister.AddAsync(data);
            await _context.SaveChangesAsync();
        }
        else
        {
            await _context.menumainregister.Where(x => x.s_code == s_code && x.m_id == m_id).ExecuteDeleteAsync();
        }
        return Json("");
    }
    [SessionCheck]
    public async Task<IActionResult> settinguser()
    {
        ViewBag.datagroupData = new SelectList(_context.groupuser.ToList(), "g_Code", "g_Name");
        ViewBag.currentTypelevel = 0;

        ViewBag.teacherData = new SelectList(_context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToList(), "id", "Fullname");
        ViewBag.currentType = "";

        ViewBag.menuuser = _context.menumainregister.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).Include(x => x.Menumain).ToList();



        return View();
    }
    [SessionCheck]
    public async Task<JsonResult> settinguserlist(int u_id)
    {
        var data = _context.menusubregister.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.u_id == u_id).Include(x => x.Menusub).ToList();
        var data1 = _context.menusub.ToList();
        //  var serialized = JsonConvert.SerializeObject(data);

        List<menuregiteradd> menu = new List<menuregiteradd>();
        foreach (var i in data1)
        {
            var ck = false;
            var datack = data.Where(x => x.s_id == i.id).FirstOrDefault();

            if (datack != null)
            {
                ck = true;
            }


            menu.Add(new menuregiteradd
            {
                id = i.id,
                name_m = i.name,
                m_id = i.m_id,
                ck = ck


            });
        }

        // object dataObj = JsonConvert.DeserializeObject(serialized);
        return Json(menu);
        //  return Json(dataObj);
        //  return Content(serialized, "application/json");
    }
    [SessionCheck]
    public async Task<JsonResult> getinsertmenusetting(int u_id, Boolean t, int m_id)
    {
        var data = new menusubregister();
        if (t == true)
        {
            data.s_code = HttpContext.Session.GetString("s_code");
            data.s_id = m_id;
            data.u_id = u_id;
            data.m_id = _context.menusub.Where(x => x.id == m_id).FirstOrDefault().m_id;
            data.status = "1";

            data.lastupdate = DateTime.Now;
            await _context.menusubregister.AddAsync(data);
            await _context.SaveChangesAsync();
        }
        else
        {
            await _context.menusubregister.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_id == m_id && x.u_id == u_id).ExecuteDeleteAsync();
        }
        return Json(t);
    }
    [SessionCheck]
    public async Task<JsonResult> settinguserlistGroup(int g_id)
    {
        var data = _context.menusubregisterGroup.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_id == g_id).Include(x => x.Menusub).ToList();
        var data1 = _context.menusub.ToList();
        //  var serialized = JsonConvert.SerializeObject(data);

        List<menuregiteradd> menu = new List<menuregiteradd>();
        foreach (var i in data1)
        {
            var ck = false;
            var datack = data.Where(x => x.s_id == i.id).FirstOrDefault();

            if (datack != null)
            {
                ck = true;
            }
            menu.Add(new menuregiteradd
            {
                id = i.id,
                name_m = i.name,
                m_id = i.m_id,
                ck = ck

            });
        }
        // object dataObj = JsonConvert.DeserializeObject(serialized);
        return Json(menu);
        //  return Json(dataObj);
        //  return Content(serialized, "application/json");
    }
    [SessionCheck]
    public async Task<JsonResult> getinsertmenusettingGroup(int g_id, Boolean t, int m_id)
    {
        var sqldata = await _context.menusubregister.Where(x => x.s_code == HttpContext.Session.GetString("s_code")).ToListAsync();
        var datauser = await _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == g_id).ToListAsync();
        var data = new menusubregisterGroup();
        if (t == true)
        {
            data.s_code = HttpContext.Session.GetString("s_code");
            data.s_id = m_id;
            data.g_id = g_id;
            data.m_id = _context.menusub.Where(x => x.id == m_id).FirstOrDefault().m_id;
            data.status = "1";
            data.lastupdate = DateTime.Now;



            foreach (var i in datauser)
            {
                var sqldata1 = sqldata.Where(x => x.u_id == i.id && x.s_id == m_id).FirstOrDefault();
                if (sqldata1 == null)
                {
                    var data1 = new menusubregister();
                    data1.s_code = HttpContext.Session.GetString("s_code");
                    data1.s_id = m_id;
                    data1.u_id = i.id;
                    data1.m_id = _context.menusub.Where(x => x.id == m_id).FirstOrDefault().m_id;
                    data1.status = "1";
                    data1.lastupdate = DateTime.Now;

                    await _context.menusubregister.AddRangeAsync(data1);
                }

            }
            await _context.menusubregisterGroup.AddAsync(data);
            await _context.SaveChangesAsync();
        }
        else
        {
            await _context.menusubregisterGroup.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_id == m_id && x.g_id == g_id).ExecuteDeleteAsync();
            foreach (var i in datauser)
            {
                await _context.menusubregister.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_id == m_id && x.u_id == i.id).ExecuteDeleteAsync();
            }
        }
        return Json(t);
    }
    public async Task<IActionResult> checkrfid()
    {
        // Response.AddHeader("Refresh", "5");
        classgetmac classgetmac = new classgetmac();

        string mac = classgetmac.ShowNetworkInterfaces();
        return View();
    }
    public async Task<IActionResult> checkrfid1()
    {
        // Response.AddHeader("Refresh", "5");
        classgetmac classgetmac = new classgetmac();

        string mac = classgetmac.ShowNetworkInterfaces();
        return View();
    }
    public async Task<IActionResult> checkrfid2()
    {
        // Response.AddHeader("Refresh", "5");
        classgetmac classgetmac = new classgetmac();

        string mac = classgetmac.ShowNetworkInterfaces();
        return View();
    }
    [AllowAnonymous]
    public async Task<IActionResult> checkrfiddata(string idref)
    {

        string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        // var model1 = await _context.rfid.Where(x => x.idrfid == idref).AsNoTracking().FirstOrDefaultAsync();
        List<showfrid> model = new List<showfrid>();
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var connStr = configuration.GetConnectionString("DefaultConnection");
        //string connStr = "server=localhost;user=root;database=new_schema;port=3306;password=16102527";
        MySqlConnection conn = new MySqlConnection(connStr);

        try
        {
            conn.Open();
            string sql = "SELECT rfid.s_code as code, CONCAT(student.titleId,'',student.s_fname,' ',student.s_lname) as name,checkname.period as period,systemsetting.s_year ,systemsetting.term,room.token,room.level_id as level_id,room.name as roomname,systemsetting.s_name as s_name,systemsetting.s_code as ss_code,student.PhotoUrl as img";
            sql += " FROM rfid";
            sql += " INNER JOIN (student) ON (student.s_code=rfid.s_code) ";
            sql += " INNER JOIN (room) ON (rfid.ss_code=room.s_code and room.level_id=student.s_floor and room.name=student.room_id)";
            sql += " INNER JOIN (systemsetting) ON (systemsetting.s_code=rfid.ss_code)";
            sql += " LEFT JOIN (checkname) ON (rfid.s_code=checkname.s_code and checkdate='" + datethai + "' and period='0' or rfid.s_code=checkname.s_code and checkdate='" + datethai + "' and period='10') ";
            sql += " WHERE rfid.idrfid='" + idref + "'";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                model.Add(new showfrid()
                {
                    s_code = rdr["code"].ToString(),
                    ss_code = rdr["ss_code"].ToString(),
                    name = rdr["name"].ToString(),
                    img = rdr["img"].ToString(),
                    s_floor = rdr["level_id"].ToString(),
                    room_id = Convert.ToInt32(rdr["roomname"].ToString()),
                    s_year = rdr["s_year"].ToString(),
                    token = rdr["token"].ToString(),
                    period = rdr["period"].ToString(),
                    term = Convert.ToInt32(rdr["term"].ToString()),
                    s_name = rdr["s_name"].ToString()

                });

            }
            rdr.Close();
        }
        catch (Exception ex)
        {

        }
        // var model =  await _context.rfid.Where(x => x.idrfid == idref).Include(x=>x.Student).Include(x=>x.Systemsetting).Where(x=>x.Student.studentcol==x.ss_code).AsSplitQuery().FirstOrDefaultAsync();    
        if (model != null)
        {
            // var room = await _context.room.Where(x => x.s_code == model.Systemsetting.s_code && x.level_id == model.Student.s_floor && x.name == model.Student.room_id.ToString()).AsNoTracking().FirstOrDefaultAsync();
            //   var sqlcheckname = await _context.checkname.Where(x => x.checkdate == datethai  && x.s_code == model.s_code && x.ss_code == model.ss_code && x.s_year==model.Systemsetting.s_year&&x.term==model.Systemsetting.term).Where(x=>x.period=="0" || x.period=="10").AsNoTracking().ToListAsync();
            // var sqlcheckname1 = model.Where(x => x.period == "0").FirstOrDefault();
            if (model.Count == 1)
            {
                /*
                var sql =  new checkname();
                sql.s_code = model[0].s_code;
                sql.s_floor = model[0].s_floor;
                sql.room_id = model[0].room_id;
                sql.s_year = model[0].s_year;
                sql.term = model[0].term;
                sql.checkdate = datethai;
                sql.period = "0";
                sql.checkdate1 = DateTime.Now;
                sql.u_code = "";
                sql.ss_code = model[0].ss_code;
                sql.lastupdate = DateTime.Now;*/

                if (model[0].period == null || model[0].period == "")
                {

                    DateTime currentTime = DateTime.Now;
                    DateTime comparisonTime = DateTime.Today.AddHours(8.10);
                    //  DateTime comparisonTimeTurn = DateTime.Today.AddHours(8.5);
                    string st = "";
                    string cr1 = "";
                    if (currentTime > comparisonTime)
                    {
                        st = "มาสาย";
                        cr1 = "4";
                    }
                    else
                    {
                        cr1 = "1";
                        st = "ปกติ";
                    }

                    try
                    {
                        // conn.Open();
                        using MySqlCommand cmd = conn.CreateCommand();

                        cmd.CommandText = "INSERT INTO checkname (s_code, s_floor,room_id,s_year,term,checkdate,period,checkdate1,c1,u_code,ss_code,lastupdate) VALUES ('" + model[0].s_code + "', '" + model[0].s_floor + "'," + model[0].room_id + ",'" + model[0].s_year + "'," + model[0].term + ",'" + datethai + "','0',curdate(),'" + cr1 + "','','" + model[0].ss_code + "',curdate())";
                        int rowsAffected = cmd.ExecuteNonQuery();
                        string dateNow = currentTime.ToString("F", usDtfi);
                        string msgline = model[0].s_name + " " + model[0].s_floor + "/" + model[0].room_id + " " + model[0].name + " " + dateNow + " เข้าโรงเรียน สถานะ:" + st;
                        await _LineAlert.lineNotify(msgline, linecode);
                        await _LineAlert.lineNotify(msgline, model[0].token);
                    }

                    catch
                    {

                    }
                    finally
                    {
                        conn.Close();
                    }

                }
                else
                {
                    DateTime currentTime = DateTime.Now;
                    DateTime comparisonTimeTurn = DateTime.Today.AddHours(15.00);
                    if (currentTime > comparisonTimeTurn)
                    {

                        try
                        {
                            // conn.Open();
                            using MySqlCommand cmd = conn.CreateCommand();

                            cmd.CommandText = "INSERT INTO checkname (s_code, s_floor,room_id,s_year,term,checkdate,period,checkdate1,c1,u_code,ss_code,lastupdate) VALUES ('" + model[0].s_code + "', '" + model[0].s_floor + "'," + model[0].room_id + ",'" + model[0].s_year + "'," + model[0].term + ",'" + datethai + "','10',curdate(),'8','','" + model[0].ss_code + "',curdate())";
                            int rowsAffected = cmd.ExecuteNonQuery();
                            string dateNow = currentTime.ToString("F", usDtfi);
                            string msgline = "เช็คเวลาเลิกเรียน" + model[0].s_floor + "/" + model[0].room_id + " " + model[0].s_name + " " + model[0].name + " " + dateNow + "  สถานะ: เลิกเรียน";
                            await _LineAlert.lineNotify(msgline, linecode);
                            await _LineAlert.lineNotify(msgline, model[0].token);
                        }

                        catch
                        {

                        }
                        finally
                        {
                            conn.Close();
                        }
                    }
                }
                //  await _context.AddAsync(sql);

                //  await _context.SaveChangesAsync();
                ////ส่งไลน์
                ///
            }
            else
            {

                if (model[1].period == "10" || model[0].period == "10")
                {
                    try
                    {
                        DateTime currentTime = DateTime.Now;
                        // conn.Open();
                        using MySqlCommand cmd = conn.CreateCommand();

                        cmd.CommandText = "update checkname set checkdate1=curdate(),lastupdate=curdate() where s_code='" + model[1].s_code + "' and checkdate='" + datethai + "' and period='10'";
                        int rowsAffected = cmd.ExecuteNonQuery();
                        string dateNow = currentTime.ToString("F", usDtfi);
                        string msgline = "เช็คเวลาเลิกเรียน" + model[0].s_name + " " + model[0].name + " " + dateNow + "  สถานะ: กลับบ้าน";
                        await _LineAlert.lineNotify(msgline, linecode);
                        await _LineAlert.lineNotify(msgline, model[0].token);
                    }

                    catch
                    {

                    }
                    finally
                    {
                        conn.Close();
                    }
                }


                /*
                var sqlchecknam2 = sqlcheckname.Where(x => x.period == "10").FirstOrDefault();
                if (sqlchecknam2 == null)
                {
                    DateTime currentTime = DateTime.Now;
                    DateTime comparisonTimeTurn = DateTime.Today.AddHours(15.00);
                    if (currentTime > comparisonTimeTurn)
                    {
                        var sql = new checkname();
                        sql.s_code = model.s_code;
                        sql.s_floor = model.Student.s_floor;
                        sql.room_id = model.Student.room_id;
                        sql.s_year = model.Systemsetting.s_year;
                        sql.term = model.Systemsetting.term;
                        sql.checkdate = datethai;
                        sql.period = "10";
                        sql.checkdate1 = DateTime.Now;
                        sql.c1 = "8";
                        string st = "เลิกเรียน";
                        sql.u_code = "";
                        sql.ss_code = model.Systemsetting.s_code;
                        sql.lastupdate = DateTime.Now;
                        await _context.AddAsync(sql);

                        await _context.SaveChangesAsync();
                        ////ส่งไลน์
                        ///

                        string dateNow = currentTime.ToString("F", usDtfi);
                        string msgline = model.Systemsetting.s_name + " " + model.Student.titleId + "" + model.Student.s_fname + " " + model.Student.s_lname + " " + dateNow + "  สถานะ:" + st;
                        await  _LineAlert.lineNotify(msgline, linecode);
                        await   _LineAlert.lineNotify(msgline, room.token);
                    }
                }
                else
                {
                    if (sqlchecknam2.c1 == "10")
                    {
                        DateTime currentTime = DateTime.Now;
                        await _context.checkname.Where(x => x.checkdate == datethai && x.s_code == model.s_code && x.ss_code == model.ss_code && x.period == "10")
                            .ExecuteUpdateAsync(x => x.SetProperty(i => i.lastupdate, DateTime.Now));
                        string dateNow = currentTime.ToString("F", usDtfi);
                        string msgline = model.Systemsetting.s_name + " " + model.Student.titleId + "" + model.Student.s_fname + " " + model.Student.s_lname + " " + dateNow + "  สถานะ: เลิกเรียน";
                        await _LineAlert.lineNotify(msgline, linecode);
                        await _LineAlert.lineNotify(msgline, room.token);
                    }else if(sqlchecknam2.c1=="0")
                    {

                    }                   
                }
               */
            }
        }
        else
        {
            model = null;
        }

        showfrid showfrid = new showfrid();
        if (model.Count > 0)
        {
            showfrid = model[0];
        }
        else
        {
            showfrid = null;
        }

        return PartialView("_PopViewRfid", showfrid);

        // return Json(new { responseText = model });
    }
    [AllowAnonymous]
    public async Task<IActionResult> checkrfiddata1(string idref)
    {

        showfrid showfrid = new showfrid();
        var model = await _context.rfid.Where(x => x.idrfid == idref).Include(x => x.Student).Include(x => x.Systemsetting).AsSplitQuery().FirstOrDefaultAsync();
        if (model != null)
        {
            var dataroom = await _context.room.Where(x => x.s_code == model.ss_code && x.level_id == model.Student.s_floor && x.name == model.Student.room_id.ToString()).FirstOrDefaultAsync();

            showfrid.img = model.Student.PhotoUrl;
            showfrid.name = model.Student.titleId + "" + model.Student.s_fname + " " + model.Student.s_lname;
            showfrid.s_name = model.Systemsetting.s_name;
            showfrid.s_year = model.Systemsetting.s_year;
            showfrid.term = model.Systemsetting.term;
            showfrid.s_floor = model.Student.s_floor;
            showfrid.room_id = model.Student.room_id ?? 0;
            showfrid.ss_code = model.ss_code;
            showfrid.token = dataroom.token;
            showfrid.botToken = dataroom.botToken;
            showfrid.chatId = dataroom.chatId;

            // InsertRfiddata(showfrid);
            // Task.Run(() => InsertCheckname1(showfrid)).ConfigureAwait(false).GetAwaiter(); 
        }
        else
        {
            showfrid = null;

        }
        return PartialView("_PopViewRfid", showfrid);

    }
    [AllowAnonymous]
    public async Task<IActionResult> checkrfiddata2(string idref)
    {

        showfrid showfrid = new showfrid();
        var model = await _context.rfid.Where(x => x.idrfid == idref).Include(x => x.Student).Include(x => x.Systemsetting).AsSplitQuery().FirstOrDefaultAsync();
        if (model != null)
        {
            var dataroom = await _context.room.Where(x => x.s_code == model.ss_code && x.level_id == model.Student.s_floor && x.name == model.Student.room_id.ToString()).FirstOrDefaultAsync();

            showfrid.img = model.Student.PhotoUrl;
            showfrid.name = model.Student.titleId + "" + model.Student.s_fname + " " + model.Student.s_lname;
            showfrid.s_name = model.Systemsetting.s_name;
            showfrid.s_year = model.Systemsetting.s_year;
            showfrid.term = model.Systemsetting.term;
            showfrid.s_floor = model.Student.s_floor;
            showfrid.room_id = model.Student.room_id ?? 0;
            showfrid.ss_code = model.ss_code;
            showfrid.token = dataroom.token;
            showfrid.s_code = model.s_code;
            showfrid.botToken = dataroom.botToken;
            showfrid.chatId = dataroom.chatId;


            await InsertRfiddata(showfrid);
            // Task.Run(() => InsertCheckname1(showfrid)).ConfigureAwait(false).GetAwaiter(); 
        }
        else
        {
            showfrid = null;

        }
        return PartialView("_PopViewRfid", showfrid);

    }
    [AllowAnonymous]
    public async Task<IActionResult> checkrfiddata3(string idref)
    {

        showfrid showfrid = new showfrid();
        var model = await _context.rfid.Where(x => x.idrfid == idref).Include(x => x.Student).Include(x => x.Systemsetting).AsSplitQuery().FirstOrDefaultAsync();
        if (model != null)
        {
            var dataroom = await _context.room.Where(x => x.s_code == model.ss_code && x.level_id == model.Student.s_floor && x.name == model.Student.room_id.ToString()).FirstOrDefaultAsync();

            showfrid.img = model.Student.PhotoUrl;
            showfrid.name = model.Student.titleId + "" + model.Student.s_fname + " " + model.Student.s_lname;
            showfrid.s_name = model.Systemsetting.s_name;
            showfrid.s_year = model.Systemsetting.s_year;
            showfrid.term = model.Systemsetting.term;
            showfrid.s_floor = model.Student.s_floor;
            showfrid.room_id = model.Student.room_id ?? 0;
            showfrid.ss_code = model.ss_code;
            showfrid.token = dataroom.token;
            showfrid.s_code = model.s_code;
            showfrid.botToken = dataroom.botToken;
            showfrid.chatId = dataroom.chatId;
            await InsertRfiddata1(showfrid);
            // Task.Run(() => InsertCheckname1(showfrid)).ConfigureAwait(false).GetAwaiter(); 
        }
        else
        {
            showfrid = null;

        }
        return PartialView("_PopViewRfid", showfrid);

    }
    [AllowAnonymous]
    public async Task<IActionResult> checkrfiddata4(string idref)
    {

        showfrid showfrid = new showfrid();
        var model = await _context.rfid.Where(x => x.idrfid == idref).Include(x => x.Student).Include(x => x.Systemsetting).AsSplitQuery().FirstOrDefaultAsync();
        if (model != null)
        {
            var dataroom = await _context.room.Where(x => x.s_code == model.ss_code && x.level_id == model.Student.s_floor && x.name == model.Student.room_id.ToString()).FirstOrDefaultAsync();

            showfrid.img = model.Student.PhotoUrl;
            showfrid.name = model.Student.titleId + "" + model.Student.s_fname + " " + model.Student.s_lname;
            showfrid.s_name = model.Systemsetting.s_name;
            showfrid.s_year = model.Systemsetting.s_year;
            showfrid.term = model.Systemsetting.term;
            showfrid.s_floor = model.Student.s_floor;
            showfrid.room_id = model.Student.room_id ?? 0;
            showfrid.ss_code = model.ss_code;
            showfrid.token = dataroom.token;
            showfrid.s_code = model.s_code;
            showfrid.botToken = dataroom.botToken;
            showfrid.chatId = dataroom.chatId;
            await InsertRfiddata2(showfrid);
            // Task.Run(() => InsertCheckname1(showfrid)).ConfigureAwait(false).GetAwaiter(); 
        }
        else
        {
            showfrid = null;

        }
        return PartialView("_PopViewRfid", showfrid);

    }
    private async Task<IActionResult> InsertRfiddata(showfrid data)
    {

        string dateNow = DateTime.Now.ToString("F", usDtfi);
        string msgline = "เช็คการสแกนบัตร " + data.name;
        string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        var datacheckname = await _context.checkname.Where(x => x.ss_code == data.ss_code && x.s_year == data.s_year && x.term == data.term && x.s_code == data.s_code && x.checkdate == datethai).ToListAsync();
        var sql = new checkname();
        sql.s_code = data.s_code;
        sql.s_floor = data.s_floor;
        sql.room_id = data.room_id;
        sql.s_year = data.s_year;
        sql.term = data.term;
        sql.checkdate = datethai;

        sql.checkdate1 = DateTime.Now;
        sql.u_code = "";
        sql.ss_code = data.ss_code;
        sql.status = "1";
        sql.lastupdate = DateTime.Now;
        if (datacheckname.Count == 0)
        {
            sql.period = "0";
            DateTime currentTime = DateTime.Now;
            DateTime comparisonTime = DateTime.Today.AddHours(08.10);

            string st = "";
            string cr1 = "";
            if (currentTime > comparisonTime)
            {
                st = "มาสาย";
                cr1 = "4";
                //ตัดคะแนน
            }
            else
            {
                cr1 = "1";
                st = "ปกติ";
            }

            sql.c1 = cr1;
            msgline += " เข้าโรงเรียน : " + dateNow + " สถานะ : " + st;
            await _context.AddAsync(sql);
            await _context.SaveChangesAsync();
        }
        else
        {
            var sql1 = datacheckname.Where(x => x.period == "0").FirstOrDefault();
            if (sql1 != null)
            {
                DateTime currentTime = DateTime.Now;
                DateTime comparisonTime = DateTime.Today.AddHours(15.10);
                if (currentTime < comparisonTime)
                {
                    string cr1 = "";
                    if (sql1.c1 == "2")
                    {
                        await _context.checkname.Where(x => x.c_id == sql1.c_id)
                           .ExecuteUpdateAsync(x => x.SetProperty(i => i.checkdate1, DateTime.Now)
                           .SetProperty(i => i.c1, "4")
                           );
                        msgline += " เข้าโรงเรียน : " + dateNow + " สถานะ : มาสาย";
                    }
                    else
                    {

                        if (sql1.c1 == "4")
                        {
                            cr1 = "มาสาย";
                        }
                        if (sql1.c1 == "3")
                        {
                            cr1 = "ลา";
                        }
                        else
                        {
                            cr1 = "ปกติ";
                        }
                        DateTime d = Convert.ToDateTime(sql1.checkdate1);
                        msgline += " มีการสแกนบัตรเข้าโรงเรียนแล้วเมื่อ " + d.ToString("F", usDtfi) + " สถานะ : " + cr1;
                    }
                }
                else
                {
                    var sql10 = datacheckname.Where(x => x.period == "10").FirstOrDefault();
                    if (sql10 == null)
                    {

                        sql.period = "10";
                        sql.c1 = "11";
                        await _context.AddAsync(sql);
                        await _context.SaveChangesAsync();

                    }
                    else
                    {
                        await _context.checkname.Where(x => x.c_id == sql10.c_id)
                            .ExecuteUpdateAsync(x => x.SetProperty(i => i.checkdate1, DateTime.Now));
                    }
                    msgline += " เลิกโรงเรียน " + dateNow + " สถานะ:กลับบ้าน";
                }
            }

        }
        //  sendlinetoken(msgline, data.token);
        await _telegramAlert.SendMessageAsync(msgline, data.botToken, data.chatId);
        await _telegramAlert.SendMessageAsync(msgline, botTokenAdmin, chatIdAdmin);
        return Ok();
    }
    private async Task<IActionResult> InsertRfiddata1(showfrid data)
    {


        Dayof dayof = new Dayof();
        string dateNow = DateTime.Now.ToString("F", usDtfi);
        DateTime _dateTime = DateTime.Now;
        string msgline = "เช็คการสแกนบัตร " + data.name;
        string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

        var datacheckname = await _context.checkname.Where(x => x.ss_code == data.ss_code && x.s_year == data.s_year && x.term == data.term && x.s_code == data.s_code && x.checkdate == datethai).ToListAsync();
        var sql = new checkname();
        sql.s_code = data.s_code;
        sql.s_floor = data.s_floor;
        sql.room_id = data.room_id;
        sql.s_year = data.s_year;
        sql.term = data.term;
        sql.checkdate = datethai;

        sql.checkdate1 = DateTime.Now;
        sql.u_code = "";
        sql.ss_code = data.ss_code;
        sql.lastupdate = DateTime.Now;
        sql.period = "0";
        sql.c1 = "1";
        if (dayof.genDay(_dateTime) == "ศุกร์")
        {
            if (datacheckname.Count == 0)
            {
                sql.status = "out";
                msgline += " ออกจากโรงเรียน : " + dateNow + " สถานะ : กลับบ้าน";
                await _context.AddAsync(sql);
                await _context.SaveChangesAsync();
            }
            else
            {
                msgline += " ออกจากโรงเรียน : " + dateNow + " สถานะ : มีการสแกนบัตรออกจากโรงเรียนอยู่แล้ว";
            }

        }
        else if (dayof.genDay(_dateTime) != "อาทิตย์")
        {
            if (datacheckname.Count == 0)
            {
                sql.status = "in";
                msgline += " เข้าโรงเรียน : " + dateNow + " สถานะ : ปกติ";
                await _context.AddAsync(sql);
                await _context.SaveChangesAsync();
            }
            else
            {
                msgline += " เข้าโรงเรียน : " + dateNow + " สถานะ : มีการสแกนบัตรเข้าโรงเรียนอยู่แล้ว";
            }

        }

        sendlinetoken(msgline, data.token);
        return Ok();
    }
    private async Task<IActionResult> InsertRfiddata2(showfrid data)
    {


        Dayof dayof = new Dayof();
        string dateNow = DateTime.Now.ToString("F", usDtfi);
        DateTime _dateTime = DateTime.Now;
        string msgline = "เช็คการสแกนบัตร " + data.name;
        string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

        var datacheckname = await _context.checkname.Where(x => x.ss_code == data.ss_code && x.s_year == data.s_year && x.term == data.term && x.s_code == data.s_code && x.checkdate == datethai && x.period == "00").ToListAsync();
        var sql = new checkname();
        sql.s_code = data.s_code;
        sql.s_floor = data.s_floor;
        sql.room_id = data.room_id;
        sql.s_year = data.s_year;
        sql.term = data.term;
        sql.checkdate = datethai;

        sql.checkdate1 = DateTime.Now;
        sql.u_code = "";
        sql.ss_code = data.ss_code;
        sql.lastupdate = DateTime.Now;
        sql.period = "00";
        sql.c1 = "1";
        if (dayof.genDay(_dateTime) != "เสาร์" || dayof.genDay(_dateTime) != "อาทิตย์")
        {
            if ((datacheckname.Count % 2) == 0)
            {

                sql.status = "out";
                msgline += " ออกจากหอพักเข้าโรงเรียน : " + dateNow + " สถานะ : ออกจากหอพักไปโรงเรียน";
                await _context.AddAsync(sql);
                await _context.SaveChangesAsync();
            }
            else
            {
                sql.status = "in";
                msgline += " ออกจากโรงเรียนเข้าหอพัก : " + dateNow + " สถานะ : กลับหอพัก";
                await _context.AddAsync(sql);
                await _context.SaveChangesAsync();
            }
        }
        sendlinetoken(msgline, data.token);
        return Ok();
    }
    private async Task<IActionResult> sendlinetoken(string msg, string token)
    {
        await _LineAlert.lineNotify(msg, linecode);
        await _LineAlert.lineNotify(msg, token);
        return Ok();
    }
    public async Task<IActionResult> checknamesublist(string s_floor, int room_id)
    {
        var data1 = await _context.checkname.Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term") && x.s_floor == s_floor && x.room_id == room_id && x.period == "0").OrderByDescending(x => x.lastupdate).ToListAsync();
        ViewBag.s_floor = s_floor;
        ViewBag.room_id = room_id;

        ViewBag.dataHead = data1;
        IQueryable<student> data;
        data = _context.student.Where(x => x.s_floor == s_floor && x.room_id == room_id && x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1");
        return View(data.OrderBy(x => x.s_code).ToList());
        //   return View();
    }
    [SessionCheck]
    public async Task<IActionResult> updateimgstudents(IList<IFormFile> files, string s_code)
    {

        var sqldata = await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == s_code && x.s_staus == "1").AsNoTracking().FirstOrDefaultAsync();
        if (sqldata != null)
        {
            string wwwPath = this._env.WebRootPath;
            string contentPath = this._env.ContentRootPath;
            string path = System.IO.Path.Combine(this._env.WebRootPath, "Uploads/student/" + HttpContext.Session.GetString("s_code") + "/pic");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            ///อ่านไฟล์
            try
            {
                int maxWidth = 1024;
                int maxHeight = 768;
                var newHeight = 0;
                var newWidth = 0;

                foreach (IFormFile source in files)
                {
                    string imgname1 = s_code + ".jpg";
                    using var image1 = SixLabors.ImageSharp.Image.Load(source.OpenReadStream());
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

                    await _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_code == s_code)
                        .ExecuteUpdateAsync(x => x.SetProperty(i => i.PhotoUrl, imgname1));
                }

            }
            catch (Exception ex)
            {
                // Handle any exceptions that may occur during the process
                // You can log the error, return an error response, or take appropriate action.
            }
        }
        return Json("");
    }
    public IActionResult CompareFace()
    {
        return View();
    }

    // ฟังก์ชันเปรียบเทียบใบหน้า

    [SessionCheck]
    public async Task<IActionResult> HolidayList()
    {
        var data = await _context.holidays.Where(x => x.SchoolCode == HttpContext.Session.GetString("s_code") && x.year == HttpContext.Session.GetString("year") && x.term == HttpContext.Session.GetInt32("term")).ToListAsync();
        return View(data);
    }
    [SessionCheck]
    public async Task<IActionResult> HolidayAdd()
    {
        return View();
    }
    [SessionCheck]
    [HttpPost]
    public async Task<IActionResult> SaveHoliday(HolidayViewModel model)
    {
        if (ModelState.IsValid)
        {
            var exists = await _context.holidays
                .AnyAsync(h => h.SchoolCode == HttpContext.Session.GetString("s_code") && h.year == HttpContext.Session.GetString("year") && h.term == HttpContext.Session.GetInt32("term") && h.HolidayDate == model.HolidayDate);

            if (exists)
            {
                ModelState.AddModelError("", "วันหยุดนี้ได้บันทึกไว้แล้วสำหรับโรงเรียนนี้");
                return View(model);
            }

            var holiday = new Holidays
            {
                SchoolCode = HttpContext.Session.GetString("s_code"),
                year = HttpContext.Session.GetString("year"),
                term = (int)HttpContext.Session.GetInt32("term"),
                HolidayDate = model.HolidayDate,
                HolidayName = model.HolidayName,
                checkname = model.checkname,
                Description = model.Description,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.holidays.Add(holiday);
            await _context.SaveChangesAsync();

            return RedirectToAction("HolidayList");
        }

        return View(model);
    }
    [SessionCheck]
    public async Task<IActionResult> DeleteHoliday(int id)
    {
        var holiday = await _context.holidays.FindAsync(id); // ค้นหา Holiday ด้วย Primary Key
        if (holiday == null)
        {
            return NotFound(new { message = "ไม่พบข้อมูลที่ต้องการลบ" });
        }

        _context.holidays.Remove(holiday); // ลบข้อมูล
        await _context.SaveChangesAsync(); // บันทึกการเปลี่ยนแปลงในฐานข้อมูล

        return RedirectToAction("HolidayList");
    }
    [HttpGet]
    public async Task<IActionResult> EditHoliday(int id)
    {
        var holiday = await _context.holidays.FindAsync(id);
        if (holiday == null)
        {
            return NotFound(new { message = "ไม่พบข้อมูลวันหยุด" });
        }

        return PartialView("_EditHolidayModal", holiday); // แสดงแบบฟอร์มใน Modal
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditHoliday(Holidays model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "ข้อมูลไม่ถูกต้อง" });
        }

        var holiday = await _context.holidays.FindAsync(model.HolidayId);
        if (holiday == null)
        {
            return NotFound(new { message = "ไม่พบข้อมูลวันหยุด" });
        }

        // อัปเดตข้อมูล
        holiday.SchoolCode = model.SchoolCode;
        holiday.year = model.year;
        holiday.term = model.term;
        holiday.HolidayDate = model.HolidayDate;
        holiday.HolidayName = model.HolidayName;
        holiday.checkname = model.checkname;
        holiday.Description = model.Description;
        holiday.UpdatedAt = System.DateTime.Now;

        _context.holidays.Update(holiday);
        await _context.SaveChangesAsync();

        return Ok(new { message = "แก้ไขข้อมูลสำเร็จ" });
    }
    private readonly Dayof dayof = new Dayof();
    [HttpPost]
    public async Task<IActionResult> updateHoliday(int id)
    {
        var holiday = await _context.holidays.FindAsync(id); // ค้นหา Holiday ด้วย Primary Key
        if (holiday == null)
        {
            return NotFound(new { message = "ไม่พบข้อมูลที่ต้องการอัพเดท" });
        }
        string datethai = holiday.HolidayDate.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
        var datasetting = _context.systemsetting.AsNoTracking().Where(x => x.s_code == HttpContext.Session.GetString("s_code")).FirstOrDefault();
        var datap = await _context.period
                                .AsNoTracking()
                                .Where(x => x.s_code == datasetting.s_code &&
                                            x.year == datasetting.s_year &&
                                x.term == datasetting.term &&
                                            x.period_day == dayof.genDay(holiday.HolidayDate))
                                .ToListAsync();
        var allChecknames = new List<checkname>();
        var datacheckname = await _context.checkname.AsNoTracking().Where(x => x.ss_code == HttpContext.Session.GetString("s_code") && x.checkdate == datethai).ToListAsync();
        var datastudentsAll = await _context.student.AsNoTracking().Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").ToListAsync();

        foreach (var dr in datap)
        {
            // ดึงข้อมูลนักเรียนที่เกี่ยวข้องในครั้งเดียว
            var datastudents = datastudentsAll
                .Where(x => x.studentcol == dr.s_code &&
                            x.s_floor == dr.s_floor &&
                            x.room_id == dr.room_id &&
                            x.s_staus == "1")
                .ToList();

            // ดึงข้อมูลครูที่เกี่ยวข้องในครั้งเดียว
            var dataacc = await _context.account
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.idref == dr.teacher_code && x.s_code == dr.s_code);


            foreach (var d in datastudents)
            {
                // ตรวจสอบว่า checkname มีข้อมูลอยู่แล้วหรือไม่
                var existingCheck = datacheckname.FirstOrDefault(x =>
                    x.ss_code == dr.s_code &&
                    x.s_floor == dr.s_floor &&
                    x.room_id == dr.room_id &&
                    x.s_code == d.s_code &&
                    x.s_year == dr.year &&
                    x.term == dr.term &&
                    x.period == dr.period_id.ToString() &&
                    x.checkdate == datethai
                    );
                if (existingCheck != null)
                {
                    // อัปเดตเฉพาะ c1 และ lastupdate
                    existingCheck.c1 = holiday.checkname; // รหัสสถานะสำหรับวันหยุด
                    existingCheck.lastupdate = holiday.HolidayDate;
                }
                else
                {
                    // ถ้าไม่มีข้อมูล ให้เพิ่มรายการใหม่
                    allChecknames.Add(new checkname
                    {
                        ss_code = dr.s_code,
                        s_floor = dr.s_floor,
                        room_id = dr.room_id,
                        s_code = d.s_code,
                        s_year = dr.year,
                        term = dr.term,
                        checkdate = datethai,
                        checkdate1 = holiday.HolidayDate,
                        period = dr.period_id.ToString(),
                        c1 = holiday.checkname,
                        u_code = dataacc?.id.ToString(),
                        c_code = dr.subject_id,
                        status = "1",
                        lastupdate = holiday.HolidayDate
                    });
                }
            }
        }
        try
        {
            // เพิ่มข้อมูล checkname ทั้งหมดในครั้งเดียว
            if (allChecknames.Any())
            {
                const int batchSize = 1000; // จำนวนข้อมูลต่อ Batch
                var batches = allChecknames.Chunk(batchSize);

                foreach (var batch in batches)
                {
                    await RetryAsync(async () =>
                    {
                        await _context.checkname.AddRangeAsync(batch);
                        await _context.SaveChangesAsync();
                    }, 3, TimeSpan.FromSeconds(5));
                }
            }
            string msg = string.Empty;

            if (holiday.checkname == "8")
            {
                // วันหยุด
                msg = $"เนื่องจากวันที่ {datethai} เป็นวันหยุด ระบบได้ทำการเช็คชื่อให้แล้ว ^_^";
            }
            else if (holiday.checkname == "9")
            {
                // วันสอบ
                msg = $"เนื่องจากวันที่ {datethai} เป็นวันสอบ ระบบได้ทำการเช็คชื่อให้แล้ว ^_^";
            }
            await _LineAlert.lineNotify(msg, linecode);
            await _LineAlert.lineNotify(msg, datasetting.Token);
            return Ok(new { message = "อัพเดทข้อมูลสำเร็จ" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }

    }
    private async Task RetryAsync(Func<Task> action, int maxRetryAttempts, TimeSpan delay)
    {
        int attempt = 0;
        while (attempt < maxRetryAttempts)
        {
            try
            {
                await action();
                return; // หากสำเร็จให้หยุดการพยายาม
            }
            catch (Exception ex)
            {
                attempt++;
                if (attempt >= maxRetryAttempts)
                {
                    throw; // หากเกินจำนวนครั้งที่กำหนด ให้โยน Exception
                }

                // Log ข้อผิดพลาด
                _logger.LogWarning(ex, $"พยายามบันทึกครั้งที่ {attempt} ล้มเหลว กำลังลองใหม่...");
                await Task.Delay(delay); // รอเวลาก่อนพยายามใหม่
            }
        }
    }
    [HttpPost]
    public IActionResult Restore(string id)
    {
        _context.Database.BeginTransaction();
        try
        {
            var record = _context.student.Where(s => s.s_code == id && s.studentcol == HttpContext.Session.GetString("s_code"))
          .ExecuteUpdate(x => x.SetProperty(i => i.s_staus, "1"));
            _context.studentdeletereasons.Where(x => x.s_code == id && x.SchoolId == HttpContext.Session.GetString("s_code")).ExecuteDelete();
            _context.Database.CommitTransaction();
        }
        catch (Exception ex)
        {
            _context.Database.RollbackTransaction();
            TempData["Error"] = "ไม่พบข้อมูลที่ต้องการกู้คืน" + ex.ToString();
        }
        return RedirectToAction("DeletedStudents");
    }
    [HttpGet("ExportToExcel")]
    public async Task<IActionResult> ExportStudents(string room = "", string status = "")
    {
        var query = _context.student.Where(x => x.studentcol == HttpContext.Session.GetString("s_code") && x.s_staus == "1").AsQueryable();

        // เงื่อนไขที่ผู้ใช้เลือก
        if (!string.IsNullOrEmpty(room))
            query = query.Where(x => x.room_id.ToString() == room);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(x => x.s_staus == status);

        var data = await query.OrderBy(x => x.s_code).ToListAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Students");

        // Header
        worksheet.Cell(1, 1).Value = "รหัสนักเรียน";
        worksheet.Cell(1, 2).Value = "คำนำหน้า";
        worksheet.Cell(1, 3).Value = "ชื่อ";
        worksheet.Cell(1, 4).Value = "สกุล";
        worksheet.Cell(1, 5).Value = "รหัสบัตรประชาชน";
        worksheet.Cell(1, 6).Value = "ชั้น";
        worksheet.Cell(1, 7).Value = "ห้อง";
        int row = 2;
        foreach (var item in data)
        {
            worksheet.Cell(row, 1).Value = item.s_code;
            worksheet.Cell(row, 2).Value = item.titleId;
            worksheet.Cell(row, 3).Value = item.s_fname;
            worksheet.Cell(row, 4).Value = item.s_lname;
            worksheet.Cell(row, 5).Value = item.Idcard;
            worksheet.Cell(row, 6).Value = item.s_floor;
            worksheet.Cell(row, 7).Value = item.room_id;
            row++;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        string fileName = $"student_export_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }
}