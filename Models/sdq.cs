using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace projectjv.Models
{
    public class sdq
    {
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        [Display(Name = "รหัสนักเรียน")]
        public string s_code { get; set; }
        public string ss_code { get; set; }
        [Display(Name = "ปีการศึกษา")]
        public string year { get; set; }
        [Display(Name = "เทอม")]
        public int? term { get; set; }
        [Display(Name = "ชั้นมัธยมศึกษาปีที่")]
        public string s_floor { get; set; }
        [Display(Name = "ห้อง")]
        public int room_id { get; set; }
        [Display(Name = "คำนำหน้าชื่อ")]
        public string titleId { get; set; }
        [Display(Name = "ชื่อ")]
        public string s_fname { get; set; }
        [Display(Name = "นามสกุล")]
        public string s_lname { get; set; }
        public string type { get; set; }
        ///ส่วนที่ 1
        ///
        [Display(Name = "1.ฉันพยายามทำดีต่อผู้อื่น ฉันใส่ใจความรู้สึกคนอื่น")]
        public int c1 { get; set; }
        [Display(Name = "2.ฉันอยู่ไม่สุข ฉันไม่สามารถอยู่นิ่งได้นาน")]
        public int c2 { get; set; }
        [Display(Name = "3.ฉันปวดศีรษะ ปวดท้อง หรือคลื่นไส้บ่อยๆ")]
        public int c3 { get; set; }
        [Display(Name = "4.โดยปกติแล้วฉันแบ่งปันกับผู้อื่น(อาหาร ปากกา เกมส์ ฯลฯ)")]
        public int c4 { get; set; }
        [Display(Name = "5.ฉันโกรธรุนแรงและมักควบคุมอารมณ์ไม่ได้")]
        public int c5 { get; set; }
        [Display(Name = "6.ฉันมักอยู่กับตัวเอง และมักเล่นคนเดียวหรืออยู่ตามลำพัง")]
        public int c6 { get; set; }
        [Display(Name = "7.โดยปกติแล้วฉันทำตามที่คนอื่นบอก")]
        public int c7 { get; set; }
        [Display(Name = "8.ฉันกังวลมาก")]
        public int c8 { get; set; }
        [Display(Name = "9.ฉันช่วยเหลือถ้ามีใครบาดเจ็บ ไม่สบายใจหรือเจ็บป่วย")]
        public int c9 { get; set; }
        [Display(Name = "10.ฉันหยุกหยิก หรือดิ้นไปดิ้นมาตลอดเวลา")]
        public int c10 { get; set; }
        [Display(Name = "11.ฉันมีเพื่อนสนิทอย่างน้อยหนึ่งคน")]
        public int c11 { get; set; }
        [Display(Name = "12.ฉันมีเรื่องทะเลาะบ่อยๆ ฉันบังคับให้ผู้อื่นทำตามที่ฉันต้องการได้")]
        public int c12 { get; set; }
        [Display(Name = "13.ฉันมักไม่มีความสุข เศร้าหรือร้องไห้บ่อยๆ")]
        public int c13 { get; set; }
        [Display(Name = "14.คนอื่นในวัยเดียวกับฉันมักชอบฉัน")]
        public int c14 { get; set; }
        [Display(Name = "15.ฉันวอกแวกง่ายไม่มีสมาธิ ฉันมีความลำบากที่จะใช้สมาธิ")]
        public int c15 { get; set; }
        [Display(Name = "16.ฉันวิตกกังวลเมื่ออยู่ในสถานการณ์ใหม่ๆ ฉันเสียความมั่นใจง่าย")]
        public int c16 { get; set; }
        [Display(Name = "17.ฉันใจดีกับเด็กที่อายุน้อยกว่า")]
        public int c17 { get; set; }
        [Display(Name = "18.ฉันถูกกล่าวหาว่า พูดปดหรือขี้โกงบ่อยๆ")]
        public int c18 { get; set; }
        [Display(Name = "19.เด็กคนอื่นๆ แกล้งหรือรังแกฉัน")]
        public int c19 { get; set; }
        [Display(Name = "20.ฉันมักอาสาช่วยเหลือผู้อื่น (พ่อ แม่ ครู เด็กอื่น)")]
        public int c20 { get; set; }
        [Display(Name = "21.ฉันคิดก่อนทำ")]
        public int c21 { get; set; }
        [Display(Name = "22.ฉันเอาของที่ไม่ใช่ของฉันออกไปจากบ้าน โรงเรียน หรือ ที่อื่น")]
        public int c22 { get; set; }
        [Display(Name = "23.ฉันเข้ากับผู้ใหญ่ได้ดีกว่าเข้ากับเด็กวัยเดียวกัน")]
        public int c23 { get; set; }
        [Display(Name = "24.ฉันมีความกลัวหลายเรื่อง ฉันหวาดกลัวง่าย")]
        public int c24 { get; set; }
        [Display(Name = "25.ฉันทำงานที่ทำอยู่ได้เสร็จ ฉันมีสมาธิดี")]
        public int c25 { get; set; }


        /// <summary>
        /// ส่วนที่ 2
        /// </summary>
        [Display(Name = "โดยรวมคุณคิดว่าตัวเองมีปัญหาในด้านอารมณ์ ด้านสมาธิ ด้านพฤติกรรมหรือความสามารถเข้ากับผู้อื่น ด้านใดด้านหนึ่งหรือไม่")]
        public string ?d { get; set; }
        [Display(Name = "1.ปัญหาที่มีเกิดขึ้นมานานเท่าไหร่แล้ว")]
        public string ?d1 { get; set; }
        [Display(Name = "2.คุณรู้สึกหงุดหงิดหรือไม่สบายใจกับปัญหาที่มีหรือไม่")]
        public string ?d2 { get; set; }
        [Display(Name = "3.ปัญหาที่มี รบกวนชีวิตประจำวันของคุณ ต่อ ความเป็นอยู่ที่บ้านหรือไม่")]
        public string ?d3 { get; set; }
        [Display(Name = "4.ปัญหาที่มี รบกวนชีวิตประจำวันของคุณ ต่อ การคบเพื่อน หรือไม่")]
        public string ?d4 { get; set; }
        [Display(Name = "5.ปัญหาที่มี รบกวนชีวิตประจำวันของคุณ ต่อ การเรียนในห้อง หรือไม่")]
        public string ?d5 { get; set; }
        [Display(Name = "6.ปัญหาที่มี รบกวนชีวิตประจำวันของคุณ ต่อ กิจกรรมยามว่าง หรือไม่")]
        public string ?d6 { get; set; }
        [Display(Name = "7.ปัญหาที่มี ทำให้คนรอบข้างเกิดความยุ่งยากหรือไม่ (ครอบครัว เพื่อน ครู ฯลฯ)")]
        public string ?d7 { get; set; }

        public int u_id { get; set; }
        public  string status { get; set; }
        public DateTime lastupdate { get; set; }
    }
}

