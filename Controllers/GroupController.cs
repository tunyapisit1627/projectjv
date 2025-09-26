using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using projectjv.Models;
// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
    public class GroupController : Controller
    {
        private readonly DotnetCoreDbContext _context;

        public GroupController(DotnetCoreDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> frmGrouplist()
        {
            var groups =  _context.groups.Where(x=>x.Grade==HttpContext.Session.GetString("s_code")).ToList();
            return View(groups);
        }
        [SessionCheck]
        [HttpPost]
        public IActionResult CreateGroup(Group group)
        {
            group.Grade = HttpContext.Session.GetString("s_code");
            if (!ModelState.IsValid) // เช็คว่ามีการกรอกข้อมูลหรือไม่
            {
                return Json(new { success = false, message = "กรุณากรอกข้อมูลให้ครบถ้วน" });
            }
           
                if (group.GroupID == 0)
                {
                // เช็คค่าซ้ำ
                var existingGroup = _context.groups.FirstOrDefault(g => g.GroupName == group.GroupName);
                if (existingGroup != null)
                {
                    return Json(new { success = false, message = "ชื่อกลุ่มนี้มีอยู่แล้วในระบบ" });
                }
                _context.groups.Add(group);
                }
                else
                {
                    _context.Update(group);
                }
               
                _context.SaveChanges();
            return Json(new { success = true, message = "บันทึกข้อมูลสำเร็จ" });

        }
        [SessionCheck]
        [HttpGet]
        public IActionResult EditGroup(int id)
        {
            var group = _context.groups.FirstOrDefault(g => g.GroupID == id);
            if (group == null)
            {
                return NotFound();
            }
            return Json(group);
        }
        [SessionCheck]
        [HttpPost]
        public IActionResult DeleteGroup(int id)
        {
            var group = _context.groups.FirstOrDefault(g => g.GroupID == id);
            if (group == null)
            {
                return Json(new { success = false, message = "ไม่พบข้อมูลที่ต้องการลบ" });
            }

            _context.groups.Remove(group);
            _context.SaveChanges();
            return Json(new { success = true, message = "ลบข้อมูลสำเร็จ" });
        }
        [SessionCheck]
        [HttpPost]
        public IActionResult EditGroup(Group updatedGroup)
        {
            
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "กรุณากรอกข้อมูลให้ครบถ้วน" });
            }

            var existingGroup = _context.groups.FirstOrDefault(g => g.GroupID == updatedGroup.GroupID);
            if (existingGroup == null)
            {
                return Json(new { success = false, message = "ไม่พบข้อมูลที่ต้องการแก้ไข" });
            }

            // อัปเดตข้อมูล
            existingGroup.GroupName = updatedGroup.GroupName;
            existingGroup.Description = updatedGroup.Description;
            existingGroup.subject_id = updatedGroup.subject_id;
            existingGroup.Grade = HttpContext.Session.GetString("s_code");

            _context.SaveChanges();
            return Json(new { success = true, message = "แก้ไขข้อมูลสำเร็จ" });
        }
        [SessionCheck]
        [HttpPost]
        public IActionResult SaveOrDeleteStudentGroup(List<string> studentIds, int groupId)
        {
            // ตรวจสอบว่ามีการส่งข้อมูลนักเรียนที่ถูกเลือกมา
            if (studentIds != null)
            {
                // ลบข้อมูลเก่า (ลบข้อมูลเก่าที่ไม่ถูกเลือกอีก)
                var existingEntries = _context.studentgroup
                    .Where(sg => sg.GroupID == groupId && !studentIds.Contains(sg.StudentID))
                    .ToList();

                // ลบข้อมูลจากฐานข้อมูล
                _context.studentgroup.RemoveRange(existingEntries);

                // บันทึกข้อมูลใหม่
                foreach (var studentId in studentIds)
                {
                    // เช็คว่าไม่มีข้อมูลนี้ในฐานข้อมูล
                    var existingStudentGroup = _context.studentgroup
                        .FirstOrDefault(sg => sg.StudentID == studentId && sg.GroupID == groupId);

                    if (existingStudentGroup == null)
                    {
                        var studentGroup = new StudentGroup
                        {
                            StudentID = studentId,
                            GroupID = groupId,
                            JoinDate = DateTime.Now, // หรือวันที่ที่ต้องการ
                            ss_code=HttpContext.Session.GetString("s_code"),
                            s_year=HttpContext.Session.GetString("year"),
                            term=HttpContext.Session.GetInt32("term")
                        };

                        _context.studentgroup.Add(studentGroup);
                    }
                }

                // บันทึกการเปลี่ยนแปลงในฐานข้อมูล
                _context.SaveChanges();

                return Json(new { success = true });
            }

            return Json(new { success = false });
        }
    }
}

