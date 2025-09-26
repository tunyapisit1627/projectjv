using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace projectjv.Models
{
	public enum MyEnum
	{
		[Display(Name = "มา")]
		a1,
		[Display(Name = "ขาด")]
		b1
		,
		[Display(Name = "ลา")]
		c1,
		[Display(Name = "มาสาย")]
		d1,
		[Display(Name = "หนี")]
		e1
	}
}

