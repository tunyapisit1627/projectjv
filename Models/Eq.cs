using System;
using DocumentFormat.OpenXml.Wordprocessing;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace projectjv.Models
{
	public class Eq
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
        ///ส่วนที่ 1
        ///
        [Display(Name = "1.เวลาโกรธไม่สบายใจ ฉันไม่รู้ว่าเกิดอะไรขึ้น")]
        [Required]
        public  int a1 { get; set; }
        [Display(Name = "2.ฉันบอกไม่ได้ว่าอะไรทำให้โกรธ")]
        public int a2 { get; set; }
        [Display(Name = "3.เมื่อถูกขัดใจ ฉันมักรู้หงุดหงิดจนควบคุมอารมณ์ไม่ได้")]
        public int a3 { get; set; }
        [Display(Name = "4.ฉันสามารถคอยเพื่อให้บรรลุเป้าหมายเล็กน้อย")]
        public int a4 { get; set; }
        [Display(Name = "5.ฉันมักมีปฏิกิริยาโต้ตอบรุนแรงต่อปัญหาเล็กน้อย")]
        public int a5 { get; set; }
        [Display(Name = "6.เมื่อถูกบังคับให้ทำในสิ่งที่ไม่ชอบ ฉันจะอธิบายเหตุผลจนผู้อื่นยอมรับได้")]
        public int a6 { get; set; }
        public int ?a1_6 { get; set; }
        ///ส่วนที่ 2
        ///
        [Display(Name = "7.ฉันสังเกตได้ เมื่อคนใกล้ชิดมีอารมณ์เปลี่ยนแปลง")]
        public int a7 { get; set; }
        [Display(Name = "8.ฉันไม่สนใจกับความทุกข์ของผู้อื่นที่ไม่รู้จัก")]
        public int a8 { get; set; }
        [Display(Name = "9.ฉันไม่ยอมรับในสิ่งที่ผู้อื่นทำต่างจากที่ฉันคิด")]
        public int a9 { get; set; }
        [Display(Name = "10.ฉันยอมรับได้ว่าผู้อื่นก็อาจมีเหตุผลที่จะไม่พอใจการกระทำของฉัน")]
        public int a10 { get; set; }
        [Display(Name = "11.ฉันรู้สึกว่าผู้อื่นชอบเรียกร้องความสนใจมากเกินไป")]
        public int a11 { get; set; }
        [Display(Name = "12.แม้จะมีภาระที่ต้องทำ ฉันก็ยินดีรับฟังทุกข์ของผู้อื่นที่ต้องการความช่วยเหลือ")]
        public int a12 { get; set; }
        public int ?a7_12 { get; set; }
        ///ส่วนที่ 3
        ///
        [Display(Name = "13.เป็นเรื่องธรรมดาที่จะเอาเปรียบผู้อื่นเมื่อมีโอกาส")]
        public int a13 { get; set; }
        [Display(Name = "14.ฉันเห็นคุณค่าในน้ำใจที่ผู้อื่นมีต่อฉัน")]
        public int a14 { get; set; }
        [Display(Name = "15.เมื่อทำผิด ฉันสามารถกล่าวคำ ขอโทษ ผู้อื่นได้")]
        public int a15 { get; set; }
        [Display(Name = "16.ฉันยอมรับข้อผิดพลาดของผู้อื่นได้ยาก")]
        public int a16 { get; set; }
        [Display(Name = "17.ถึงแม้จะต้องเสียประโยชน์ส่วนตัวไปบ้าง ฉันก็จะยินดีทำเพื่อส่วนรวม")]
        public int a17 { get; set; }
        [Display(Name = "18.ฉันรู้สึกลำบากใจในการทำสิ่งใดสิ่งหนึ่งเพื่อผู้อื่น")]
        public int a18 { get; set; }
        public int ?a13_18 { get; set; }
        ///ส่วนที่ 4
        ///
        [Display(Name = "19.ฉันไม่รู้ว่าฉันเก่งเรื่องอะไร")]
        public int a19 { get; set; }
        [Display(Name = "20.แม้จะเป็นงานยาก ฉันก็มั่นใจว่าสามารถทำได้")]
        public int a20 { get; set; }
        [Display(Name = "21.เมื่อทำสิ่งใดไม่สำเร็จ ฉันรู้สึกหมดกำลังใจ")]
        public int a21 { get; set; }
        [Display(Name = "22.ฉันรู้สึกมีคุณค่าเมื่อได้ทำสิ่งต่าง ๆ อย่างเต็มความสามารถ")]
        public int a22 { get; set; }
        [Display(Name = "23.เมื่อต้องเผชิญกับอุปสรรคและความผิดหวัง ฉันก็จะไม่ยอมแพ้")]
        public int a23 { get; set; }
        [Display(Name = "24.เมื่อเริ่มทำสิ่งใดสิ่งหนึ่ง ฉันมักทำต่อไปไม่สำเร็จ")]
        public int a24 { get; set; }
        public int ?a19_24 { get; set; }
        ///ส่วนที่ 5
        ///
        [Display(Name = "25.ฉันพยายามหาสาเหตุที่แท้จริงของปัญหาโดยไม่คิดเอาเองตามใจชอบ")]
        public int a25 { get; set; }
        [Display(Name = "26.บ่อยครั้งที่ฉันไม่รู้สึกว่าอะไรทำให้ฉันไม่มีความสุข")]
        public int a26 { get; set; }
        [Display(Name = "27.ฉันรู้สึกว่าการตัดสินใจแก้ปัญหาเป็นเรื่องยากสำหรับฉัน")]
        public int a27 { get; set; }
        [Display(Name = "28.เมื่อต้องทำอะไรหลายอย่างในเวลาเดียวกัน ฉันตัดสินใจได้ว่าจะทำอะไรก่อนหลัง")]
        public int a28 { get; set; }
        [Display(Name = "29.ฉันลำบากใจเมื่อต้องอยู่กับคนแปลกหน้าหรือคนที่ไม่คุ้นเคย")]
        public int a29 { get; set; }
        [Display(Name = "30.ฉันทนไม่ได้เมื่อต้องอยู่ในสังคมที่กฎระเบียบขัดกับความเคยชินของฉัน")]
        public int a30 { get; set; }
        public int ?a25_30 { get; set; }
        ///ส่วนที่ 6
        ///
        [Display(Name = "31.ฉันทำความรู้จักคนอื่นได้ง่าย")]
        public int a31 { get; set; }
        [Display(Name = "32.ฉันมีเพื่อนสนิทหลายคนที่คบกันมานาน")]
        public int a32 { get; set; }
        [Display(Name = "33.ฉันไม่กล้าบอกความต้องการของฉันให้ผู้อื่นรู้")]
        public int a33 { get; set; }
        [Display(Name = "34.ฉันทำในสิ่งที่ต้องการโดยไม่ทำให้ผู้อื่นเดือดร้อน")]
        public int a34 { get; set; }
        [Display(Name = "35.เป็นการยากสำหรับฉันที่จะโต้แย้งกับผู้อื่น แม้จะมีเหตุผลเพียงพอ")]
        public int a35 { get; set; }
        [Display(Name = "36.เมื่อไม่เห็นด้วยกับผู้อื่น ฉันสามารถอธิบายเหตุผลที่เขายอมรับได้")]
        public int a36 { get; set; }
        public int? a31_36 { get; set; }
        ///ส่วนที่ 7
        ///
        [Display(Name = "37.ฉันรู้สึกว่าด้อยกว่าผู้อื่น")]
        public int a37 { get; set; }
        [Display(Name = "38.ฉันทำหน้าที่ได้ดี ไม่ว่าจะอยู่ในบทบาทใด")]
        public int a38 { get; set; }
        [Display(Name = "39.ฉันสามารถทำงานที่ได้รับมอบหมายได้ดีที่สุด")]
        public int a39 { get; set; }
        [Display(Name = "40.ฉันไม่มั่นใจในการทำงานที่ยากลำบาก")]
        public int a40 { get; set; }
        public int ?a37_40 { get; set; }
        ///ส่วนที่ 8
        ///
        [Display(Name = "41.แม้สถานการณ์จะเลวร้าย ฉันก็มีความหวังว่าจะดีขึ้น")]
        public int a41 { get; set; }
        [Display(Name = "42.ทุกปัญหามักมีทางออกเสมอ")]
        public int a42 { get; set; }
        [Display(Name = "43.เมื่อมีเรื่องที่ทำให้เครียด ฉันมักปรับเปลี่ยนให้เป็นเรื่องผ่อนคลายหรือสนุกสนาน")]
        public int a43 { get; set; }
        [Display(Name = "44.ฉันสนุกสนานทุกครั้งกับกิจกรรมในวันสุดสัปดาห์และวันหยุดพักผ่อน")]
        public int a44 { get; set; }
        [Display(Name = "45.ฉันรู้สึกไม่พอใจที่ผู้อื่นได้รับสิ่งดี ๆ มากกว่าฉัน")]
        public int a45 { get; set; }
        [Display(Name = "46.ฉันพอใจกับสิ่งที่ฉันเป็นอยู่")]
        public int a46 { get; set; }
        public int ?a41_46 { get; set; }
        ///ส่วนที่ 9
        ///
        [Display(Name = "47.ฉันไม่รู้ว่าจะหาอะไรทำ เมื่อรู้สึกเบื่อ")]
        public int a47 { get; set; }
        [Display(Name = "48.เมื่อว่างเว้นจากภาระหน้าที่ ฉันจะทำในสิ่งที่ฉันชอบ")]
        public int a48 { get; set; }
        [Display(Name = "49.เมื่อรู้สึกไม่สบายใจ ฉันมีวิธีผ่อยคลายอารมณ์ได้")]
        public int a49 { get; set; }
        [Display(Name = "50.ฉันสามารถผ่อนคลายตนเองได้ แม้เหน็ดเหนื่อยจากภาระหน้าที่")]
        public int a50 { get; set; }
        [Display(Name = "51.ฉันไม่สามารถทำใจให้เป็นสุขได้จนกว่าจะได้ทุกสิ่งที่ต้องการ")]
        public int a51 { get; set; }
        [Display(Name = "52.ฉันมักทุกข์ร้อนเรื่องเล็ก ๆ น้อย ๆ ที่เกิดขึ้นเสมอ")]
        public int a52 { get; set; }
        public int ?a47_52 { get; set; }



        public string status { get; set; }

        public int u_code { get; set; }
        public int u_update { get; set; }
        public DateTime lastupdate { get; set; }
    }
}

