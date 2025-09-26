using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace projectjv.Models
{
	public class HBuy
	{

        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int b_id { get; set; }
        public string s_code { get; set; }
        public string date_buy { get; set; }
        public DateTime datebuy { get; set; }
        public string s_year { get; set; }
        public int team { get; set; }
        public string ?name { get; set; }
        public decimal ?h_tax { get; set; }
        public decimal ?HBuycol { get; set; }
        public decimal ?h_Subtotal { get; set; }
        public decimal ?h_Total { get; set; }


        public string ?cook { get; set; }
        public string ?u_name { get; set; }
        public string ?status { get; set; }
        public DateTime lastupdate { get; set; }


        public HBuy()
        {
            lastupdate = DateTime.Now;
        }
    }
    public class showBuy
    {
        public List<HBuy> HBuys { get; set; }
        public List<DBuy> DBuys { get; set; }
    }
    public class showcouse
    {
        public List<course> courses { get; set; }
        public List<Dcourse> dcourses { get; set; }
    }
}

