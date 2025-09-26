using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Drawing;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using Emgu.CV.Face;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectjv.Controllers
{
    public class FaceRecognitionController : Controller
    {
        private readonly string _faceCascadePath = "wwwroot/haarcascade_frontalface_default.xml";
        private readonly FaceRecognizer _faceRecognizer;

       public FaceRecognitionController()
        {
            _faceRecognizer = new LBPHFaceRecognizer();
            if (System.IO.File.Exists("wwwroot/trained_model.xml"))
            {
                _faceRecognizer.Read("wwwroot/trained_model.xml");
            }
        }
        // GET: /<controller>/
        public IActionResult FaceRecognition()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ScanFace([FromBody] FaceInputModel model)
        {
            if (model?.Image == null) return BadRequest("No image received.");

            // แปลง Base64 เป็นไฟล์รูปภาพ
            string base64 = model.Image.Split(',')[1]; // ตัด "data:image/jpeg;base64,"
            byte[] imageBytes = Convert.FromBase64String(base64);
            string filePath = Path.Combine("wwwroot/uploads", $"{Guid.NewGuid()}.jpg");
            System.IO.File.WriteAllBytes(filePath, imageBytes);

            // ตรวจจับใบหน้า
            string result = DetectAndCompareFace(filePath);
            return Ok(new { success = result != "Not Matched", name = result });
        }

        private string DetectAndCompareFace(string filePath)
        {
            using var faceCascade = new CascadeClassifier(_faceCascadePath);
            using var image = new Image<Bgr, byte>(filePath);
            using var gray = image.Convert<Gray, byte>();

            var faces = faceCascade.DetectMultiScale(gray, 1.1, 5);
            if (faces.Length == 0) return "Not Matched";

            // โหลดใบหน้าจากฐานข้อมูล
            var knownFaces = LoadKnownFaces();

            foreach (var face in faces)
            {
                var faceRegion = gray.Copy(face).Resize(100, 100, Inter.Cubic);
                foreach (var knownFace in knownFaces)
                {
                    //  double score = knownFace.Item2.Match(faceRegion, Emgu.CV.Face.FaceRecognizer.Distances.L2);
                    var result = _faceRecognizer.Predict(faceRegion);
                    double score = result.Distance;
                    if (score < 3000) // กำหนด Threshold
                        return knownFace.Item1;
                }
            }

            return "Not Matched";
        }

        private List<Tuple<string, Image<Gray, byte>>> LoadKnownFaces()
        {
            var knownFaces = new List<Tuple<string, Image<Gray, byte>>>();
            string[] files = Directory.GetFiles("wwwroot/database");

            foreach (var file in files)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                var img = new Image<Gray, byte>(file).Resize(100, 100, Inter.Cubic);
                knownFaces.Add(new Tuple<string, Image<Gray, byte>>(name, img));
            }

            return knownFaces;
        }


    }
    public class FaceInputModel
    {
        public string Image { get; set; }
    }
}

