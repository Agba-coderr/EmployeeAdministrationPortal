using EmployeeAdministrationPortal.Data;
using EmployeeAdministrationPortal.Models;
using EmployeeAdministrationPortal.Models.Entities;
using EmployeeAdministrationPortal.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAdministrationPortal.Controllers
{
    //localhost:xxxx/api/employees
    [Route("api/[controller]")] //this later on becomes api/employees because of the controller name
    [ApiController] //tells the framework that this is an API controller and not a MVC controller. It is designed to handle API requests and responses, and it provides features like automatic model validation, routing, and response formatting.
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository employeeRepository;

        public EmployeesController(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        [HttpGet] //this attribute indicates that this method will handle HTTP GET requests. When a client sends a GET request to the specified route, this method will be invoked. It is an attribute that helps define the behavior of the API endpoint.
        public IActionResult GetAllEmployees()
        { 
            var employees = employeeRepository.GetAllEmployees();

            return Ok(employees);
        }

        [HttpGet]
        [Route("{id:guid}")] //this attribute specifies that this method will handle GET requests to the route api/employees/{id}, where {id} is a placeholder for the employee's unique identifier. When a client sends a GET request to this route with a specific id, this method will be invoked.
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = employeeRepository.GetEmployeeById(id);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)
        {
            if (employeeRepository.EmailExists(addEmployeeDto.Email))
            {
                return BadRequest("Email already exists");
            }

            if (employeeRepository.PhoneExists(addEmployeeDto.Phone))
            {
                return BadRequest("Phone number already exists");
            }

            var employeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary
            };

            var employee = employeeRepository.AddEmployee(employeeEntity);

            return Ok(employee);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            if (employeeRepository.EmailExists(id, updateEmployeeDto.Email))
            {
                return BadRequest("Email already exists");
            }

            if (employeeRepository.PhoneExists(id, updateEmployeeDto.Phone))
            {
                return BadRequest("Phone number already exists");
            }

            var employeeEntity = new Employee
            {
                Name = updateEmployeeDto.Name,
                Email = updateEmployeeDto.Email,
                Phone = updateEmployeeDto.Phone,
                Salary = updateEmployeeDto.Salary
            };

            var employee = employeeRepository.UpdateEmployee(id, employeeEntity);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var deleted = employeeRepository.DeleteEmployee(id);

            if (!deleted)
            {
                return NotFound("Employee not found");
            }

            return Ok();
        }

    }
}
