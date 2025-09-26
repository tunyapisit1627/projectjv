using System;
using projectjv.Models;
namespace projectjv.Service
{
	public interface AccountService
	{
		public Account Login(string username, string password);
	}
}

