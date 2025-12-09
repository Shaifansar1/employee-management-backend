using EmployeeManagement.Api.Model;
using EmployeeManagement.Api.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repository;

        public EmployeesController(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        // GET /api/employees?search=&page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult> GetEmployees(
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and pageSize must be positive.");

            var (items, totalCount) = await _repository.GetEmployeesAsync(search, page, pageSize);

            var response = new
            {
                data = items,
                page,
                pageSize,
                totalCount
            };

            return Ok(response);
        }

        // GET /api/employees/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        // POST /api/employees
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _repository.EmailExistsAsync(employee.Email))
                return Conflict(new { message = "Email already exists." });

            var created = await _repository.AddAsync(employee);

            return CreatedAtAction(nameof(GetEmployee), new { id = created.Id }, created);
        }

        // PUT /api/employees/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id)
                return BadRequest("Id in URL and body must match.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            if (await _repository.EmailExistsAsync(employee.Email, ignoreId: id))
                return Conflict(new { message = "Email already exists." });

            existing.Name = employee.Name;
            existing.Email = employee.Email;
            existing.Department = employee.Department;
            existing.Salary = employee.Salary;

            await _repository.UpdateAsync(existing);

            return NoContent();
        }

        // DELETE /api/employees/{id}
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteEmployee(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _repository.DeleteAsync(existing);
            return NoContent();
        }
    }
}
