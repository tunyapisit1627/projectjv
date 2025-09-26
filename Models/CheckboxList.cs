using System;
namespace projectjv.Models
{
	public class CheckboxList
	{
        public List<CheckboxList_model> Checkboxs { get; set; }
    }
    public class CheckboxList_model
    {
        public string Text { get; set; }

        public int Value { get; set; }

        public Boolean Selected { get; set; }

    }
}

