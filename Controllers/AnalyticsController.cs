using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projectjv.Models;
using System.Linq;
using System.Threading.Tasks;

namespace projectjv.Controllers
{
    public class AnalyticsController : BaseController
    {
        private readonly DotnetCoreDbContext _context;

        public AnalyticsController(DotnetCoreDbContext context)
        {
            _context = context;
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
                    SubjectName = g.Subject,
                    TotalScore = g.Score,
                    FinalGrade = g.Grade
                }).ToList(),
                SubjectList = allGrades.Select(g => g.Subject).Distinct().ToList(),
                GradeList = allGrades.Select(g => g.Grade).Distinct().ToList()
            };

            return View(viewModel);
        }

        // --- Actions for exporting files (You need to add logic here) ---
        // Example using Rotativa for PDF (Installation: Install-Package Rotativa.AspNetCore)
        public async Task<IActionResult> ExportToPdf()
        {
            var viewModel = new AnalyticsDashboardViewModel
            {
                AllStudentGrades = _context.studentgrades
                    .Include(sg => sg.Student)
                    .Select(g => new StudentFinalGradeViewModel
                    {
                        StudentID = g.StudentID,
                        StudentName = $"{g.Student.s_fname} {g.Student.s_lname}",
                        SubjectName = g.Subject,
                        TotalScore = g.Score,
                        FinalGrade = g.Grade
                    }).ToList()
            };
            // This line is for Rotativa
            // return new ViewAsPdf("Dashboard", viewModel) { FileName = "GradeReport.pdf" };
            return null; // Replace with actual PDF generation code
        }

        // Example using EPPlus for Excel (Installation: Install-Package EPPlus)
        public async Task<IActionResult> ExportToExcel()
        {
            // Add EPPlus logic here
            // The final return should be something like this:
            // return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "GradeReport.xlsx");
            return null; // Replace with actual Excel generation code
        }
    }
}