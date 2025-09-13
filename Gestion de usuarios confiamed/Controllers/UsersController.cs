using Microsoft.AspNetCore.Mvc;
using Gestion_de_usuarios_confiamed.Models;
using System.Collections.Generic;
using System.Linq;

namespace Gestion_de_usuarios_confiamed.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        // Simulamos una base de datos en memoria para este ejemplo
        private static List<User> _users = new List<User>
        {
            new User { Username = "usuario1", AssignedItemsCount = 0, PendingItemsCount = 0, HighRelevanceItemsCount = 0 },
            new User { Username = "usuario2", AssignedItemsCount = 0, PendingItemsCount = 0, HighRelevanceItemsCount = 0 }
        };

        [HttpGet]
        public IEnumerable<User> Get()
        {
            return _users;
        }

        [HttpGet("{username}")]
        public ActionResult<User> Get(string username)
        {
            var user = _users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                return NotFound();
            }
            return user;
        }

        [HttpPost("{username}/assign-item")]
        public IActionResult AssignItem(string username)
        {
            var user = _users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                return NotFound();
            }
            user.AssignedItemsCount++;
            return Ok();
        }
    }
}