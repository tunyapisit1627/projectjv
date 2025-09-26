using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projectjv.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
    public class BuyController : BaseController
    {
        DateTimeFormatInfo usDtfi = new CultureInfo("th-TH", false).DateTimeFormat;
        private readonly ILogger<BuyController> _logger;
        private readonly DotnetCoreDbContext _context;

        private readonly IWebHostEnvironment _env;
        private readonly Dayof _Dayof = new Dayof();
        public BuyController(ILogger<BuyController> logger, DotnetCoreDbContext context, IWebHostEnvironment env)
        {
            _logger = logger;
            _context = context;
            _env = env;
        }



        // GET: /<controller>/
        [SessionCheck]
        public async Task<IActionResult> Buy_List()
        {
            ViewBag.today = _Dayof.genDay(System.DateTime.Now);
            var data = _context.hbuy.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.team == HttpContext.Session.GetInt32("term")&&x.status=="1").ToList();
            return View(data.OrderBy(x => x.datebuy));
        }
        [SessionCheck]
        [HttpGet]
        public IActionResult Buy_Add()
        {
            return View(new HBuy());
        }
        [SessionCheck]
        public JsonResult GetBuy(string name, string price, string unit)
        {
            return Json("");
        }
        [HttpPost]
        public async Task<ActionResult> Create_Buy([FromBody] showBuy data)
        {
            try
            {
                if (data.HBuys[0].b_id == 0)
                {
                    data.HBuys[0].datebuy = DateTime.Now;
                    data.HBuys[0].s_code = HttpContext.Session.GetString("s_code");
                    data.HBuys[0].s_year = HttpContext.Session.GetString("year");
                    data.HBuys[0].team = (int)HttpContext.Session.GetInt32("term");
                    await _context.AddAsync(data.HBuys[0]);
                    await _context.SaveChangesAsync();
                    var hdata = _context.hbuy.Where(x => x.date_buy == data.HBuys[0].date_buy && x.s_code == HttpContext.Session.GetString("s_code")&&x.status=="1").FirstOrDefault();
                    if (hdata != null)
                    {
                        for (int i = 0; i < data.DBuys.Count; i++)
                        {
                            data.DBuys[i].b_id = hdata.b_id;
                        }
                        await _context.AddRangeAsync(data.DBuys);
                        await _context.SaveChangesAsync();
                    }
                }
                else
                {
                    await _context.hbuy.Where(x => x.b_id == data.HBuys[0].b_id)
                      .ExecuteUpdateAsync(y => y.SetProperty(i => i.date_buy, data.HBuys[0].date_buy)
                      .SetProperty(i=>i.h_Subtotal,Convert.ToDecimal(data.HBuys[0].h_Subtotal))
                       .SetProperty(i => i.h_tax, Convert.ToDecimal(data.HBuys[0].h_tax))
                        .SetProperty(i => i.h_Total, Convert.ToDecimal(data.HBuys[0].h_Total))
                         .SetProperty(i => i.name, data.HBuys[0].name)
                          .SetProperty(i => i.u_name, data.HBuys[0].u_name)
                      );
                    await _context.dbuy.AsTracking().Where(x => x.b_id == data.HBuys[0].b_id)
                        .ExecuteDeleteAsync();

                    for (int i = 0; i < data.DBuys.Count; i++)
                    {
                        data.DBuys[i].b_id = data.HBuys[0].b_id;
                    }
                    await _context.AddRangeAsync(data.DBuys);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                return Json(ex);
            }
            return Json("1");
        }
        [SessionCheck]
        public async Task<IActionResult> Buy_Edit(int id)
        {
            var data =  _context.hbuy.First(x=>x.b_id==id);
            ViewBag.dBuys = _context.dbuy.Where(x => x.b_id == id).ToList();
            return View(data);
        }
        [SessionCheck]
        public async Task<IActionResult> Buy_Delete(int id)
        {
            await _context.hbuy.Where(x => x.b_id == id).AsTracking()
                .ExecuteUpdateAsync(x=>x.SetProperty(i=>i.status,"0"));
            var data = _context.hbuy.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.s_year == HttpContext.Session.GetString("year") && x.team == HttpContext.Session.GetInt32("term") && x.status == "1").ToList();
            return RedirectToAction("Buy_List");
        }
    }
}

