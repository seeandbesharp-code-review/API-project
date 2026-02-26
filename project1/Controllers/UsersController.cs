using Dto;
using Microsoft.AspNetCore.Mvc;
using Model;
using Services;

namespace project1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserServices _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserServices userService, ILogger<UsersController> logger)
        {
            _logger = logger;
            _userService = userService;
        }

        [HttpGet]
        public async Task<IEnumerable<User>> Get()
        {
            return await _userService.GetUsers();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DtoUser_Name_Gmail>> Get(int id)
        {
            DtoUser_Name_Gmail user = await _userService.GetUserById(id);
            if (user != null)
            {
                return Ok(user);
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<DtoUser_Id_Name>> Post([FromBody] DtoUser_Name_Password_Gmail user)
        {
            DtoUser_Id_Name result = await _userService.AddNewUser(user);
            if (result != null)
            {
                return CreatedAtAction(nameof(Get), new { id = result.UserId }, result);
            }
            return BadRequest();
        }

        [HttpPost("Login")]
        public async Task<ActionResult<DtoUser_Id_Name>> Login([FromBody] DtoUser_Gmail_Password user)
        {
            DtoUser_Id_Name result = await _userService.Login(user);
            if (result != null)
            {
                _logger.LogInformation($"login attempted with user name,{user.Gmail} and password {user.Password}");
                return Ok(result);
            }
            return NotFound();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DtoUser_Id_Name>> Put(int id, [FromBody] DtoUser_Name_Password_Gmail value)
        {
            DtoUser_Id_Name result = await _userService.update(id, value);
            if (result != null)
            {
                return Ok(result);
            }
            return NoContent();
        }
    }
}
            {
                return CreatedAtAction(nameof(Get), new { id = res.UserId }, res);
            }
            else
                return BadRequest();  
        }

        // DELETE api/<users>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
