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
namespace projectjv.Controllers
{
	public class GeneralController : BaseController
	{
		private readonly ILogger<GeneralController> _logger;
		private readonly DotnetCoreDbContext _context;
		private readonly IWebHostEnvironment _env;
		public GeneralController(ILogger<GeneralController> logger, DotnetCoreDbContext context, IWebHostEnvironment env)
		{
			_logger = logger;
			_context = context;
			_env = env;
		}
		public IActionResult frmindex()
		{
			return View();
		}

	}
}

