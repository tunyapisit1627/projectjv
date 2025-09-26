using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using projectjv.Controllers;
using Microsoft.EntityFrameworkCore;
using projectjv.Models;

namespace projectjv.Compoments
{
	public class ClientmenuViewComponent : ViewComponent
	{
        private readonly DotnetCoreDbContext _context;
        public ClientmenuViewComponent(DotnetCoreDbContext context)
        { 
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var data = _context.menumainregister.Where(x=>x.s_code==HttpContext.Session.GetString("s_code")).Include(x=>x.Menumain).ToList();
            var datamenumain = _context.menusubregister.Where(x => x.s_code == HttpContext.Session.GetString("s_code")&&x.u_id==HttpContext.Session.GetInt32("u_code")).Include(x=>x.Menumain).Include(x=>x.Menusub).ToList();
            var datauser =  _context.account.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.g_Code == 1).ToList();
            if (datamenumain.Count == 0)
            {
                if (HttpContext.Session.GetInt32("g_code") == 1)
                {
                    foreach (var i in datauser)
                    {
                       
                            var data1 = new menusubregister();
                            data1.s_code = HttpContext.Session.GetString("s_code");
                            data1.s_id = 8;
                            data1.u_id = i.id;
                            data1.m_id = _context.menusub.Where(x => x.id == 8).FirstOrDefault().m_id;
                            data1.status = "1";
                            data1.lastupdate = DateTime.Now;

                             _context.menusubregister.AddRangeAsync(data1);
                        
                    }
                     _context.SaveChangesAsync();
                }
            }
            ViewBag.submenu = datamenumain;
            return View("Menu",data);
        }
    }
}

