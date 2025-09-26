using System.Net;
using System.Text;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using projectjv.Models;
using System.Globalization;
namespace projectjv
{
    public class LineAlert
    {
        private readonly Dayof _Dayof = new Dayof();
        public async Task lineNotify(string msg, string token)
        {
            try
            {
                var request =  (HttpWebRequest)WebRequest.Create("https://notify-api.line.me/api/notify");
                var postData = string.Format("message={0}", msg);
                var data = Encoding.UTF8.GetBytes(postData);

                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = data.Length;
                request.Headers.Add("Authorization", "Bearer " + token);

                using (var stream = request.GetRequestStream()) stream.Write(data, 0, data.Length);
                var response = (HttpWebResponse)request.GetResponse();
                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());       
            }
           
        }
        public async Task lineImage(string msg, string token,string _web, showdataimageline data1)
        {
            try
            {
                string url;
                url= "https://korwill.com/img/line/newimage/" + getimg(_web,data1);                                                          
                //FileStream imageStream1 = new FileStream(url, FileMode.Open, FileAccess.Read);
                //PdfBitmap image1 = new PdfBitmap(imageStream1);
                var request = (HttpWebRequest)WebRequest.Create("https://notify-api.line.me/api/notify");
                var postData = string.Format("message={0}", msg);
                if (url != "")
                {
                    var imageThumbnail = string.Format("imageThumbnail={0}", url);
                    var imageFullsize = string.Format("imageFullsize={0}", url);
                    postData += "&" + imageThumbnail.ToString() + "&" + imageFullsize.ToString();
                }
                var data = Encoding.UTF8.GetBytes(postData);

                    request.Method = "POST";
                    request.ContentType = "application/x-www-form-urlencoded";
                    request.ContentLength = data.Length;
                    request.Headers.Add("Authorization", "Bearer " + token);

                    using (var stream = request.GetRequestStream()) stream.Write(data, 0, data.Length);
                    var response = (HttpWebResponse)request.GetResponse();
                    var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
           
        }
        public async Task lineImage1(string msg, string token, string _web, string data1, showdataimageline dt, List<showlevelcheck> showlevelchecks2, List<showlevelcheck> showlevelchecks3)
        {
            try
            {
                string url; 
                url = "https://korwill.com/img/line/newimage/" + getimg1(_web, data1,DateTime.Now,dt, showlevelchecks2, showlevelchecks3);
                //FileStream imageStream1 = new FileStream(url, FileMode.Open, FileAccess.Read);
                //PdfBitmap image1 = new PdfBitmap(imageStream1);
                var request = (HttpWebRequest)WebRequest.Create("https://notify-api.line.me/api/notify");
                var postData = string.Format("message={0}", msg);
                if (url != "")
                {
                    var imageThumbnail = string.Format("imageThumbnail={0}", url);
                    var imageFullsize = string.Format("imageFullsize={0}", url);
                    postData += "&" + imageThumbnail.ToString() + "&" + imageFullsize.ToString();
                }
                var data = Encoding.UTF8.GetBytes(postData);

                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = data.Length;
                request.Headers.Add("Authorization", "Bearer " + token);

                using (var stream = request.GetRequestStream()) stream.Write(data, 0, data.Length);
                var response = (HttpWebResponse)request.GetResponse();
                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

        }
        public async Task lineImagecheckclassroom(string s_code,string msg,string token,string _web,List<checkname> checknames,List<student> students,List<behavior> behaviors,List<behavioradd> behavioradds, List<period> periods)
        {
            try
            {
                string url;
                url = "https://korwill.com/img/line/newimage/"+s_code+"/" + getImagecheckClassroom(s_code,_web,checknames, students,behaviors,behavioradds,periods);
                //FileStream imageStream1 = new FileStream(url, FileMode.Open, FileAccess.Read);
                //PdfBitmap image1 = new PdfBitmap(imageStream1);
                var request = (HttpWebRequest)WebRequest.Create("https://notify-api.line.me/api/notify");
                var postData = string.Format("message={0}", msg);
                if (url != "")
                {
                    var imageThumbnail = string.Format("imageThumbnail={0}", url);
                    var imageFullsize = string.Format("imageFullsize={0}", url);
                    postData += "&" + imageThumbnail.ToString() + "&" + imageFullsize.ToString();
                }
                var data = Encoding.UTF8.GetBytes(postData);

                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = data.Length;
                request.Headers.Add("Authorization", "Bearer " + token);

                using (var stream = request.GetRequestStream()) stream.Write(data, 0, data.Length);
                var response = (HttpWebResponse)request.GetResponse();
                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

        }
        public string getimg(string _env,showdataimageline data)
        {
            
            DateTime _dateTime = Convert.ToDateTime(data.date);
            
            string datethai = _dateTime.ToString("dd MMMM yyyy", CultureInfo.CreateSpecificCulture("th-TH"));
           
            int day = (int)_dateTime.DayOfWeek;
            string url = _env + "/img/line/original/";
            if (day == 1)
            {
                url += "1.jpg";
            }else if (day == 2)
            {
                url += "2.jpg";
            }
            else if (day == 3)
            {
                url += "3.jpg";
            }
            else if (day == 4)
            {
                url += "4.jpg";
            }
            else if (day == 5)
            {
                url += "5.jpg";
            }
            string filePath = System.IO.Path.Combine(url);
            string pathnew = _env + "/img/line/newimage";
            using var image1 = SixLabors.ImageSharp.Image.Load(filePath);
            FontCollection collection = new();
            var path = System.IO.Path.GetFullPath(System.IO.Path.Combine(_env, "Font")); // Path to the Resources folder
            FontFamily family = collection.Add(System.IO.Path.Combine(path, "Poppins-Bold.ttf")); // Path incl filename for our font
            FontFamily family1 = collection.Add(System.IO.Path.Combine(path, "THSarabun.ttf")); // Path incl filename for our font
            Font font = family.CreateFont(110, FontStyle.Bold); // Fontsize is 80 and Fontstyle is Regular
            Font font1 = family1.CreateFont(80, FontStyle.Bold);

            // The options are optional
            TextOptions options = new(font)
            {
                Origin = new PointF(150, 100), // Set the rendering origin with the x and y coordinates
                TabWidth = 8, // A tab renders as 8 spaces wide
                WrappingLength = 1400, // Greater than zero so we will word wrap at 1400 pixels wide
                HorizontalAlignment = HorizontalAlignment.Left,
            };
            string []date1 = _dateTime.ToString().Split(' ');
            string []date = date1[0].ToString().Split('/');
            string yourTextdate_d = date[1];
            string yourTextdate_m = _Dayof.genMm(date[0]);
            string yourTextdate_y = Convert.ToString(Convert.ToInt32(date[2])+543);
            string yourText1 = data.ma;
            string yourText2 = data.la;
            string yourText3 = data.say;
            string yourText4 = data.kad;
            string yourTexttotal = data.totol;


            int x1 = 650;
            int y = 560;
            if (day == 1)
            {
                image1.Mutate(x => x.DrawText(yourTextdate_d, font1, Color.Black, new PointF(x1, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_m, font1, Color.Black, new PointF(x1 + 250, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_y, font1, Color.Black, new PointF(x1 + 600, y)));
            }else if (day == 20)
            {
                image1.Mutate(x => x.DrawText(yourTextdate_d, font1, Color.Black, new PointF(x1, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_m, font1, Color.Black, new PointF(x1 + 280, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_y, font1, Color.Black, new PointF(x1 + 630, y)));
            }
            else if (day == 3)
            {
                image1.Mutate(x => x.DrawText(yourTextdate_d, font1, Color.Black, new PointF(x1-70, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_m, font1, Color.Black, new PointF(x1 + 190, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_y, font1, Color.Black, new PointF(x1 + 540, y)));
            }
            else if (day == 4)
            {
                image1.Mutate(x => x.DrawText(yourTextdate_d, font1, Color.Black, new PointF(x1+30, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_m, font1, Color.Black, new PointF(x1 + 280, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_y, font1, Color.Black, new PointF(x1 + 630, y)));
            }
            else if (day == 5)
            {
                image1.Mutate(x => x.DrawText(yourTextdate_d, font1, Color.Black, new PointF(x1-10, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_m, font1, Color.Black, new PointF(x1 + 230, y)));
                image1.Mutate(x => x.DrawText(yourTextdate_y, font1, Color.Black, new PointF(x1 + 570, y)));
            }



            image1.Mutate(x => x.DrawText(yourText1, font, Color.Black, new PointF(630, 880)));
            image1.Mutate(x => x.DrawText(yourText2, font, Color.Black, new PointF(630, 1220)));
            image1.Mutate(x => x.DrawText(yourText3, font, Color.Black, new PointF(630, 1560)));
            image1.Mutate(x => x.DrawText(yourText4, font, Color.Black, new PointF(630, 1900)));

            image1.Mutate(x => x.DrawText(yourTexttotal, font1, Color.Black, new PointF(x1 + 100, y+90)));

            image1.Save(System.IO.Path.Combine(pathnew, "test.jpg"));
            return "test.jpg";
        }

        public string  getImagecheckClassroom(string s_code, string _web, List<checkname> checknames,List<student> students,List<behavior> behaviors,List<behavioradd> behavioradds,List<period> periods)
        {
            string datethai = System.DateTime.Now.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            string url = _web + "/img/line/original/"+ s_code+ "/classroom.jpg";
            string filePath = System.IO.Path.Combine(url);
            string pathnew = _web + "/img/line/newimage/"+s_code;
            using var image1 = SixLabors.ImageSharp.Image.Load(filePath);
            FontCollection collection = new();
            var path = System.IO.Path.GetFullPath(System.IO.Path.Combine(_web, "Font")); // Path to the Resources folder
            FontFamily family = collection.Add(System.IO.Path.Combine(path, "Poppins-Bold.ttf")); // Path incl filename for our font
            FontFamily family1 = collection.Add(System.IO.Path.Combine(path, "THSarabun.ttf")); // Path incl filename for our font
            Font font = family.CreateFont(110, FontStyle.Bold); // Fontsize is 80 and Fontstyle is Regular
            Font font1 = family1.CreateFont(40, FontStyle.Bold);
            Font font2 = family1.CreateFont(28, FontStyle.Italic);
            Font font3 = family1.CreateFont(20, FontStyle.Italic);
            // The options are optional
            TextOptions options = new(font)
            {
                Origin = new PointF(150, 100), // Set the rendering origin with the x and y coordinates
                TabWidth = 8, // A tab renders as 8 spaces wide
                WrappingLength = 1400, // Greater than zero so we will word wrap at 1400 pixels wide
                HorizontalAlignment = HorizontalAlignment.Left,
            };
            int x1 = 980;
            int y = 90;
            string dd = _Dayof.genDay(Convert.ToDateTime(checknames[0].checkdate1));
            image1.Mutate(x => x.DrawText(datethai, font1, Color.Black, new PointF(x1, y )));
            image1.Mutate(x => x.DrawText("เช็คชื่อวัน "+dd, font1, Color.Black, new PointF(x1, y + 70)));
            image1.Mutate(x => x.DrawText(checknames[0].s_floor + "/" + checknames[0].room_id, font1, Color.Black, new PointF(x1, y+150)));

            ///นักเรียน
            ///
            int xx = 50;
            int yy = 368;
            int i = 1;
           
            foreach (var dr in students)
            {
                if (i == 10)
                {
                    yy -= 4;
                }else if (i == 20||i==30||i==40||i==50)
                {
                    yy -= 6;
                }
                image1.Mutate(x => x.DrawText(i.ToString(), font2, Color.Black, new PointF(xx, yy+=28)));
                image1.Mutate(x => x.DrawText(dr.titleId+""+dr.s_fname+" "+dr.s_lname, font2, Color.Black, new PointF(xx+45, yy)));
                int xx1 = 420;
                
                for (int a = 0; a <= 10; a++)
                {
                    string str = "ไม่ได้เช็ค";
                    var datac = checknames.Where(x => x.period == a.ToString() && x.s_code == dr.s_code).FirstOrDefault();
                    if (datac != null)
                    {
                        if (datac.c1 == "1")
                        {
                            str = "มา";
                        }else if (datac.c1 == "2")
                        {
                            str = "ขาด";
                        }
                        else if (datac.c1 == "3")
                        {
                            str = "ลา";
                        }
                        else if (datac.c1 == "4")
                        {
                            str = "มาสาย";
                        }
                        else if (datac.c1 == "5")
                        {
                            str = "หนี";
                        }
                        else if (datac.c1 == "6")
                        {
                            str = "กิจกรรม";
                        }
                        else if (datac.c1 == "7")
                        {
                            str = "โควิด";
                        }
                        else if (datac.c1 == "8")
                        {
                            str = "วันหยุด";
                        }
                        else if (datac.c1 == "9")
                        {
                            str = "สอบ";
                        }
                        else if (datac.c1 == "11")
                        {
                            str = "สแกนกลับ";
                        }
                        else if (datac.c1 == "22")
                        {
                            str = "ไม่สแกนกลับ";
                        }
                        image1.Mutate(x => x.DrawText(str, font2, Color.Black, new PointF(xx1, yy)));
                        xx1 += 80;
                    }
                    else
                    {
                        image1.Mutate(x => x.DrawText(str, font3, Color.Black, new PointF(xx1, yy)));
                        if (a == 4||a==8)
                        {
                            xx1 += 20;
                        }
                        xx1 += 70;
                    }
                   
                    
                }

                decimal b_b = behaviors.Where(x => x.s_code == dr.s_code).Sum(x => x.score);
                decimal b_add = behavioradds.Where(x => x.s_code == dr.s_code).Sum(x=>x.score);
                decimal sumb = b_b - b_add;
                string ssb = "-" + sumb;
                if (sumb <= 0)
                {
                    ssb = sumb.ToString();
                }
               
               
                image1.Mutate(x => x.DrawText(ssb, font2, Color.Black, new PointF(1290, yy)));
                i += 1;
            }
            int x_0 = 50;
            int y_0 = 1800;
            int x_1 = 700;
            int y_1 = 1800;
            for (int a=0;a<=10;a++)
            {
                
                if (a < 6)
                {

                    if (a == 0)
                    {
                        image1.Mutate(x => x.DrawText("-เข้าแถว", font3, Color.Black, new PointF(x_0, y_0)));
                    }
                    else
                    {

                        var datap = periods.Where(x => x.period_id == a && x.period_day == dd).FirstOrDefault();
                        if (datap == null)
                        {
                            image1.Mutate(x => x.DrawText("-คาบ" + a.ToString() + " ว่าง", font3, Color.Black, new PointF(x_0, y_0+=20)));
                        }
                        else
                        {
                            image1.Mutate(x => x.DrawText("-คาบ" + a.ToString() + " วิชา " + datap.subject_name, font3, Color.Black, new PointF(x_0, y_0+=20)));
                        }

                    }

                }
                else
                {
                    var datap = periods.Where(x => x.period_id == a && x.period_day == dd).FirstOrDefault();
                    if (datap == null)
                    {
                        image1.Mutate(x => x.DrawText("-คาบ" + a.ToString() + " ว่าง", font3, Color.Black, new PointF(x_1, y_1 += 20)));
                    }
                    else
                    {
                        image1.Mutate(x => x.DrawText("-คาบ" + a.ToString() + " วิชา " + datap.subject_name, font3, Color.Black, new PointF(x_1, y_1 += 20)));
                    }
                }
            }


            string nameImg ="M"+students[0].s_floor.Substring(2)+"-"+ students[0].room_id + ".jpg";

            image1.Save(System.IO.Path.Combine(pathnew, nameImg));
            return nameImg;
        }

        public string getimg1(string _env, string data, DateTime date1, showdataimageline dt, List<showlevelcheck> showlevelchecks2, List<showlevelcheck> showlevelchecks3)
        {
            string dd = _Dayof.genDay(date1);
            string[] date = data.ToString().Split('/');
            string yourTextdate_d = date[0];
            string yourTextdate_m = _Dayof.genMm(date[1]);
            string yourTextdate_y = date[2];
            string url = _env + "/img/line/original/";
            url += "12.jpg";

            string filePath = System.IO.Path.Combine(url);
            string pathnew = _env + "/img/line/newimage";
            using var image1 = SixLabors.ImageSharp.Image.Load(filePath);
            FontCollection collection = new();
            var path = System.IO.Path.GetFullPath(System.IO.Path.Combine(_env, "Font")); // Path to the Resources folder
            FontFamily family = collection.Add(System.IO.Path.Combine(path, "Poppins-Bold.ttf")); // Path incl filename for our font
            FontFamily family1 = collection.Add(System.IO.Path.Combine(path, "THSarabun.ttf")); // Path incl filename for our font
            Font font = family.CreateFont(110, FontStyle.Bold); // Fontsize is 80 and Fontstyle is Regular
            Font font1 = family1.CreateFont(120, FontStyle.Bold);
            Font font2 = family1.CreateFont(110, FontStyle.Bold);

            // The options are optional
            TextOptions options = new(font)
            {
                Origin = new PointF(150, 100), // Set the rendering origin with the x and y coordinates
                TabWidth = 8, // A tab renders as 8 spaces wide
                WrappingLength = 1400, // Greater than zero so we will word wrap at 1400 pixels wide
                HorizontalAlignment = HorizontalAlignment.Left,
            };


            int x1 = 3150;
            int y = 125;
            int yy1 = 670;
            image1.Mutate(x => x.DrawText(dd, font1, Color.Black, new PointF(x1-500, y)));
            image1.Mutate(x => x.DrawText(yourTextdate_d, font1, Color.Black, new PointF(x1, y)));
            image1.Mutate(x => x.DrawText(yourTextdate_m, font1, Color.Black, new PointF(x1 + 380, y)));
            image1.Mutate(x => x.DrawText(yourTextdate_y, font1, Color.Black, new PointF(x1 + 950, y)));

            int xx1 = 0;
            int yyy1 = 4230;
            image1.Mutate(x => x.DrawText(dt.totol, font1, Color.Black, new PointF(x1-50, y+128)));
            image1.Mutate(x => x.DrawText(dt.ma, font, Color.Black, new PointF(x1 - 800, y + yyy1)));
            image1.Mutate(x => x.DrawText(dt.say, font, Color.Black, new PointF(xx1+3000, y + yyy1)));
            image1.Mutate(x => x.DrawText(dt.la, font, Color.Black, new PointF(xx1 + 3550, y + yyy1)));
            image1.Mutate(x => x.DrawText(dt.kad, font, Color.Black, new PointF(xx1 + 4050, y + yyy1)));

            int sumunit = 0;int summa = 0;int sumsay = 0;int sumla = 0;int sumkad = 0;int sumtotol = 0;

            foreach(var dr in showlevelchecks2)
            {
                image1.Mutate(x => x.DrawText(dr.name, font2, Color.Black, new PointF(xx1 + 110, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.unit, font2, Color.Black, new PointF(xx1 + 480, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.ma, font2, Color.Black, new PointF(xx1 + 790, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.say, font2, Color.Black, new PointF(xx1 + 1120, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.la, font2, Color.Black, new PointF(xx1 + 1450, yy1 + 92)));
                if (Convert.ToInt16(dr.kad) > 0)
                {
                    image1.Mutate(x => x.DrawText(dr.kad, font2, Color.Red, new PointF(xx1 + 1760, yy1 + 92)));
                }
                else
                {
                    image1.Mutate(x => x.DrawText(dr.kad, font2, Color.Black, new PointF(xx1 + 1760, yy1 + 92)));
                }
                
                image1.Mutate(x => x.DrawText(dr.totol, font2, Color.Black, new PointF(xx1 + 2060, yy1 += 92)));
                sumunit += Convert.ToInt32(dr.unit);
                summa += Convert.ToInt32(dr.ma);
                sumsay += Convert.ToInt32(dr.say);
                sumla += Convert.ToInt32(dr.la);
                sumkad += Convert.ToInt32(dr.kad);
                sumtotol += Convert.ToInt32(dr.totol);

            }
            ///รวมม.ต้น
            image1.Mutate(x => x.DrawText(sumunit.ToString(), font2, Color.Black, new PointF(xx1 + 460, y + 4230)));
            image1.Mutate(x => x.DrawText(summa.ToString(), font2, Color.Black, new PointF(xx1 + 790, y + 4230)));
            image1.Mutate(x => x.DrawText(sumsay.ToString(), font2, Color.Black, new PointF(xx1 + 1120, y + 4230)));
            image1.Mutate(x => x.DrawText(sumla.ToString(), font2, Color.Black, new PointF(xx1 + 1440, y + 4230)));
            image1.Mutate(x => x.DrawText(sumkad.ToString(), font2, Color.Black, new PointF(xx1 + 1740, y + 4230)));
            image1.Mutate(x => x.DrawText(sumtotol.ToString(), font2, Color.Black, new PointF(xx1 + 2020, y + 4230)));
            yy1 = 670;
            sumunit =0;summa = 0;sumsay = 0;sumla = 0;sumkad = 0;sumtotol = 0;
            foreach (var dr in showlevelchecks3)
            {
               
                image1.Mutate(x => x.DrawText(dr.name, font2, Color.Black, new PointF(xx1 + 2300, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.unit, font2, Color.Black, new PointF(xx1 +2670, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.ma, font2, Color.Black, new PointF(xx1 +2980, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.say, font2, Color.Black, new PointF(xx1 +3330, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.la, font2, Color.Black, new PointF(xx1 +3630, yy1 + 92)));
                if (Convert.ToInt16(dr.kad) > 0)
                {
                    image1.Mutate(x => x.DrawText(dr.kad, font2, Color.Red, new PointF(xx1 + 3940, yy1 + 92)));
                }
                else
                {
                    image1.Mutate(x => x.DrawText(dr.kad, font2, Color.Black, new PointF(xx1 + 3940, yy1 + 92)));
                }
                    
                image1.Mutate(x => x.DrawText(dr.totol, font2, Color.Black, new PointF(xx1 +4230, yy1 += 92)));
                sumunit += Convert.ToInt32(dr.unit);
                summa += Convert.ToInt32(dr.ma);
                sumsay += Convert.ToInt32(dr.say);
                sumla += Convert.ToInt32(dr.la);
                sumkad += Convert.ToInt32(dr.kad);
                sumtotol += Convert.ToInt32(dr.totol);
            }
            /////รวมม.ปลาย
            ///
            int yy3 = y + 3770;
            image1.Mutate(x => x.DrawText(sumunit.ToString(), font2, Color.Black, new PointF(xx1 + 2650, yy3)));
            image1.Mutate(x => x.DrawText(summa.ToString(), font2, Color.Black, new PointF(xx1 + 2980, yy3)));
            image1.Mutate(x => x.DrawText(sumsay.ToString(), font2, Color.Black, new PointF(xx1 + 3330, yy3)));
            image1.Mutate(x => x.DrawText(sumla.ToString(), font2, Color.Black, new PointF(xx1 + 3630, yy3)));
            image1.Mutate(x => x.DrawText(sumkad.ToString(), font2, Color.Black, new PointF(xx1 + 3940, yy3)));
            image1.Mutate(x => x.DrawText(sumtotol.ToString(), font2, Color.Black, new PointF(xx1 + 4210, yy3)));


            image1.Save(System.IO.Path.Combine(pathnew, "test.jpg"));
            return "test.jpg";
        }
        public string getpdf(string _env, showdatastu data)
        {
            string namepdf = "สรุปนักเรียนที่ขาดเรียนหรือไม่ได้สแกนบัตร.pdf";

            try
            {

            }catch(Exception ex)
            {
                return null;
            }
            return namepdf;
        }
        public async Task SendMessageAsync(string message, string botToken, string chatId)
        {
            using HttpClient client = new HttpClient();
            string url = $"https://api.telegram.org/bot{botToken}/sendMessage?chat_id={chatId}&text={Uri.EscapeDataString(message)}";

            HttpResponseMessage response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("ส่งข้อความสำเร็จ");
            }
            else
            {
                Console.WriteLine("เกิดข้อผิดพลาด: " + response.StatusCode);
            }
        }
    }
}