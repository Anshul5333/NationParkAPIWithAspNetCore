using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nationalParkAPI.Models;
using nationalParkAPI.Repository.IRepository;

namespace nationalParkAPI.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        public AccountController(IUserRepository userRepository)
        {
           _userRepository = userRepository;       
        }
        [HttpPost("register")]
        public IActionResult Register([FromBody]User user)
        {
            if(ModelState.IsValid)
            {
                var isUniqueUser = _userRepository.IsUniqueUser(user.UserName);
                if(!isUniqueUser) return BadRequest("User is use....");
                var userInfo=_userRepository.Register(user.UserName , user.Password);
                if (userInfo == null) return NotFound();
                user = userInfo;

            }
            return Ok(user);
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] User user)
        {
            var userInDb=_userRepository.Authenticate(user.UserName,user.Password);
            if (userInDb == null) return BadRequest("Wrong user/pwd");
            return Ok(userInDb);
        }
    }
}
