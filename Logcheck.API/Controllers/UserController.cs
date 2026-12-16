using Logcheck.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace Logcheck.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController:ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userservice)
        {
            _userService = userservice;
        }


        [HttpGet]
        [Route("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var userdata = _userService.GetUsers();

            List<UserDTOs> userdto = new List<UserDTOs>();
            foreach(var data in userdata)
            {
                var datas = new UserDTOs(){
                    Id = data.Id,
                    FirstName = data.FirstName
                };
                userdto.Add(datas);
            }
            return Ok(userdto);
        }
    }
}
