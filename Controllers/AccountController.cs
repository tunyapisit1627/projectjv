using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using projectjv.Service;
using projectjv.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
    [Route("account")]
    public class AccountController : BaseController
    {
        
        private AccountService accountService;
        public AccountController(AccountService _accountService)
        {
            accountService = _accountService;
        }
        [HttpPost]
        [Route("login")]
        // GET: /<controller>/
        public IActionResult Login(string username,string password)
        {
            var account = accountService.Login(username, password);
            if(account!=null)
            {
                HttpContext.Session.SetString("username", username);
                return RedirectToAction("Wecome");
            }else
            {
                return View("index");
            }          
        }
        [Route("Wecome")]
        public IActionResult wecome()
        {
            ViewBag.username = HttpContext.Session.GetString("username");
            return View("Wecome");
        }
        [HttpGet]
        [Route("login")]
        public IActionResult login()
        {
            ViewBag.username = HttpContext.Session.GetString("username");
            return View("login");
        }
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> login([Bind("username,password")] Account data)
        {
            Notify("ไม่พบข้อมูลผู้ใช้งาน",notificationType:NotificationType.warning);
            return View(data);
        }
        public JsonResult selectlogin(int id)
        {
            return Json("test");
        }
        [HttpPost]
        public JsonResult LoginUser(Account model)
        {


            var account = accountService.Login(model.username, model.password);
            string result = "fail";
            if (account != null)
            {

                //Session["UserId"] = user.UserId;
                //Session["UserName"] = user.UserName;
      

            }
            return Json(result);
        }
    }
}

