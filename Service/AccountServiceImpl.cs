using System;
using projectjv.Models;

namespace projectjv.Service
{
    public class AccountServiceImpl : AccountService
    {
        private List<Account> accounts;
        private readonly DotnetCoreDbContext _context;
        public AccountServiceImpl(DotnetCoreDbContext context)
        {
            _context = context;
           // accounts = _context.Account.ToList();
        }
        public Account Login(string username, string password)
        {
            return accounts.SingleOrDefault(a => a.username == username && a.password == password);
        }
    }
}

