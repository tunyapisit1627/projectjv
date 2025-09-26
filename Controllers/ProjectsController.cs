using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using projectjv.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
    public class ProjectsController : BaseController
    {
        private readonly ILogger<ProjectsController> _logger;
        private readonly DotnetCoreDbContext _context;
        private readonly Telegramalert _telegramAlert;
        private readonly IWebHostEnvironment _env;
        private readonly LineAlert _LineAlert = new LineAlert();
        private static readonly string botToken = "7763196787:AAFnU_LOXZVnuUuxSp6q054aOgBLqmg7mXw";
        private static readonly string chatId = "5900486180";

        // GET: /<controller>/
        public ProjectsController(ILogger<ProjectsController> logger, DotnetCoreDbContext context, IWebHostEnvironment env, Telegramalert telegramAlert)
        {
            _logger = logger;
            _context = context;
            _env = env;
            _telegramAlert = telegramAlert;

        }
        public IActionResult frmprojects_setting()
        {
            var data = _context.projectssetting.Where(x => x.SchoolCode == HttpContext.Session.GetString("s_code")).FirstOrDefault();
            return View(data);
        }
        [HttpPost]
        public IActionResult SaveProject(projectssetting model)
        {
            model.SchoolCode = HttpContext.Session.GetString("s_code");
            if (!ModelState.IsValid)
            {
                return View("frmprojects_setting", model);
            }
            if (model.Id == 0)
            {
                Console.WriteLine($"บันทึก: {model.SchoolCode}");
                _context.projectssetting.Add(model);
                _context.SaveChanges();
            }
            else
            {
                _context.projectssetting.Update(model);
                _context.SaveChanges();
            }
            // บันทึกข้อมูลลง Database
           
            //return RedirectToAction("Index");
            return RedirectToAction("frmprojects_setting");

        }
        [SessionCheck]
        public IActionResult frmAnnualProject(int year)
        {
            var data = _context.annualproject.ToList();

            return View(data.OrderBy(x=>x.Id));
        }
        [SessionCheck]
        // GET: หน้าเพิ่มข้อมูล
        public IActionResult frmAnnualProjectAdd()
        {
            ViewBag.FiscalYears = _context.projectssetting
                .OrderByDescending(p => p.FiscalYear)
                .Select(p => p.FiscalYear)
                .Distinct()
                .ToList();

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> frmAnnualProjectAdd(AnnualProject model)
        {
            var projectSetting = _context.projectssetting.FirstOrDefault(x => x.FiscalYear == model.FiscalYear);
            if (projectSetting != null)
            {
                model.ProjectSettingId = projectSetting.Id;
            }
            if (ModelState.IsValid)
            {
                // ตรวจสอบว่ามีโครงการที่ใช้ Code, Name, และ FiscalYear ซ้ำหรือไม่
                bool isDuplicate = await _context.annualproject.AnyAsync(p =>
                    p.Code == model.Code &&
                    p.Name == model.Name &&
                    p.FiscalYear == model.FiscalYear);
                // ตรวจสอบว่ามีโครงการที่ใช้ Code, Name, และ FiscalYear ซ้ำหรือไม่
                bool isDuplicate1 = await _context.annualproject.AnyAsync(p =>
                    p.Code == model.Code &&
                    p.FiscalYear == model.FiscalYear);

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "โครงการนี้มีอยู่แล้วในระบบ กรุณาตรวจสอบข้อมูลอีกครั้ง");
                    ViewBag.FiscalYears = _context.projectssetting
              .OrderByDescending(p => p.FiscalYear)
              .Select(p => p.FiscalYear)
              .Distinct()
              .ToList();
                    return View(model);
                }
                if (isDuplicate1)
                {
                    ModelState.AddModelError("", "รหัสโครงการนี้มีอยู่แล้วในระบบ กรุณาตรวจสอบข้อมูลอีกครั้ง");
                    ViewBag.FiscalYears = _context.projectssetting
              .OrderByDescending(p => p.FiscalYear)
              .Select(p => p.FiscalYear)
              .Distinct()
              .ToList();
                    return View(model);
                }

                _context.annualproject.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(frmAnnualProject));
            }
            ViewBag.FiscalYears = _context.projectssetting
               .OrderByDescending(p => p.FiscalYear)
               .Select(p => p.FiscalYear)
               .Distinct()
               .ToList();
            return View(model);
        }
        [SessionCheck]
        public async Task<IActionResult> frmAnnualProjectEdit(int id)
        {
            var project = await _context.annualproject.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            // ดึงปีงบประมาณจาก ProjectSetting ที่เป็นปัจจุบัน
            ViewBag.FiscalYears = _context.projectssetting
                .Select(p => new SelectListItem { Value = p.FiscalYear.ToString(), Text = p.FiscalYear.ToString() })
                .ToList();

            return View(project);
        }
        [SessionCheck]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> frmAnnualProjectEdit(int id, AnnualProject model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                bool isDuplicate = await _context.annualproject.AnyAsync(p =>
                    p.Id != id &&
                    p.Code == model.Code &&
                    p.Name == model.Name &&
                    p.FiscalYear == model.FiscalYear);

                if (isDuplicate)
                {
                    ModelState.AddModelError("", "โครงการนี้มีอยู่แล้วในระบบ กรุณาตรวจสอบข้อมูลอีกครั้ง");
                    ViewBag.FiscalYears = await _context.projectssetting
                        .Select(p => new SelectListItem
                        {
                            Value = p.FiscalYear.ToString(),
                            Text = p.FiscalYear.ToString()
                        })
                        .ToListAsync();
                    return View(model);
                }

                var projectSetting = await _context.projectssetting.FirstOrDefaultAsync(x => x.FiscalYear == model.FiscalYear);
                if (projectSetting == null)
                {
                    ModelState.AddModelError("FiscalYear", "ไม่พบปีงบประมาณที่เลือก");
                    ViewBag.FiscalYears = await _context.projectssetting
                        .Select(p => new SelectListItem
                        {
                            Value = p.FiscalYear.ToString(),
                            Text = p.FiscalYear.ToString()
                        })
                        .ToListAsync();
                    return View(model);
                }

                model.ProjectSettingId = projectSetting.Id;

                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.annualproject.Any(e => e.Id == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(frmAnnualProject));
            }

            // ถ้าตรวจสอบไม่ผ่าน ต้องส่ง ViewBag.FiscalYears กลับไปด้วย
            ViewBag.FiscalYears = await _context.projectssetting
                .Select(p => new SelectListItem
                {
                    Value = p.FiscalYear.ToString(),
                    Text = p.FiscalYear.ToString()
                })
                .ToListAsync();

            return View(model);
        }
        // POST: ลบข้อมูล
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> frmAnnualProjectDelete(int id)
        {
            var project = await _context.annualproject.FindAsync(id);
            if (project != null)
            {
                _context.annualproject.Remove(project);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(frmAnnualProject));
        }
        [SessionCheck]
        public async Task<IActionResult> frmMainActivity()
        {
            var mainActivities = await _context.mainactivity
                .Include(ma => ma.Responsible)
        .Include(ma => ma.SubActivities) // ดึงกิจกรรมย่อยมาพร้อมกัน
            .ThenInclude(sa => sa.BudgetTypes) // ดึงข้อมูลงบประมาณของกิจกรรมย่อย
            .Where(x=>x.Project.status=="1")
        .ToListAsync();

            return View(mainActivities);
          //  var data = await _context.MainActivity.ToListAsync();
            //return View(data.OrderBy(x=>x.Id));
        }
        [SessionCheck]
        public async Task<IActionResult> frmMainActivityAll()
        {
            var mainActivities = await _context.mainactivity
                .Include(ma => ma.Responsible)
        .Include(ma => ma.SubActivities) // ดึงกิจกรรมย่อยมาพร้อมกัน
            .ThenInclude(sa => sa.BudgetTypes) // ดึงข้อมูลงบประมาณของกิจกรรมย่อย
            .Where(x => x.Project.status == "1")
        .ToListAsync();

            return View(mainActivities);
            //  var data = await _context.MainActivity.ToListAsync();
            //return View(data.OrderBy(x=>x.Id));
        }
        [SessionCheck]
        public async Task<IActionResult> frmCreateMainActivity()
        {
            ViewBag.Projects = new SelectList(_context.annualproject, "Id", "Name");
            ViewBag.Responsibles = new SelectList(_context.account.Where(x=>x.s_code==HttpContext.Session.GetString("s_code")&&x.g_Code!=5), "id", "Fullname"); // ดึงรายชื่อจาก Account
            return View();
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> CreateMainActivity(MainActivity model)
        {
            // ตรวจสอบว่ามีชื่อกิจกรรมหลักนี้อยู่แล้วหรือไม่
            bool isExist = await _context.mainactivity
                                .AnyAsync(a => a.Name == model.Name && a.ProjectId == model.ProjectId);

            if (isExist)
            {
                ModelState.AddModelError("Name", "ชื่อกิจกรรมหลักนี้มีอยู่แล้วในโครงการนี้");
            }
            if (ModelState.IsValid)
            {
                model.status = "1";
                model.u_code = HttpContext.Session.GetInt32("u_code");
                model.s_code = HttpContext.Session.GetString("s_code");
                _context.mainactivity.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("frmMainActivity");
            }

            ViewBag.Projects = new SelectList(_context.annualproject, "Id", "Name", model.ProjectId);
            ViewBag.Responsibles = new SelectList(_context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code != 5), "id", "Fullname",model.ResponsibleId); // ดึงรายชื่อจาก Account
            return View(model);
        }
        [SessionCheck]
       // [HttpPost]
        public IActionResult frmEditMainActivity(int id)
        {
            var mainActivity = _context.mainactivity.Find(id);
            if (mainActivity == null)
            {
                return NotFound();
            }

            ViewBag.Projects = new SelectList(_context.annualproject, "Id", "Name", mainActivity.ProjectId);
            ViewBag.Responsibles = new SelectList(_context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code != 5), "id", "Fullname", mainActivity.ResponsibleId); // ดึงรายชื่อจาก Account

            return View(mainActivity);
        }
        [SessionCheck]
        [HttpPost]
        public IActionResult frmEditMainActivity(MainActivity model)
        {
            if (ModelState.IsValid)
            {
                model.lastupdate = DateTime.Now;
                model.u_code = HttpContext.Session.GetInt32("u_ode");
                _context.mainactivity.Update(model);
                _context.SaveChanges();
                return RedirectToAction("frmMainActivity");
            }

            ViewBag.Projects = new SelectList(_context.annualproject, "Id", "Name", model.ProjectId);
            ViewBag.Responsibles = new SelectList(_context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code != 5), "id", "Fullname", model.ResponsibleId); // ดึงรายชื่อจาก Account

            return View(model);
        }
        [HttpPost]
        public IActionResult DeleteMainActivity(int id)
        {
            var mainActivity = _context.mainactivity
                .Include(m => m.SubActivities) // โหลดกิจกรรมย่อยทั้งหมด
                 .ThenInclude(s => s.BudgetTypes)
                .FirstOrDefault(m => m.Id == id);
            bool canDelete = mainActivity.SubActivities.All(sa => sa.status == "1");

            if (canDelete)
            {
                try
                {
                    _context.Database.BeginTransactionAsync();
                    foreach (var subActivity in mainActivity.SubActivities)
                    {
                        _context.activitybudgettype.RemoveRange(subActivity.BudgetTypes);
                    }
                    _context.subactivity.RemoveRange(mainActivity.SubActivities); // ลบกิจกรรมย่อยทั้งหมด
                    _context.mainactivity.Remove(mainActivity); // ลบกิจกรรมหลัก
                    _context.SaveChanges();
                    _context.Database.CommitTransactionAsync();
                }
                catch(Exception ex)
                {
                    _context.Database.RollbackTransactionAsync();
                    Notify("เกิดข้อผิดพลาดในการอัพโหลดรูป " + ex.ToString(), "ตรวจสอบ", notificationType: NotificationType.error);
                }

            }
            else
            {
                Notify("ไม่สามารถลบข้อมูลหลักได้เนื่องจากมีการขอใช้โครงการไปแล้ว", "ตรวจสอบ", notificationType: NotificationType.error);
            }

            return RedirectToAction("frmMainActivity");
        }
        [SessionCheck]
        public async Task<IActionResult> frmCreateSubActivity(int id)
        {
            ViewBag.BudgetTypes = Enum.GetValues(typeof(BudgetType))
                              .Cast<BudgetType>()
                              .Select(bt => new SelectListItem
                              {
                                  Value = bt.ToString(),
                                  Text = bt.ToString()
                              }).ToList();
            ViewBag.id = id;
            return View();
        }
        [SessionCheck]
        [HttpPost]
        public async Task<IActionResult> CreateSubActivity(SubActivity model, List<decimal> BudgetAmounts, List<BudgetType> BudgetTypes)
        {
            model.status = "1";
            model.cdate = DateTime.Now;
            model.udate = DateTime.Now;
            model.u_code = HttpContext.Session.GetInt32("u_code");

            try
            {
                await _context.Database.BeginTransactionAsync();
                decimal totalAllocated = 0;
                // ✅ 1. บันทึกกิจกรรมย่อยลงฐานข้อมูล
                _context.subactivity.Add(model);
                await _context.SaveChangesAsync(); // เพื่อให้ SubActivityId ถูกกำหนด


                // ✅ 2. เพิ่มข้อมูลงบประมาณแยกประเภท
                if (BudgetTypes?.Count > 0 && BudgetAmounts?.Count > 0 && BudgetTypes.Count == BudgetAmounts.Count)
                {
                    List<ActivityBudgetType> budgetEntries = new List<ActivityBudgetType>();
                   

                    for (int i = 0; i < BudgetTypes.Count; i++)
                    {
                        var budgetEntry = new ActivityBudgetType
                        {
                            SubActivityId = model.Id,
                            BudgetType = BudgetTypes[i],
                            Amount = BudgetAmounts[i], // งบประมาณที่ได้รับ
                            UsedAmount = 0 // ตั้งค่าเริ่มต้นให้เป็น 0
                        };

                        totalAllocated += BudgetAmounts[i];
                        budgetEntries.Add(budgetEntry);
                    }
                    // จากนั้นเพิ่ม ActivityBudgetType ที่อ้างอิงถึง model.Id
                    foreach (var budgetEntry in budgetEntries)
                    {
                        budgetEntry.SubActivityId = model.Id;
                    }

                    _context.activitybudgettype.AddRange(budgetEntries);
                    await _context.SaveChangesAsync(); // บันทึกลงฐานข้อมูล

                    // ✅ 3. (อัปเดต `TotalBudgetAllocated` และ `TotalBudgetUsed` ถ้าจำเป็น)
                    model.TotalBudgetAllocated = totalAllocated;
                    model.TotalBudgetUsed = 0;
                    _context.subactivity.Update(model);
                    await _context.SaveChangesAsync();
                }

                await _context.Database.CommitTransactionAsync();
                string message = $"เจ้าหน้าที่แผนงานได้ทำการเพิ่มข้อมูลแผนงาน จำนวนเงิน {totalAllocated} บาท";
                await _telegramAlert.SendMessageAsync(message,botToken,chatId);
                return RedirectToAction("frmMainActivity", new { mainActivityId = model.MainActivityId });
            }
            catch (Exception ex)
            {
                await _context.Database.RollbackTransactionAsync();
                Console.WriteLine($"เกิดข้อผิดพลาด: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"รายละเอียดเพิ่มเติม: {ex.InnerException.Message}");
                }
                ModelState.AddModelError("", "เกิดข้อผิดพลาดระหว่างบันทึกข้อมูล กรุณาลองใหม่อีกครั้ง");
            }

            return View(model);
        }
        // GET: SubActivities/EditSubActivity/5
        public async Task<IActionResult> frmEditSubActivity(int? id)
        {
            string message = $"เจ้าหน้าที่แผนงานได้ทำการเพิ่มข้อมูลแผนงาน จำนวนเงิน  บาท";
            await _telegramAlert.SendMessageAsync(message,botToken,chatId);
            if (id == null)
            {
                return NotFound();
            }

            var subActivity = await _context.subactivity
                .Include(sa => sa.BudgetTypes)
                .FirstOrDefaultAsync(sa => sa.Id == id);

            if (subActivity == null)
            {
                return NotFound();
            }

            return View(subActivity);
        }

        // POST: SubActivities/EditSubActivity/5
        [SessionCheck]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> frmEditSubActivity(int id, SubActivity model, List<string> BudgetTypes, List<decimal> BudgetAmounts)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    model.u_code = HttpContext.Session.GetInt32("u_code");
                    model.udate = DateTime.Now;
                    _context.Update(model);

                    // ลบข้อมูลงบประมาณเก่า
                    var existingBudgetTypes = _context.activitybudgettype.Where(bt => bt.SubActivityId == model.Id);
                    _context.activitybudgettype.RemoveRange(existingBudgetTypes);
                    decimal totalAllocated = 0;
                    // เพิ่มข้อมูลงบประมาณใหม่
                    if (BudgetTypes != null && BudgetTypes.Count == BudgetAmounts.Count)
                    {
                       
                        for (int i = 0; i < BudgetTypes.Count; i++)
                        {
                            var budgetType = new ActivityBudgetType
                            {
                                SubActivityId = model.Id,
                                BudgetType = (BudgetType)Enum.Parse(typeof(BudgetType), BudgetTypes[i]),
                                Amount = BudgetAmounts[i]
                            };
                            totalAllocated += BudgetAmounts[i];
                            _context.activitybudgettype.Add(budgetType);
                        }
                    }
                    model.TotalBudgetAllocated = totalAllocated;
                    _context.subactivity.Update(model);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubActivityExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(frmMainActivity));
            }
            return View(model);
        }

        private bool SubActivityExists(int id)
        {
            return _context.subactivity.Any(e => e.Id == id);
        }
        [SessionCheck]
        [HttpPost]
        public IActionResult DeleteSubActivity(int id)
        {
            var subActivity = _context.subactivity
        .Include(sa => sa.BudgetTypes)
        .FirstOrDefault(sa => sa.Id == id);

            if (subActivity == null)
            {
                return NotFound();
            }

            if (subActivity.status != "1")
            {
                TempData["ErrorMessage"] = "ไม่สามารถลบกิจกรรมย่อยนี้ได้ เนื่องจากสถานะไม่ถูกต้อง";
                return RedirectToAction("Index");
            }

            // ลบ ActivityBudgetTypes ที่เกี่ยวข้อง
            _context.RemoveRange(subActivity.BudgetTypes);

            // ลบ SubActivity
            _context.subactivity.Remove(subActivity);

            _context.SaveChanges();

            TempData["SuccessMessage"] = "ลบกิจกรรมย่อยเรียบร้อยแล้ว";
            return RedirectToAction("frmMainActivity");
        }
        [SessionCheck]
        public  IActionResult frmRequestProject(int id)
        {
            // เตรียมข้อมูลที่จำเป็นสำหรับฟอร์ม เช่น รายการโครงการย่อย, รายชื่อผู้เกี่ยวข้อง
            ViewBag.SubProjects = new SelectList(_context.subactivity, "Id", "Name");
            ViewBag.People = new SelectList(_context.account, "id", "Fullname");
            ViewBag.SubActivity =  _context.subactivity.Where(x => x.Id == id).FirstOrDefault();
            return View();
        }
        [SessionCheck]
        [HttpPost]
        public IActionResult CreateRequestProject([FromBody] projectrequest model)
        {
            if (ModelState.IsValid)
            {
                // บันทึกข้อมูลลงฐานข้อมูล
                // ...
                _context.Database.BeginTransaction();
                try
                {


                    _context.SaveChanges();
                    _context.Database.RollbackTransaction();

                    return Ok("บันทึกข้อมูลเรียบร้อย");
                }
                catch(Exception ex)
                {
                    _context.Database.RollbackTransaction();
                    return StatusCode(500, "เกิดข้อผิดพลาด: " + ex.Message);
                }

                return RedirectToAction("Index");
            }

            // หากข้อมูลไม่ถูกต้อง ให้แสดงฟอร์มอีกครั้งพร้อมข้อความผิดพลาด
            return View(model);
        }
    }
}

