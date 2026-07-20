using EmployeeAdministrationPortal.Data;
using EmployeeAdministrationPortal.Models;
using EmployeeAdministrationPortal.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAdministrationPortal.Controllers
{
    //localhost:xxxx/api/employees
    [Route("api/[controller]")] //this later on becomes api/employees because of the controller name
    [ApiController] //tells the framework that this is an API controller and not a MVC controller. It is designed to handle API requests and responses, and it provides features like automatic model validation, routing, and response formatting.
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet] //this attribute indicates that this method will handle HTTP GET requests. When a client sends a GET request to the specified route, this method will be invoked. It is an attribute that helps define the behavior of the API endpoint.
        public IActionResult GetAllEmployees()
        {
           var allEmployees =  dbContext.Employees.ToList(); //same as List<Employee> allEmployees = dbContext.Employees.ToList(); //this line of code retrieves all the records from the Employees table in the database and converts them into a list of Employee objects. The ToList() method is used to execute the query and return the results as a List<Employee>.
            return Ok(allEmployees);
        }

        [HttpGet]
        [Route("{id:guid}")] //this attribute specifies that this method will handle GET requests to the route api/employees/{id}, where {id} is a placeholder for the employee's unique identifier. When a client sends a GET request to this route with a specific id, this method will be invoked.
        public IActionResult GetEmployeeById(Guid id)
        {
           var employee = dbContext.Employees.Find(id);

           if (employee == null)
           {
               return NotFound(); //this returns a 404 Not Found response to the client, indicating that the requested resource (employee) was not found in the database.
           }

           return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)
        {
            var employeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary
            };

            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();

            return Ok(employeeEntity);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = dbContext.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }

            employee.Name = updateEmployeeDto.Name;
            employee.Email = updateEmployeeDto.Email;
            employee.Phone = updateEmployeeDto.Phone;
            employee.Salary = updateEmployeeDto.Salary;

            dbContext.SaveChanges();

            return Ok(employee);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var employee = dbContext.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }

            dbContext.Employees.Remove(employee);
            dbContext.SaveChanges();

            return Ok();
        }

    }
}
