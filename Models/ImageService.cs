using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Globalization;
namespace projectjv.Models
{
	public class ImageService
	{
        private readonly string _env;

        public ImageService(string env)
        {
            _env = env;
        }

        public string GetImageForDay(DateTime date)
        {
            string imageFile = date.DayOfWeek switch
            {
                DayOfWeek.Monday => "1.jpg",
                DayOfWeek.Tuesday => "2.jpg",
                DayOfWeek.Wednesday => "3.jpg",
                DayOfWeek.Thursday => "4.jpg",
                DayOfWeek.Friday => "5.jpg",
                _ => null
            };

            if (imageFile == null)
                return null;

            string filePath = Path.Combine(_env, "img", "line", "original", imageFile);
            return filePath;
        }

        public string CreateAttendanceImage(string name, string subject, string time, DateTime date)
        {
            string fontPath = Path.Combine(_env, "img", "font");
            string templatePath = GetImageForDay(date);
            if (templatePath == null || !File.Exists(templatePath)) return null;

            string outputDir = Path.Combine(_env, "img", "line", "create");
            if (!Directory.Exists(outputDir)) Directory.CreateDirectory(outputDir);

            var (fontLarge, fontSubject, fontTime, fontDate) = LoadFonts(fontPath);

            using Image image = Image.Load(templatePath);

            string formattedDate = date.ToString("dd MMM yyyy", new CultureInfo("th-TH"));

            image.Mutate(ctx => {
                ctx.DrawText(name, fontLarge, Color.Black, new PointF(330, 400));
                ctx.DrawText(subject, fontSubject, Color.Black, new PointF(280, 700));
                ctx.DrawText(time, fontTime, Color.Black, new PointF(280, 820));
                ctx.DrawText(formattedDate, fontDate, Color.Black, new PointF(600, 850));
            });

            string filename = $"img_{DateTime.Now:yyyyMMdd_HHmmssfff}.jpg";
            string outputPath = Path.Combine(outputDir, filename);
            image.Save(outputPath);

            return filename;
        }

        private (Font fontLarge, Font fontSubject, Font fontTime, Font fontDate) LoadFonts(string fontPath)
        {
            var collection = new FontCollection();
            FontFamily bold = collection.Add(Path.Combine(fontPath, "Poppins-Bold.ttf"));
            FontFamily sarabun = collection.Add(Path.Combine(fontPath, "THSarabun.ttf"));

            return (
                bold.CreateFont(110, FontStyle.Bold),
                sarabun.CreateFont(40, FontStyle.Bold),
                sarabun.CreateFont(28, FontStyle.Italic),
                sarabun.CreateFont(20, FontStyle.Italic)
            );
        }
    }
}

