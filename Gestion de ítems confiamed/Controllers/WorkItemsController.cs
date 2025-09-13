using Microsoft.AspNetCore.Mvc;
using Gestion_de_items_confiamed.Models;
using System.Collections.Generic;
using System;
using System.Linq;
using 

namespace Gestion_de_items_confiamed.Controllers
{
    // Define la clase User necesaria para la comunicación
    public class User
    {
        public string Username { get; set; }
        public int AssignedItemsCount { get; set; }
        public int HighRelevanceItemsCount { get; set; }
    }

    [ApiController]
    [Route("[controller]")]
    public class WorkItemsController : ControllerBase
    {
        private static List<WorkItem> _workItems = new List<WorkItem>();
        private static int _nextId = 1;

        // Ahora usamos la clase User en lugar de object
        private static List<User> _users = new List<User>
        {
            new User { Username = "usuario1", AssignedItemsCount = 0, HighRelevanceItemsCount = 0 },
            new User { Username = "usuario2", AssignedItemsCount = 0, HighRelevanceItemsCount = 0 }
        };

        [HttpPost]
        public IActionResult CreateWorkItem([FromBody] WorkItem newItem)
        {
            newItem.Id = _nextId++;
            newItem.CreationDate = DateTime.Now;
            newItem.Status = Status.Pending;

            DistributeWorkItem(newItem);

            _workItems.Add(newItem);
            return CreatedAtAction(nameof(Get), new { id = newItem.Id }, newItem);
        }

        private void DistributeWorkItem(WorkItem item)
        {
            var usersList = _users;

            // Regla 1: Si la fecha de entrega es urgente
            if ((item.DueDate - DateTime.Now).TotalDays < 3)
            {
                var userWithLeastItems = usersList.OrderBy(u => u.AssignedItemsCount).FirstOrDefault();
                item.AssignedTo = userWithLeastItems.Username;
                Console.WriteLine($"Item urgente asignado a {userWithLeastItems.Username}");
                return;
            }

            // Regla 2: Si el ítem es de alta relevancia
            if (item.Relevance == Relevance.High)
            {
                var availableUsers = usersList.Where(u => u.HighRelevanceItemsCount < 3).ToList();
                if (availableUsers.Any())
                {
                    var userWithLeastHighRelevance = availableUsers.OrderBy(u => u.HighRelevanceItemsCount).FirstOrDefault();
                    item.AssignedTo = userWithLeastHighRelevance.Username;
                    // En un escenario real, aquí se llamaría al otro microservicio para actualizar
                    // userWithLeastHighRelevance.HighRelevanceItemsCount++;
                    Console.WriteLine($"Item altamente relevante asignado a {userWithLeastHighRelevance.Username}");
                    return;
                }
            }

            // Regla 3: Para ítems de baja relevancia o si no hay usuarios disponibles para ítems de alta relevancia
            var userWithLeastItemsOverall = usersList.OrderBy(u => u.AssignedItemsCount).FirstOrDefault();
            item.AssignedTo = userWithLeastItemsOverall.Username;
            Console.WriteLine($"Ítem de baja relevancia o sin usuarios disponibles asignado a {userWithLeastItemsOverall.Username}");
        }

        [HttpGet("{id}")]
        public ActionResult<WorkItem> Get(int id)
        {
            var item = _workItems.FirstOrDefault(i => i.Id == id);
            if (item == null)
            {
                return NotFound();
            }
            return item;
        }

        [HttpGet]
        public IEnumerable<WorkItem> Get()
        {
            return _workItems.Where(i => i.Status == Status.Pending);
        }

        [HttpPut("{id}/complete")]
        public IActionResult CompleteWorkItem(int id)
        {
            var item = _workItems.FirstOrDefault(i => i.Id == id);
            if (item == null)
            {
                return NotFound();
            }

            item.Status = Status.Completed;
            return Ok();
        }
    }
}