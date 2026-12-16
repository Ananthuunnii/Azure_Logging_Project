using Logcheck.Application.Interfaces;
using Logcheck.Domains;
using Logcheck.Infrastructure;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Logcheck.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepositiories _userRepositiories;

        private readonly ILogger<UserService> _logger;
        public UserService(IUserRepositiories userRepositiories, ILogger<UserService> logger) 
        {
            _userRepositiories = userRepositiories;
            _logger = logger;
        }

        public List<User> GetUsers()
        {
            try
            {
                _logger.LogWarning("inside the try service methods it just hit now....");
                var data =  _userRepositiories.GetUsers();
                string details = JsonSerializer.Serialize(data);
                Console.WriteLine(details);
                return _userRepositiories.GetUsers();
            }
            catch(Exception ex)
            {
                _logger.LogError("inside the catch service methods it just hit now....");
                return null;  

            }
        }
    }
}
