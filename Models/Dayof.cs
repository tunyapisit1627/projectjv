using System;
using System.Drawing;
using DocumentFormat.OpenXml.Office2010.Excel;
using ImageProcessor;

namespace projectjv.Models
{
	public class Dayof
	{
		public string genDay(DateTime date)
        {
			int day = (int)date.DayOfWeek;
			string dayy = "";

            if (day == 1)
            {
				dayy="จันทร์";
            }else if (day == 2)
			{
				dayy = "อังคาร";
			}
			else if (day == 3)
			{
				dayy = "พุธ";
			}
			else if (day == 4)
			{
				dayy = "พฤหัสบดี";
			}
			else if (day == 5)
			{
				dayy = "ศุกร์";
			}
			else if (day == 6)
			{
				dayy = "เสาร์";
			}
			else if (day == 0)
			{
				dayy = "อาทิตย์";
			}
			return dayy;
        }
        public string genMm(string date)
        {
            string name = "";
            if (date == "1"||date=="01")
            {
                name = "มกราคม";
            }
            else if (date == "2" || date == "02")
            {
                name = "กุมภาพันธ์";
            }
            else if (date == "3" || date == "03")
            {
                name = "มีนาคม";
            }
            else if (date == "4" || date == "04")
            {
                name = "เมษายน";
            }
            else if (date == "5" || date == "05")
            {
                name = "พฤษภาคม";
            }
            else if (date == "6" || date == "06")
            {
                name = "มิถุนายน";
            }
            else if (date == "7" || date == "07")
            {
                name = "กรกฎาคม";
            }
            else if (date == "8" || date == "08")
            {
                name = "สิงหาคม";
            }
            else if (date == "9" || date == "09")
            {
                name = "กันยายน";
            }
            else if (date == "10")
            {
                name = "ตุลาคม";
            }
            else if (date == "11")
            {
                name = "พฤศจิกายน";
            }
            else if (date == "12")
            {
                name = "ธันวาคม";
            }

            return name;
        }
        public int genDay1(string day)
        {
            //int day = (int)date.DayOfWeek;
            int dayy = 0;

            if (day == "จันทร์")
            {
                dayy = 1;
            }
            else if (day == "อังคาร")
            {
                dayy = 2;
            }
            else if (day == "พุธ")
            {
                dayy = 3;
            }
            else if (day == "พฤหัสบดี")
            {
                dayy = 4;
            }
            else if (day == "ศุกร์")
            {
                dayy = 5;
            }
            else if (day == "เสาร์")
            {
                dayy = 6;
            }
            else if (day == "อาทิตย์")
            {
                dayy = 7;
            }
            return dayy;
        }
        public  byte[] ResizeImage(Stream strImage, int maxHeight)
        {

            var image = new Bitmap(strImage);

            // Get the image's original width and height
            var originalWidth = image.Width;
            var originalHeight = image.Height;

            // To preserve the aspect ratio
            var ratio = (float)maxHeight / (float)originalHeight;

            // New width and height based on aspect ratio
            var newWidth = (int)(originalWidth * ratio);
            var newHeight = (int)(originalHeight * ratio);
            var mem = new MemoryStream();
            using (var img = new ImageFactory())
            {
                img.Load(strImage);
                img.Resize(new System.Drawing.Size(newWidth, newHeight)).Save(mem);
            }

            return mem.ToArray();
        }
        //หาวันมาเรียน
        public string gentypecheckname(string c1)
        {
            string msg = "";
            if (c1 == "1")
            {
                msg = "มา";
            }else if (c1 == "2")
            {
                msg = "ขาด";
            }
            else if (c1 == "3")
            {
                msg = "ลา";
            }
            else if (c1 == "4")
            {
                msg = "มาสาย";
            }
            else if (c1 == "5")
            {
                msg = "หนี";
            }
            else if (c1 == "6")
            {
                msg = "กิจกรรม";
            }
            else if (c1 == "7")
            {
                msg = "โควิด";
            }
            return msg;
        }
        //หาร้อยละ
        public string  genpercentage(decimal totol,decimal a)
        {
            string msg = "";
            decimal sum = (a * 100) / totol;
            msg = sum.ToString("#,###.00");
            return msg;
        }
        public string gensdq(sdq data)
        {
            string msg = "";
            int sum = data.c1 + data.c2 + data.c3 + data.c4 + data.c5 + data.c6 + data.c7 + data.c8 + data.c9 + data.c10 + data.c11 + data.c12 + data.c13 + data.c14 + data.c15 + data.c16 + data.c17 + data.c18 + data.c19 + data.c20 + data.c21 + data.c22 + data.c23 + data.c24 + data.c25;
            if (sum > 18)
            {
                msg = "มีปัญหา";
            }else if (sum > 16)
            {
                msg = "เสี่ยง";
            }
            else
            {
                msg = "ปกติ";
            }

            return msg;
        }
        public string sumgensdq(sdq data, sdq data2, sdq data3)
        {
            string msg = "";
            int s1= data.c1 + data.c2 + data.c3 + data.c4 + data.c5 + data.c6 + data.c7 + data.c8 + data.c9 + data.c10 + data.c11 + data.c12 + data.c13 + data.c14 + data.c15 + data.c16 + data.c17 + data.c18 + data.c19 + data.c20 + data.c21 + data.c22 + data.c23 + data.c24 + data.c25;
            int s2 = data2.c1 + data2.c2 + data2.c3 + data2.c4 + data2.c5 + data2.c6 + data2.c7 + data2.c8 + data2.c9 + data2.c10 + data2.c11 + data2.c12 + data2.c13 + data2.c14 + data2.c15 + data2.c16 + data2.c17 + data2.c18 + data2.c19 + data2.c20 + data2.c21 + data2.c22 + data2.c23 + data2.c24 + data2.c25;
            int s3 = data3.c1 + data3.c2 + data3.c3 + data3.c4 + data3.c5 + data3.c6 + data3.c7 + data3.c8 + data3.c9 + data3.c10 + data3.c11 + data3.c12 + data3.c13 + data3.c14 + data3.c15 + data3.c16 + data3.c17 + data3.c18 + data3.c19 + data3.c20 + data3.c21 + data3.c22 + data3.c23 + data3.c24 + data3.c25;
            decimal sum = (s1 + s2 + s3) / 3;
            if (sum > 18)
            {
                msg = "มีปัญหา";
            }
            else if (sum > 16)
            {
                msg = "เสี่ยง";
            }
            else
            {
                msg = "ปกติ";
            }

            return msg;
        }
        public string gensdq1(sdq data)
        {
            string msg = "";
            int sum = gesdqd2(data.d2) + gesdqd2(data.d3) + gesdqd2(data.d4) + gesdqd2(data.d5) + gesdqd2(data.d6) + gesdqd2(data.d7);
            if (sum > 2)
            {
                msg = "มีปัญหา";
            }
            else if (sum > 0)
            {
                msg = "เสี่ยง";
            }
            else
            {
                msg = "ปกติ";
            }

            return msg;
        }
        ////1. ด้านพฤติกรรมด้านอารมณ์
        public string[] gesdq1_1(sdq data)
        {
            int sum = 0;
            if (data == null)
            {
                sum = 0;
            }
            else
            {
                sum = data.c3 + data.c8 + data.c13 + data.c16 + data.c24;
            }
            string m;
            
            if (sum > 6)
            {
                m = "มีปัญหา";
            }else if (sum > 5)
            {
                m = "เสี่ยง";
            }
            else 
            {
                m = "ปกติ";
            }
            string[] msg ={ sum.ToString(),m };
            return msg;
        }
        public string[] sumgesdq1_1(sdq data,sdq data2,sdq data3)
        {
            decimal sum = 0;
            decimal total = 0;
            int count = 0;

            if (data != null)
            {
                total += (data.c3 + data.c8 + data.c13 + data.c16 + data.c24);
                count++;
            }

            if (data2 != null)
            {
                total += (data2.c3 + data2.c8 + data2.c13 + data2.c16 + data2.c24);
                count++;
            }

            if (data3 != null)
            {
                total += (data3.c3 + data3.c8 + data3.c13 + data3.c16 + data3.c24);
                count++;
            }

            if (count > 0)
                sum = total / count;

            string m;
            if (sum > 6)
            {
                m = "มีปัญหา";
            }
            else if (sum > 5)
            {
                m = "เสี่ยง";
            }
            else
            {
                m = "ปกติ";
            }

            string[] msg = { sum.ToString("0.##"), m };
            return msg;
        }
        ///2. ด้านพฤติกรรมเกเร
        public string[] gesdq1_2(sdq data)
        {

            int sum = data.c5 + data.c7 + data.c12 + data.c18 + data.c22;
            string m;
            if (sum > 5)
            {
                m = "มีปัญหา";
            }
            else if (sum > 3)
            {
                m = "เสี่ยง";
            }
            else
            {
                m = "ปกติ";
            }
            string[] msg = { sum.ToString(), m };
            return msg;
        }
        public string[] sumgesdq1_2(sdq data, sdq data2, sdq data3)
        {

            decimal sum =(((data.c5 + data.c7 + data.c12 + data.c18 + data.c22)+(data2.c5 + data2.c7 + data2.c12 + data2.c18 + data2.c22) + (data3.c5 + data3.c7 + data3.c12 + data3.c18 + data3.c22)) /3);
            string m;
            if (sum > 5)
            {
                m = "มีปัญหา";
            }
            else if (sum > 3)
            {
                m = "เสี่ยง";
            }
            else
            {
                m = "ปกติ";
            }
            string[] msg = { sum.ToString(), m };
            return msg;
        }
        /////3. ด้านพฤติกรรมไม่อยู่นิ่ง
        public string[] gesdq1_3(sdq data)
        {

            int sum = data.c2 + data.c10 + data.c15 + data.c21 + data.c25;
            string m;
            if (sum > 6)
            {
                m = "มีปัญหา";
            }
            else if (sum > 5)
            {
                m = "เสี่ยง";
            }
            else
            {
                m = "ปกติ";
            }
            string[] msg = { sum.ToString(), m };
            return msg;
        }
        public string[] sumgesdq1_3(sdq data, sdq data2, sdq data3)
        {

            decimal sum = (((data.c2 + data.c10 + data.c15 + data.c21 + data.c25)+ (data2.c2 + data2.c10 + data2.c15 + data2.c21 + data2.c25)+ (data3.c2 + data3.c10 + data3.c15 + data3.c21 + data3.c25)) /3);
            string m;
            if (sum > 6)
            {
                m = "มีปัญหา";
            }
            else if (sum > 5)
            {
                m = "เสี่ยง";
            }
            else
            {
                m = "ปกติ";
            }
            string[] msg = { sum.ToString(), m };
            return msg;
        }
        ///4. พฤติกรรมด้านความสัมพันธ์กับเพื่อน
        public string[] gesdq1_4(sdq data)
        {

            int sum = data.c6 + data.c11 + data.c14 + data.c19 + data.c23;
            string m;
            if (sum > 5)
            {
                m = "มีปัญหา";
            }
            else if (sum > 3)
            {
                m = "เสี่ยง";
            }
            else
            {
                m = "ปกติ";
            }
            string[] msg = { sum.ToString(), m };
            return msg;
        }
        public string[] sumgesdq1_4(sdq data, sdq data2, sdq data3)
        {

            decimal sum = (((data.c6 + data.c11 + data.c14 + data.c19 + data.c23)+ (data2.c6 + data2.c11 + data2.c14 + data2.c19 + data2.c23)+ (data3.c6 + data3.c11 + data3.c14 + data3.c19 + data3.c23)) /3);
            string m;
            if (sum > 5)
            {
                m = "มีปัญหา";
            }
            else if (sum > 3)
            {
                m = "เสี่ยง";
            }
            else
            {
                m = "ปกติ";
            }
            string[] msg = { sum.ToString(), m };
            return msg;
        }
        ///4. พฤติกรรมด้านความสัมพันธ์กับเพื่อน
        public string[] gesdq1_5(sdq data)
        {
            int sum = data.c1 + data.c4 + data.c9 + data.c17 + data.c20;
           
            string m;
            if (sum > 3)
            {
                m = "มีจุดแข็ง";
            }
            else
            {
                m = "ไม่มีจุดแข็ง";
            }
            string[] msg = { sum.ToString(), m };
            return msg;
        }
        public string[] sumgesdq1_5(sdq data, sdq data2, sdq data3)
        {

            decimal sum = (((data.c1 + data.c4 + data.c9 + data.c17 + data.c20) + (data2.c1 + data2.c4 + data2.c9 + data2.c17 + data2.c20) + (data3.c1 + data3.c4 + data3.c9 + data3.c17 + data3.c20)) / 3);
            string m;
            if (sum > 3)
            {
                m = "มีจุดแข็ง";
            }
            else
            {
                m = "ไม่มีจุดแข็ง";
            }
            string[] msg = { sum.ToString(), m };
            return msg;
        }
        //6-2. การประเมินด้านหลัง 
        public int gesdqd2(string data)
        {
            int sum =0;
            try
            {
                if (data == "")
                {
                    sum = 0;
                }
                else
                {
                    if (data == "มากที่สุด")
                    {
                        sum = 2;
                    }
                    else if (data == "ค่อนข้างมาก")
                    {
                        sum = 1;
                    }
                    else
                    {
                        sum = 0; ;
                    }
                }
            }
            catch
            {

            }
            
            return sum;
        }
        //6-3. การประเมินด้านหลัง 
        public int gesdqd3(sdq data)
        {
            //int sum = 0;
            int sum = gesdqd2(data.d2) + gesdqd2(data.d3) + gesdqd2(data.d4) + gesdqd2(data.d5) + gesdqd2(data.d6) + gesdqd2(data.d7);
           
            return sum;
        }
        //6-4. การประเมินด้านหลัง 
        public int gesdqd4(sdq data)
        {
            int sum = 0;
           
            if (data.d4 == "")
            {
                sum = 0;
            }
            else
            {
                if (data.d4 == "มากที่สุด")
                {
                    sum = 2;
                }
                else if (data.d4 == "ค่อนข้างมาก")
                {
                    sum = 1;
                }
                else
                {
                    sum = 0; ;
                }
            }
            
            return sum;
        }
        //6-5. การประเมินด้านหลัง 
        public int gesdqd5(sdq data)
        {
            int sum = 0;
           
            if (data.d5 == "")
            {
                sum = 0;
            }
            else
            {
                if (data.d5 == "มากที่สุด")
                {
                    sum = 2;
                }
                else if (data.d5 == "ค่อนข้างมาก")
                {
                    sum = 1;
                }
                else
                {
                    sum = 0; ;
                }
            }
           
            return sum;
        }
        //6-6. การประเมินด้านหลัง 
        public int gesdqd6(sdq data)
        {
            int sum = 0;
           
            if (data.d6 == "")
            {
                sum = 0;
            }
            else
            {
                if (data.d6 == "มากที่สุด")
                {
                    sum = 2;
                }
                else if (data.d6 == "ค่อนข้างมาก")
                {
                    sum = 1;
                }
                else
                {
                    sum = 0; ;
                }
            }
           
            return sum;
        }
        //6-7. การประเมินด้านหลัง 
        public int gesdqd7(sdq data)
        {
            int sum = 0;
           
            if (data.d7 == "")
            {
                sum = 0;
            }
            else
            {
                if (data.d7 == "มากที่สุด")
                {
                    sum = 2;
                }
                else if (data.d7 == "ค่อนข้างมาก")
                {
                    sum = 1;
                }
                else
                {
                    sum = 0; ;
                }
            }
           
            return sum;
        }
        public Boolean IDPerson(decimal input)
        {
            decimal id =Convert.ToDecimal( input.ToString().Substring(0,12));
            var a = false;
            decimal base1 = 100000000000l; //สร้างตัวแปร เพื่อสำหรับให้หารเพื่อเอาหลักที่ต้องการ
            int basenow; //สร้างตัวแปรเพื่อเก็บค่าประจำหลัก
            int sum = 0; //สร้างตัวแปรเริ่มตัวผลบวกให้เท่ากับ 0
            for (int i = 13; i > 1; i--)
            { //วนรอบตั้งแต่ 13 ลงมาจนถึง 2
                basenow = (int)Math.Floor(id / base1); //หาค่าประจำตำแหน่งนั้น ๆ
                id = id - basenow * base1; //ลดค่า id ลงทีละหลัก
                sum += basenow * i; //บวกค่า sum ไปเรื่อย ๆ ทีละหลัก
                base1 = base1 / 10; //ตัดค่าที่ใช้สำหรับการหาเลขแต่ละหลัก
            }
            int checkbit = (11 - (sum % 11)) % 10; //คำนวณค่า checkbit
            int c13 =Convert.ToInt16(input.ToString().Substring(12,1));
            if (checkbit == c13)
            {
                a = true;
            }
            return a;
        }
    }
}

