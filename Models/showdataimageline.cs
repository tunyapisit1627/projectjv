using System;
namespace projectjv.Models
{
	public class showdataimageline
	{
        public string date { get; set; }
        public string totol { get; set; }
		public string ma { get; set; }
        public string la { get; set; }
        public string say { get; set; }
        public string kad { get; set; }
	}
    public class showdatastu
    {
        public string s_code { get; set; }
        public string name { get; set; }
        public string classroom { get; set; }
    }
    public class showlevelcheck
    {
        public string name { get; set; }
        public string unit { get; set; }
        public string totol { get; set; }
        public string ma { get; set; }
        public string la { get; set; }
        public string say { get; set; }
        public string kad { get; set; }
    }
    public class showgrad
    {
        public string totol { get; set; }
        public string sum { get; set; }
        public string grade { get; set; }
        public int unit { get; set; }
        public int unitgrade { get; set; }
    }
}

