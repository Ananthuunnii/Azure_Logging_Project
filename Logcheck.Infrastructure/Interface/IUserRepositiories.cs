using System;
using System.Collections.Generic;
using System.Text;
using Logcheck.Domains;
namespace Logcheck.Infrastructure
{
    public  interface IUserRepositiories
    {
        public List<User> GetUsers();
    }
}
