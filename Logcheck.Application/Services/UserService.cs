using Logcheck.Application.Interfaces;
using Logcheck.Domains;
using Logcheck.Infrastructure;

namespace Logcheck.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepositiories _userRepositiories;
        public UserService(IUserRepositiories userRepositiories) 
        {
            _userRepositiories = userRepositiories;
        }

        public List<User> GetUsers()
        {
            return _userRepositiories.GetUsers();    
        }
    }
}
