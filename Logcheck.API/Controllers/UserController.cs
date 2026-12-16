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

        private readonly ILogger<UserController> _logger;
        public UserController(IUserService userservice, ILogger<UserController> logger  )
        {
            _userService = userservice;
            _logger = logger;
        }


        [HttpGet]
        [Route("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var userdata = _userService.GetUsers();

            _logger.LogInformation("inside the GetALLUsers controller....");

            _logger.LogInformation("Trace ID: {TraceId}", HttpContext.TraceIdentifier);

            //User hit the GetAllUsers
            _logger.LogInformation("User hit the GetAllUsers");

            _logger.LogInformation("HTTP Method: {Method}", HttpContext.Request.Method);

            _logger.LogInformation("Scheme: {Scheme}", HttpContext.Request.Scheme);

            _logger.LogInformation("Protocol: {Protocol}", HttpContext.Request.Protocol);

            _logger.LogInformation("Host: {Host}", HttpContext.Request.Host);

            _logger.LogInformation("Path: {Path}", HttpContext.Request.Path);

            _logger.LogInformation("Client IP: {IP}", HttpContext.Connection.RemoteIpAddress);

            _logger.LogInformation("User Agent: {UserAgent}", HttpContext.Request.Headers.UserAgent.ToString());

            //_logger.LogInformation("User Name: {UserName}", HttpContext.User.Identity?.Name);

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
