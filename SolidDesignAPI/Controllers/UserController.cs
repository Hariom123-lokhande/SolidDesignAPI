using Microsoft.AspNetCore.Mvc;
using SolidDesignAPI.Services;
using SolidDesignAPI.Models;

namespace SolidDesignAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;

            // Event subscribe
            if (_service is UserService svc)
            {
                svc.OnUserCreated += PrintMessage;
                svc.OnUserCreated += SendNotification; // 🔥 NEW
            }
        }

        [NonAction]
        public void PrintMessage(string message)
        {
            Console.WriteLine($"[LOG]: {message}");
        }

        [NonAction] //
        public void SendNotification(string message)
        {
            Console.WriteLine($"[NOTIFICATION]: {message}");
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetUsers());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_service.GetUser(id));
        }

        [HttpPost]
        public IActionResult Post(User user)
        {
            _service.AddUser(user);
            return Ok("User Added Successfully");
        }
    }
}