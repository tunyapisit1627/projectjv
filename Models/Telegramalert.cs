using System;
using Microsoft.EntityFrameworkCore;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using DocumentFormat.OpenXml.Bibliography;
using System.Globalization;

namespace projectjv.Models
{
    public class Telegramalert
    {
        private readonly Dayof _Dayof = new Dayof();
        //  private static readonly string botToken = "7763196787:AAFnU_LOXZVnuUuxSp6q054aOgBLqmg7mXw";
        // private static readonly string chatId = "5900486180";
        private readonly IServiceProvider _serviceProvider;
        public Telegramalert(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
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
        public async Task SendPhotoAsync(string caption, string photoUrl, string botToken, string chatId)
        {
            using HttpClient client = new HttpClient();
            string url = $"https://api.telegram.org/bot{botToken}/sendPhoto";

            var parameters = new Dictionary<string, string>
    {
        { "chat_id", chatId },
        { "photo", photoUrl }, // สามารถใส่ลิงก์รูป เช่น https://example.com/image.jpg
        { "caption", caption }
    };

            using var content = new FormUrlEncodedContent(parameters);
            HttpResponseMessage response = await client.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("ส่งรูปภาพสำเร็จ");
            }
            else
            {
                Console.WriteLine($"เกิดข้อผิดพลาด: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
            }
        }
        public async Task<string> getimg1Async(string _env, string data, DateTime date1, showdataimageline dt, List<showlevelcheck> showlevelchecks2, List<showlevelcheck> showlevelchecks3, string botToken, string chatId)
        {
            string dd = _Dayof.genDay(date1);
            string[] date = data.ToString().Split('/');
            string yourTextdate_d = date[0];
            string yourTextdate_m = _Dayof.genMm(date[1]);
            string yourTextdate_y = date[2];
            string originalPath = Path.Combine(_env, "img", "line", "original", "12.jpg");
            string newImagePath = Path.Combine(_env, "img", "line", "newimage", "test.jpg");
            using var image1 = SixLabors.ImageSharp.Image.Load(originalPath);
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
            image1.Mutate(x => x.DrawText(dd, font1, Color.Black, new PointF(x1 - 500, y)));
            image1.Mutate(x => x.DrawText(yourTextdate_d, font1, Color.Black, new PointF(x1, y)));
            image1.Mutate(x => x.DrawText(yourTextdate_m, font1, Color.Black, new PointF(x1 + 380, y)));
            image1.Mutate(x => x.DrawText(yourTextdate_y, font1, Color.Black, new PointF(x1 + 950, y)));

            int xx1 = 0;
            int yyy1 = 4230;
            image1.Mutate(x => x.DrawText(dt.totol, font1, Color.Black, new PointF(x1 - 50, y + 128)));
            image1.Mutate(x => x.DrawText(dt.ma, font, Color.Black, new PointF(x1 - 800, y + yyy1)));
            image1.Mutate(x => x.DrawText(dt.say, font, Color.Black, new PointF(xx1 + 3000, y + yyy1)));
            image1.Mutate(x => x.DrawText(dt.la, font, Color.Black, new PointF(xx1 + 3550, y + yyy1)));
            image1.Mutate(x => x.DrawText(dt.kad, font, Color.Black, new PointF(xx1 + 4050, y + yyy1)));

            int sumunit = 0; int summa = 0; int sumsay = 0; int sumla = 0; int sumkad = 0; int sumtotol = 0;

            foreach (var dr in showlevelchecks2)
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
            sumunit = 0; summa = 0; sumsay = 0; sumla = 0; sumkad = 0; sumtotol = 0;
            foreach (var dr in showlevelchecks3)
            {

                image1.Mutate(x => x.DrawText(dr.name, font2, Color.Black, new PointF(xx1 + 2300, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.unit, font2, Color.Black, new PointF(xx1 + 2670, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.ma, font2, Color.Black, new PointF(xx1 + 2980, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.say, font2, Color.Black, new PointF(xx1 + 3330, yy1 + 92)));
                image1.Mutate(x => x.DrawText(dr.la, font2, Color.Black, new PointF(xx1 + 3630, yy1 + 92)));
                if (Convert.ToInt16(dr.kad) > 0)
                {
                    image1.Mutate(x => x.DrawText(dr.kad, font2, Color.Red, new PointF(xx1 + 3940, yy1 + 92)));
                }
                else
                {
                    image1.Mutate(x => x.DrawText(dr.kad, font2, Color.Black, new PointF(xx1 + 3940, yy1 + 92)));
                }

                image1.Mutate(x => x.DrawText(dr.totol, font2, Color.Black, new PointF(xx1 + 4230, yy1 += 92)));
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

            // บันทึกภาพ
            image1.Save(newImagePath);

            // --- ส่งภาพไป Telegram ---
            await SendPhotoToTelegramAsync(botToken, chatId, newImagePath, "📸 ภาพรายงานประจำวันที่ " + data);

            return "test.jpg";
        }
        public async Task<string> getimg2Async(string _env, showdataimageline data, string botToken, string chatId)
        {

            return "";
        }
        public async Task SendPhotoToTelegramAsync(string botToken, string chatId, string filePath, string caption)
        {
            using HttpClient client = new HttpClient();
            string url = $"https://api.telegram.org/bot{botToken}/sendPhoto";

            using MultipartFormDataContent form = new MultipartFormDataContent();
            form.Add(new StringContent(chatId), "chat_id");
            form.Add(new StringContent(caption), "caption");

            using var fs = File.OpenRead(filePath);
            form.Add(new StreamContent(fs), "photo", Path.GetFileName(filePath));

            HttpResponseMessage response = await client.PostAsync(url, form);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ Error sending photo: {response.StatusCode} - {error}");
            }
            else
            {
                Console.WriteLine("✅ ส่งรูปภาพสำเร็จ");
            }
        }
    }
}

