using System;
using System.Globalization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using projectjv.Models;
namespace projectjv
{
	public class TimebackgroudServices:BackgroundService
	{
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TimebackgroudServices> _logger;
       // private readonly DotnetCoreDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly LineAlert _LineAlert =new LineAlert();
        private readonly Dayof dayof = new Dayof();
        private readonly Telegramalert _telegramAlert;
        public const string linecode = "ldZKBLXgHFNLb9IvgjRAW3GMx5Wvxek6QyuRgiOgNfF";
        private Timer _timer;
        private Timer _timer1;
        private Timer? _midnightTimer;
        private readonly IMemoryCache _cache;
        private static readonly string botTokenAdmin = "7763196787:AAFnU_LOXZVnuUuxSp6q054aOgBLqmg7mXw";
        private static readonly string chatIdAdmin = "5900486180";
        public TimebackgroudServices(IServiceScopeFactory scopeFactory,ILogger<TimebackgroudServices> logger, IWebHostEnvironment env, IMemoryCache cache,Telegramalert telegramAlert)
		{
            this._scopeFactory = scopeFactory;
            this._logger = logger;
            _env = env;
            _cache = cache;
            _telegramAlert = telegramAlert;
            // _context = context;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _cache.Set("oo", "123");

                _timer = new Timer(Dowork, null, getJobRunDelay(), TimeSpan.FromDays(1));
                _timer1 = new Timer(Backwork, null, getJobRunDelay1(), TimeSpan.FromDays(1));
                StartMidnightCleanup();

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                       await ProcessScanDataAsync(stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error occurred in ProcessScanDataAsync.");
                    }

                    try
                    {
                        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                    }
                    catch (TaskCanceledException)
                    {
                        // การรอถูกยกเลิก ให้หยุดลูปเลย
                        break;
                    }
                }
            }
            finally
            {
                _timer?.Dispose();
                _timer1?.Dispose();
                _midnightTimer?.Dispose();
                _cache.Remove("oo");
            }
            ///ดึงข้อมูลมาบันทึกจากกล้อง

        }
        private async void Dowork(object state)
        {
            using(var scope=_scopeFactory.CreateScope())
            {
                var _context = scope.ServiceProvider.GetRequiredService<DotnetCoreDbContext>();
                _logger.LogInformation("statrt send data");
               // await Task.Run(() => _cache.UpdateCache(dataContext), stoppingToken);
                DateTime _dateTime = DateTime.Now;
                string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
                var DateTH = _dateTime.ToString("dd MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
                string[] s_code = { "30022001" };
                List<showlevelcheck> showlevelchecks2 = new List<showlevelcheck>();
                List<showlevelcheck> showlevelchecks3 = new List<showlevelcheck>();
                if (dayof.genDay(_dateTime)!= "เสาร์" && dayof.genDay(_dateTime) != "อาทิตย์")
                {
                    foreach (var i in s_code)
                    {
                        var datasetting = _context.systemsetting.Where(x => x.s_code == i.ToString()).FirstOrDefault();
                        var today = DateTime.Today; // วันที่ปัจจุบัน (เฉพาะวันที่ ไม่รวมเวลา)

                        // ตรวจสอบว่ามีวันหยุดตรงกับวันที่ปัจจุบันหรือไม่
                        /* var isHoliday = await _context.Holidays
                             .AnyAsync(h => h.HolidayDate.Date == today&&h.SchoolCode==i.ToString()&&h.year== datasetting.s_year&&h.term== datasetting.term);*/
                        var isHoliday = await _context.holidays
     .Where(h => h.HolidayDate.Date == today &&
                h.SchoolCode == i.ToString() &&
                h.year == datasetting.s_year &&
                h.term == datasetting.term)
     .FirstOrDefaultAsync();

                        if (isHoliday!=null)
                        {
                            // ดึงข้อมูล period ทั้งหมดที่ตรงกับเงื่อนไขในครั้งเดียว
                            var datap = await _context.period
                                .AsNoTracking()
                                .Where(x => x.s_code == i.ToString() &&
                                            x.year == datasetting.s_year &&
                                            x.term == datasetting.term &&
                                            x.period_day == dayof.genDay(_dateTime))
                                .ToListAsync();

                            var allChecknames = new List<checkname>();
                            var datacheckname = await _context.checkname.AsNoTracking().Where(x => x.ss_code == i.ToString() && x.checkdate == datethai).ToListAsync();
                            var datastudentsAll = await _context.student.AsNoTracking().Where(x => x.studentcol == i.ToString() && x.s_staus == "1").ToListAsync();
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
                                        x.period == dr.period_id.ToString()&&
                                        x.checkdate==datethai
                                        );
                                    if (existingCheck != null)
                                    {
                                        // อัปเดตเฉพาะ c1 และ lastupdate
                                        existingCheck.c1 = isHoliday.checkname; // รหัสสถานะสำหรับวันหยุด
                                        existingCheck.lastupdate = today;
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
                                            checkdate1 = _dateTime,
                                            period = dr.period_id.ToString(),
                                            c1 = isHoliday.checkname,
                                            u_code = dataacc?.id.ToString(),
                                            c_code = dr.subject_id,
                                            status = "1",
                                            lastupdate = today
                                        });
                                    }
                                }
                            }
                            try
                            {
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
                                if (isHoliday.checkname == "8")
                                {
                                    msg = $"เนื่องจากวันนี้เป็น{isHoliday.HolidayName} ระบบได้ทำการเช็คชื่อให้แล้วขอให้คุณครูพักผ่อนให้มีความสุขในวันหยุด ^_^";
                                }
                                else if(isHoliday.checkname=="9")
                                {
                                    msg = $"เนื่องจากวันนี้เป็น{isHoliday.HolidayName} ระบบได้ทำการเช็คชื่อให้แล้ว^_^";
                                }

                                //await _LineAlert.lineNotify(msg, linecode);
                                // await _LineAlert.lineNotify(msg, datasetting.Token);
                                await _telegramAlert.SendMessageAsync(msg, botTokenAdmin, botTokenAdmin);
                                await _telegramAlert.SendMessageAsync(msg, datasetting.botToken, datasetting.chatId);

                            }
                            catch(Exception ex)
                            {
                                // Log ข้อผิดพลาด
                                _logger.LogError(ex, "เกิดข้อผิดพลาดขณะทำการบันทึกข้อมูลในวันหยุด");
                            }

                            
                        }
                        else
                        {
                            var datacheck = _context.checkname.Where(x => x.ss_code == i.ToString() && x.checkdate == datethai && x.period == "0").ToList();
                            if (datacheck.Count > 0)
                            {

                                var dataroom = _context.room.Where(x => x.s_code == i.ToString()).ToList().OrderBy(x => x.level_id).ThenBy(x => x.id);
                                var datastudents = _context.student.Where(x => x.studentcol == i.ToString() && x.s_staus == "1").ToList();

                                ///
                                int totol = datastudents.Count(x => x.s_staus == "1");//รวมทั้งหมด
                                int totolstudenscheck = 0; ///รวมจำนวนนักเรียนที่มีการเช็ค
                                int sumcome = 0;//รวมมา
                                int sumbroken = 0;//รวมขาด
                                int sumline = 0;//รวมสาย
                                int sumla = 0;//รวมลา
                                int sumactivity = 0;//รวมกิจกรรม
                                int sumcovid = 0;//ติดโควด


                                var scoredata = _context.typebehavior.Where(x => x.s_code == i.ToString()).AsNoTracking().ToList();
                                decimal b1, b2, b3;
                                // b1 =  _context.typebehavior.Where(x => x.s_code == HttpContext.Session.GetString("s_code") && x.name == "สาย").First().score;
                                b1 = scoredata.Where(x => x.name == "สาย").FirstOrDefault().score;
                                b2 = scoredata.Where(x => x.name == "ขาด").FirstOrDefault().score;
                                b3 = scoredata.Where(x => x.name == "หนี").FirstOrDefault().score;


                                int totolnotcheck = 0;
                                string msgroomnotcheck = "";

                                //    string msg = "สรุปการเช็คชื่อมาโรงเรียน ประจำวันที่ : " + DateTH;
                                foreach (var dr in dataroom)
                                {
                                    var checknameroom = datacheck.Count(x => x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                    if (checknameroom > 0)
                                    {
                                        totolstudenscheck += datastudents.Count(x => x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                        //ชื่อคนขาด

                                        string name_t22 = "";//คนที่ขาด
                                        string name_t33 = "";
                                        string name_t44 = "";
                                        string name_t66 = "";
                                        int aa3 = 0;///ขาดโดยไม่ได้เช็คชื่อสองทาง
                                        var datastu = datastudents.Where(x => x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name)).ToList();
                                        var sqlbehavior = _context.behavior.Where(x => x.checkdate == datethai && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name) && x.ss_code == i.ToString() && x.s_year == dr.level_id && x.term == Convert.ToInt32(dr.name) && x.period == "0").ToList();
                                        foreach (var drr in datastu)
                                        {
                                            var datacn = datacheck.Where(x => x.s_code == drr.s_code).FirstOrDefault();
                                            if (datacn == null)
                                            {
                                                var sql = new checkname();
                                                sql.s_code = drr.s_code;
                                                sql.s_floor = drr.s_floor;
                                                sql.room_id = drr.room_id;
                                                sql.s_year = datasetting.s_year;
                                                sql.term = datasetting.term;
                                                sql.checkdate = datethai;
                                                sql.period = "0";
                                                sql.checkdate1 = DateTime.Now;
                                                sql.c1 = "2";
                                                // string st = "";
                                                sql.u_code = "";
                                                sql.ss_code = i.ToString();
                                                sql.lastupdate = DateTime.Now;

                                                ///ตัดคะแนน
                                                ///

                                                behavior behavior = new behavior();
                                                behavior.checkdate = datethai;
                                                behavior.checkdate1 = DateTime.Now;
                                                behavior.s_floor = drr.s_floor;
                                                behavior.room_id = drr.room_id;
                                                behavior.ss_code = i.ToString();
                                                behavior.s_code = drr.s_code;
                                                behavior.period = "0";
                                                behavior.s_year = datasetting.s_year;
                                                behavior.term = datasetting.term;
                                                behavior.u_id = 0;
                                                behavior.status = "1";
                                                behavior.lastupdate = DateTime.Now;
                                                behavior.c1 = "2";
                                                behavior.titlebehavior = "ขาดเรียน";
                                                behavior.textbehavior = "ขาดเรียน โดยไม่ทราบสาเหตุ วันที่" + datethai;
                                                behavior.score = b2;



                                                var sqlb = sqlbehavior.FirstOrDefault(x => x.s_code == drr.s_code);
                                                if (sqlb != null)
                                                {
                                                    if (sqlb.c1 == "2")
                                                    {

                                                        await _context.behavior.Where(x => x.b_id == sqlb.b_id).AsNoTracking().ExecuteDeleteAsync();
                                                    }

                                                    // _context.behavior.Remove(sqlb);
                                                    //await _context.SaveChangesAsync();
                                                }

                                                await _context.behavior.AddAsync(behavior);
                                                await _context.AddAsync(sql);

                                                await _context.SaveChangesAsync();
                                                name_t22 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                                                aa3 += 1;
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
                                                else if (datacn.c1 == "7")//ลา
                                                {
                                                    name_t66 += drr.titleId + "" + drr.s_fname + " " + drr.s_lname + " ";
                                                }
                                            }
                                        }

                                        var datacheck1 = _context.checkname.Where(x => x.ss_code == i.ToString() && x.checkdate == datethai && x.period == "0" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name)).ToList();
                                        ///สรุปประจำห้อง
                                        ///
                                        //จำนวนนักเรียนทั้งหมด
                                        var sumstudents11 = datastu.Count(x => x.studentcol == i.ToString() && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                        //จำนวนมา
                                        var t11 = datacheck1.Count(x => x.c1 == "1" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                        //จำนวนขาด
                                        var t22 = datacheck1.Count(x => x.c1 == "2" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                        //จำนวนลา
                                        var t33 = datacheck1.Count(x => x.c1 == "3" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                        //จำนวนมาสาย
                                        var t44 = datacheck1.Count(x => x.c1 == "4" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                        //จำนวนกิจกรรม
                                        var t55 = datacheck1.Count(x => x.c1 == "6" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                        //จำนวนกิจกรรม
                                        var t66 = datacheck1.Count(x => x.c1 == "7" && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                        //var sumt22 = sumstudents11 - (t11 + t33 + t44);
                                        string msglineroom = "สรุปการมาโรงเรียน " + dr.level_id + "/" + dr.name + " จำนวนทั้งหมด " + sumstudents11 + " คน";
                                        msglineroom += " มา :" + t11 + " คน";
                                        if (t55 > 0)
                                        {
                                            msglineroom += " กิจกรรม :" + t55 + " คน";
                                        }
                                        if (t33 > 0)
                                        {
                                            msglineroom += " ลา :" + t33 + " คน คือ " + name_t33;
                                        }
                                        if (t66 > 0)
                                        {
                                            msglineroom += " ติดโดวิด :" + t66 + " คน คือ " + name_t66;
                                        }
                                        if (t44 > 0)
                                        {
                                            msglineroom += " มาสาย :" + t44 + " คน คือ " + name_t44;
                                        }
                                        if (t22 > 0)
                                        {
                                            msglineroom += " ขาด :" + t22 + " คน คือ " + name_t22;
                                        }
                                        sumcome += t11;//รวมมา
                                        sumbroken += t22;//รวมขาด
                                        sumline += t44;//รวมสาย
                                        sumla += t33;//รวมลา
                                        sumactivity += t55;//รวมกิจกรรม
                                        sumcovid += t66;//ติดโควด
                                                        // await _LineAlert.lineNotify(msglineroom, dr.token);
                                                        // await _LineAlert.lineNotify(msglineroom, linecode);
                                        await _telegramAlert.SendMessageAsync(msglineroom, dr.botToken, dr.chatId);
                                        await _telegramAlert.SendMessageAsync(msglineroom, botTokenAdmin, chatIdAdmin);

                                        ////addข้อมูลลงมต่างๆๆๆๆๆๆๆ
                                        ///
                                        if (dr.level_id == "ม.1" || dr.level_id == "ม.2" || dr.level_id == "ม.3")
                                        {
                                            showlevelcheck dt = new showlevelcheck();
                                            dt.name = dr.level_id + "/" + dr.name;
                                            dt.unit = sumstudents11.ToString();
                                            dt.totol = (t11 + t44 + t55).ToString();
                                            dt.ma = t11.ToString();
                                            dt.la = t33.ToString();
                                            dt.say = t44.ToString();
                                            dt.kad = t22.ToString();
                                            showlevelchecks2.Add(dt);
                                        }
                                        else
                                        {
                                            showlevelcheck dt = new showlevelcheck();
                                            dt.name = dr.level_id + "/" + dr.name;
                                            dt.unit = sumstudents11.ToString();
                                            dt.totol = (t11 + t44 + t55).ToString();
                                            dt.ma = t11.ToString();
                                            dt.la = t33.ToString();
                                            dt.say = t44.ToString();
                                            dt.kad = t22.ToString();
                                            showlevelchecks3.Add(dt);
                                        }
                                    }
                                    else
                                    {
                                        totolnotcheck += 1;
                                        msgroomnotcheck += " " + dr.level_id + "/" + dr.name;
                                    }

                                }

                                ////ดึงข้อมูลของวันนี้มา
                                ///
                                string msg = "สรุปการเช็คชื่อมาโรงเรียน ประจำวันที่ " + DateTH + "จำนวนนักเรียนทั้งหมด :" + datastudents.Count + " คน ";

                                if (totolnotcheck > 0)
                                {
                                    msg += " ห้องที่ไม่ได้มาโรงเรียน " + msgroomnotcheck;
                                    msg += " รวมจำนวนนักเรียนทั้งหมดในห้องที่ไม่ได้มาโรงเรียน : " + totolnotcheck + " คน";
                                }
                                else
                                {
                                    msg += " รวมนักเรียนในห้องที่มาโรงเรียนวันนี้";
                                    msg += " ครบทุกห้อง ";
                                }

                                msg += " มา : " + sumcome + " คน";
                                msg += " ลา : " + sumla + " คน";
                                msg += " มาสาย : " + sumline + " คน";
                                msg += " ขาด : " + sumbroken + " คน ";
                                if (sumactivity > 0)
                                {
                                    msg += " กิจกรรม : " + sumactivity + " คน ";
                                }
                                if (sumcovid > 0)
                                {
                                    msg += " โควิด : " + sumcovid + " คน ";
                                }
                                msg += "รายละเอียดเพิ่มเติม ";
                                msg += "https://www.korwill.com/Home/indexsub/" + i.ToString();
                                //await _LineAlert.lineNotify(msg, linecode);
                               // await _LineAlert.lineNotify(msg, datasetting.Token);
                                await _telegramAlert.SendMessageAsync(msg,botTokenAdmin, chatIdAdmin);
                                await _telegramAlert.SendMessageAsync(msg, datasetting.botToken, datasetting.chatId);

                                showdataimageline sdl = new showdataimageline();
                                sdl.date = DateTime.Now.ToString();
                                sdl.totol = datastudents.Count.ToString();
                                sdl.ma = sumcome.ToString();
                                sdl.la = sumla.ToString();
                                sdl.say = sumline.ToString();
                                sdl.kad = sumbroken.ToString();

                               // await _LineAlert.lineImage1("สรุปการมาโรงเรียน", linecode, _env.WebRootPath, datethai, sdl, showlevelchecks2, showlevelchecks3);
                                //await _LineAlert.lineImage1("สรุปการมาโรงเรียน", datasetting.Token, _env.WebRootPath, datethai, sdl, showlevelchecks2, showlevelchecks3);
                                await _telegramAlert.getimg1Async(_env.WebRootPath, datethai, DateTime.Now, sdl, showlevelchecks2, showlevelchecks3, botTokenAdmin, chatIdAdmin);
                                await _telegramAlert.getimg1Async(_env.WebRootPath, datethai, DateTime.Now, sdl, showlevelchecks2, showlevelchecks3, datasetting.botToken, datasetting.chatId);


                                string mssg = "รายชื่อนักเรียนที่ไม่สแกนบัตร";

                                mssg += "https://www.korwill.com/Pdf/getPdfstudet?s_code=" + i.ToString();
                                //await _LineAlert.lineNotify(mssg, linecode);
                                //  await _LineAlert.lineNotify(mssg, datasetting.Token);
                                await _telegramAlert.SendMessageAsync(mssg, botTokenAdmin, chatIdAdmin);
                                await _telegramAlert.SendMessageAsync(mssg, datasetting.botToken, datasetting.chatId);

                            }
                        }                  
                    }
                }
            }             
        }
        private async void Backwork(object state)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var _context = scope.ServiceProvider.GetRequiredService<DotnetCoreDbContext>();
                _logger.LogInformation("statrt send data");
                DateTime _dateTime = DateTime.Now;
                string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
                var DateTH = _dateTime.ToString("dd MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
                string[] s_code = { "30022001" };
                List<showlevelcheck> showlevelchecks2 = new List<showlevelcheck>();
                List<showlevelcheck> showlevelchecks3 = new List<showlevelcheck>();
                if (dayof.genDay(_dateTime) != "เสาร์" && dayof.genDay(_dateTime) != "อาทิตย์")
                {
                    foreach (var i in s_code)
                    {
                        
                        var datacheck = _context.checkname.Where(x => x.ss_code == i.ToString() && x.checkdate == datethai).ToList();
                        if (datacheck.Count > 0)
                        {
                            var dataroom = _context.room.Where(x => x.s_code == i.ToString()).ToList().OrderBy(x => x.level_id).ThenBy(x => x.id);
                            var datastudents = _context.student.Where(x => x.studentcol == i.ToString()&&x.s_staus=="1").ToList();
                            var datasetting = _context.systemsetting.Where(x => x.s_code == i.ToString()).FirstOrDefault();
                            ///
                            int totol = datastudents.Count(x => x.s_staus == "1");//รวมทั้งหมด
                            int totolstudenscheck = 0; ///รวมจำนวนนักเรียนที่มีการเช็ค
                            int sumcome = 0;//รวมมา
                            int sumbroken = 0;//รวมขาด
                            int sumline = 0;//รวมสาย
                            int sumla = 0;//รวมลา
                            int sumactivity = 0;//รวมกิจกรรม
                            int sumcovid = 0;//ติดโควด
                            int sumdayoff = 0;//วันหยุด
                            int sumhodiday = 0;//วันหยุด

                            string mssg = "สรุปการเช็คชื่อประจำวัน";
                            foreach (var dr in dataroom)
                            {
                                var checknameroom = datacheck.Count(x => x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name));
                                if (checknameroom > 0)
                                {
                                    var data = datacheck.Where(x =>  x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name)).ToList();
                                    var datastu = datastudents.Where(x => x.studentcol == i.ToString() && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name)).ToList();
                                    var datab = await _context.behavior.Where(x => x.ss_code == i.ToString() && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name) && x.s_year == datasetting.s_year && x.term == datasetting.term).ToListAsync();
                                    var databadd = await _context.behavioradd.Where(x => x.ss_code == i.ToString() && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name) && x.s_year == datasetting.s_year && x.term == datasetting.term).ToListAsync();
                                    var datap = await _context.period.Where(x => x.s_code == i.ToString() && x.year == datasetting.s_year && x.term == datasetting.term && x.s_floor == dr.level_id && x.room_id == Convert.ToInt32(dr.name)).ToListAsync();
                                     _LineAlert.lineImagecheckclassroom(i.ToString(), mssg, dr.token, _env.WebRootPath, data, datastu, datab, databadd, datap);
                                    // _LineAlert.lineImagecheckclassroom(i.ToString(), mssg, linecode, _env.WebRootPath, data, datastu, datab, databadd, datap);

                                }
                            }
                        }
                    }
                }
            }
        }
        private async Task SaveInBatchesAsync<T>(DotnetCoreDbContext context, List<T> entities, CancellationToken cancellationToken, int batchSize = 500) where T : class
        {
            for (int i = 0; i < entities.Count; i += batchSize)
            {
                var batch = entities.Skip(i).Take(batchSize).ToList();
                await context.Set<T>().AddRangeAsync(batch, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }
        }

        private async Task UpdateInBatchesAsync(DotnetCoreDbContext context, List<scantime> entities, CancellationToken cancellationToken, int batchSize = 500)
        {
            for (int i = 0; i < entities.Count; i += batchSize)
            {
                var batch = entities.Skip(i).Take(batchSize).ToList();
                context.scantime.UpdateRange(batch);
                await context.SaveChangesAsync(cancellationToken);
            }
        }
        private async Task SendTelegramMessageWithRetryAsync(string message, string botToken, string chatId, CancellationToken cancellationToken, int maxRetries = 3, int delayMilliseconds = 2000)
        {
            int retryCount = 0;
            int currentDelay = delayMilliseconds;

            while (true)
            {
                try
                {
                    await _telegramAlert.SendMessageAsync(message, botToken, chatId);
                    break; // ส่งสำเร็จ ออกจาก loop
                }
                catch (Exception ex)
                {
                    retryCount++;
                    if (retryCount > maxRetries)
                    {
                        _logger.LogError(ex, "Failed to send Telegram message after retries.");
                        break; // เกิน retry limit แล้วก็เลิกพยายาม
                    }

                    _logger.LogWarning(ex, $"Retry {retryCount}/{maxRetries} for sending Telegram message due to error.");
                    await Task.Delay(currentDelay, cancellationToken);
                    currentDelay *= 2; // เพิ่ม delay แบบ exponential backoff
                }
            }
        }
        private async Task ProcessScanDataAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var _context = scope.ServiceProvider.GetRequiredService<DotnetCoreDbContext>();
            _logger.LogInformation("Start sending scan data...");

            var messagesByRoom = new Dictionary<(string botToken, string chatId), List<string>>();
            var messagesDupByRoom = new Dictionary<(string botToken, string chatId), List<string>>();

            cancellationToken.ThrowIfCancellationRequested();

            string todayDatethai = DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

            var datastuall = await _context.student
                .Where(x => x.s_staus == "1")
                .ToDictionaryAsync(x => x.s_code, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            var rooms = await _context.room.ToListAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            var settingsall = await _context.systemsetting.ToListAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            var rawData = await _context.scantime
                .Where(x => x.status == null)
                .OrderBy(x => x.timestemp)
                .ToListAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            var existingChecksList = await _context.checkname
                .Where(x => x.checkdate == todayDatethai)
                .Select(x => new { x.s_code, x.checkdate, x.period })
                .ToListAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            var existingCheckSet = new HashSet<(string s_code, string checkdate, string period)>(
                existingChecksList.Select(x => (x.s_code, x.checkdate, x.period))
            );

            var filteredData = rawData
                .Where(item => DateTime.TryParseExact(item.scan_date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                .GroupBy(item =>
                {
                    DateTime.TryParseExact(item.scan_date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate);
                    string datethai = parsedDate.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

                    TimeSpan scanTime = TimeSpan.TryParse(item.scan_time, out var st) ? st : new TimeSpan(0, 0, 0);
                    string period = scanTime >= new TimeSpan(15, 30, 0) ? "20" : "0";

                    return (item.scanid, datethai, period);
                })
                .Select(g => g.OrderBy(x => x.timestemp).First())
                .ToList();

            var checksToAdd = new List<checkname>();
            var itemsToUpdate = new List<scantime>();

            foreach (var item in filteredData)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (!DateTime.TryParseExact(item.scan_date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                    continue;

                string datethai = parsedDate.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));

                if (!datastuall.TryGetValue(item.scanid, out var student))
                    continue;

                if (!TimeSpan.TryParse(item.scan_time, out TimeSpan scanTime))
                    scanTime = new TimeSpan(0, 0, 0);

                TimeSpan morningThreshold = new TimeSpan(7, 50, 0);
                TimeSpan leaveThreshold = new TimeSpan(15, 30, 0);

                string status, c1, period, msgline;

                if (scanTime >= leaveThreshold)
                {
                    status = "กลับบ้าน"; c1 = "11"; period = "20";
                    msgline = $"📤 เช็คชื่อกลับบ้าน\n🧑‍🎓 {student.titleId}{student.s_fname} {student.s_lname}\n📅 วันที่: {datethai}\n⏰ เวลา: {item.scan_time}\n📌 สถานะ: {status}";
                }
                else
                {
                    bool isLate = scanTime > morningThreshold;
                    status = isLate ? "มาสาย" : "ปกติ";
                    c1 = isLate ? "4" : "1";
                    period = "0";
                    msgline = $"✅ เช็คชื่อเข้าโรงเรียน\n🧑‍🎓 {student.titleId}{student.s_fname} {student.s_lname}\n📅 วันที่: {datethai}\n⏰ เวลา: {item.scan_time}\n📌 สถานะ: {status}";
                }

                var settings = settingsall.FirstOrDefault(x => x.s_code == student.studentcol);
                if (settings == null) continue;

                if (existingCheckSet.Contains((item.scanid, datethai, period)))
                {
                    string scanType = period == "20" ? "กลับบ้าน" : "เข้าโรงเรียน";
                    string msgDup = $"❗ นักเรียน {student.titleId}{student.s_fname} {student.s_lname} ได้สแกน{scanType}แล้ว วันที่ {datethai}";

                    var dataroomDup = rooms.FirstOrDefault(x =>
                        x.level_id == student.s_floor &&
                        x.name == student.room_id.ToString() &&
                        x.s_code == student.studentcol);

                    if (dataroomDup != null)
                    {
                        var keyDup = (dataroomDup.botToken, dataroomDup.chatId);

                        if (!messagesDupByRoom.ContainsKey(keyDup))
                            messagesDupByRoom[keyDup] = new List<string>();

                        messagesDupByRoom[keyDup].Add(msgDup);

                        // ส่งแยกให้แอดมินเฉพาะข้อความซ้ำเท่านั้น
                        //await SendTelegramMessageWithRetryAsync(msgDup, botTokenAdmin, chatIdAdmin, cancellationToken);
                    }

                    item.status = "1";
                    itemsToUpdate.Add(item);
                    continue;
                }

                var check = new checkname
                {
                    s_code = item.scanid,
                    s_floor = student.s_floor,
                    room_id = student.room_id,
                    s_year = settings.s_year,
                    term = settings.term,
                    checkdate = datethai,
                    c1 = c1,
                    period = period,
                    u_code = "",
                    ss_code = student.studentcol,
                    status = "1",
                    c_code = "",
                    lastupdate = DateTime.Now,
                    checkdate1 = item.timestemp
                };

                checksToAdd.Add(check);

                var dataroom = rooms.FirstOrDefault(x =>
                    x.level_id == student.s_floor &&
                    x.name == student.room_id.ToString() &&
                    x.s_code == student.studentcol);

                if (dataroom != null)
                {
                    var key = (dataroom.botToken, dataroom.chatId);

                    if (!messagesByRoom.ContainsKey(key))
                        messagesByRoom[key] = new List<string>();

                    messagesByRoom[key].Add(msgline);
                }

                item.status = "1";
                itemsToUpdate.Add(item);
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (checksToAdd.Any())
                await SaveInBatchesAsync(_context, checksToAdd, cancellationToken, 500);

            cancellationToken.ThrowIfCancellationRequested();

            if (itemsToUpdate.Any())
                await UpdateInBatchesAsync(_context, itemsToUpdate, cancellationToken, 500);

            _logger.LogInformation("✅ บันทึกข้อมูลเสร็จสิ้นทั้งหมด");
            // ส่งข้อความจริงทั้งหมดรวมเป็นกลุ่ม
            foreach (var entry in messagesByRoom)
            {
                var combinedMessage = string.Join("\n\n", entry.Value);
                await SendTelegramMessageWithRetryAsync(combinedMessage, entry.Key.botToken, entry.Key.chatId, cancellationToken);
                await Task.Delay(200, cancellationToken); // กัน rate-limit
            }

            // ส่งข้อความซ้ำรวมเป็นกลุ่ม
           /* foreach (var entry in messagesDupByRoom)
            {
                var combinedDup = string.Join("\n\n", entry.Value);
                await SendTelegramMessageWithRetryAsync(combinedDup, entry.Key.botToken, entry.Key.chatId, cancellationToken);
                await Task.Delay(200, cancellationToken); // กัน rate-limit
            }*/
        }
        private static TimeSpan getScheduledParsedTime()
        {
            string[] formats = { @"hh\:mm\:ss", "hh\\:mm" };
            string jobStartTime = "10:10";
            TimeSpan.TryParseExact(jobStartTime, formats, CultureInfo.InvariantCulture, out TimeSpan ScheduledTimespan);
            return ScheduledTimespan;
        }
        private static TimeSpan getJobRunDelay()
        {
            TimeSpan scheduledParsedTime = getScheduledParsedTime();
            TimeSpan curentTimeOftheDay = TimeSpan.Parse(DateTime.Now.TimeOfDay.ToString("hh\\:mm"));
            TimeSpan delayTime = scheduledParsedTime >= curentTimeOftheDay
                ? scheduledParsedTime - curentTimeOftheDay     // Initial Run, when ETA is within 24 hours
                : new TimeSpan(24, 0, 0) - curentTimeOftheDay + scheduledParsedTime;   // For every other subsequent runs
            return delayTime;
        }
        private static TimeSpan getScheduledParsedTime1()
        {
            string[] formats = { @"hh\:mm\:ss", "hh\\:mm" };
            string jobStartTime = "19:00";
            TimeSpan.TryParseExact(jobStartTime, formats, CultureInfo.InvariantCulture, out TimeSpan ScheduledTimespan);
            return ScheduledTimespan;
        }
        private static TimeSpan getJobRunDelay1()
        {
            TimeSpan scheduledParsedTime = getScheduledParsedTime1();
            TimeSpan curentTimeOftheDay = TimeSpan.Parse(DateTime.Now.TimeOfDay.ToString("hh\\:mm"));
            TimeSpan delayTime = scheduledParsedTime >= curentTimeOftheDay
                ? scheduledParsedTime - curentTimeOftheDay     // Initial Run, when ETA is within 24 hours
                : new TimeSpan(24, 0, 0) - curentTimeOftheDay + scheduledParsedTime;   // For every other subsequent runs
            return delayTime;
        }
        public override void Dispose()
        {
            base.Dispose();
            _timer.Dispose();
            _timer1.Dispose();
            _midnightTimer.Dispose();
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
        private void StartMidnightCleanup()
        {
            // คำนวณเวลาจากตอนนี้จนถึงเที่ยงคืนถัดไป
            var now = DateTime.Now;
            var midnightTonight = DateTime.Today.AddDays(1);
            var timeUntilMidnight = midnightTonight - now;

            _midnightTimer = new Timer(async _ =>
            {
                await CleanupScanTimeDataAsync();
                // หลังทำเสร็จ 1 ครั้ง → ตั้งใหม่ให้รันทุก 24 ชม.
                _midnightTimer?.Change(TimeSpan.FromDays(1), Timeout.InfiniteTimeSpan);
            }, null, timeUntilMidnight, Timeout.InfiniteTimeSpan);
        }
        private async Task CleanupScanTimeDataAsync()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var _context = scope.ServiceProvider.GetRequiredService<DotnetCoreDbContext>();
                var oldData = await _context.scantime.ToListAsync();
                _context.scantime.RemoveRange(oldData);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Scantime table cleaned at midnight.");
            }
               
        }
    }
}

