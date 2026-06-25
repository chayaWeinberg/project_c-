using GatherUp.API.Models;
using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using Microsoft.AspNetCore.Mvc;

namespace GatherUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }

        [HttpPost]
        public IActionResult Create([FromBody] PersonRequest request)
        {
            var person = new Person
            {
                Name = request.Name,
                Email = request.Email,
                Password = request.Password,
                Role = string.IsNullOrWhiteSpace(request.Role) ? "Participant" : request.Role
            };

            _personService.AddPerson(person);
            return Ok(new { id = person.Id, name = person.Name, email = person.Email, role = person.Role });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] PersonRequest request)
        {
            var existing = _personService.GetById(id);
            if (existing == null)
                return NotFound();

            existing.Name = request.Name;
            existing.Email = request.Email;
            if (!string.IsNullOrWhiteSpace(request.Password))
                existing.Password = request.Password;
            existing.Role = string.IsNullOrWhiteSpace(request.Role) ? existing.Role : request.Role;

            _personService.UpdatePerson(existing);
            return Ok(existing);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var person = _personService.GetById(id);
            if (person == null)
                return NotFound();
            return Ok(new { id = person.Id, name = person.Name, email = person.Email, role = person.Role });
        }
    }
}
