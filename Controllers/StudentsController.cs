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

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
////jvsch_roon,8t^766Quw
///
namespace projectjv.Controllers
{
    public class StudentsController : BaseController
    {
        DateTimeFormatInfo usDtfi = new CultureInfo("th-TH", false).DateTimeFormat;
        public const string SessionKeyName = "_s_code";
        public const string SessionUsername = "username";
        public const string SessionFullname = "Fullname";
        public const string Sessionrefid = "refid";
        public const string SessionPic = "Pic";
        public const string SessionGroup = "g_code";
        private readonly ILogger<StudentsController> _logger;
        private readonly DotnetCoreDbContext _context;

        private readonly IWebHostEnvironment _env;
        private readonly LineAlert _LineAlert = new LineAlert();
        private readonly Dayof _Dayof = new Dayof();
        public const string linecode = "ldZKBLXgHFNLb9IvgjRAW3GMx5Wvxek6QyuRgiOgNfF";
        public StudentsController(ILogger<StudentsController> logger, DotnetCoreDbContext context, IWebHostEnvironment env)
        {
            _logger = logger;
            _context = context;
            _env = env;
        }
        public IActionResult studentsregister_add()
        {
            return View();
        }
        }
}

