using EmployeeAdministrationPortal.Models.Entities;

namespace EmployeeAdministrationPortal.Repositories
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAllEmployees();

        Employee? GetEmployeeById(Guid id);

        Employee AddEmployee(Employee employee);

        Employee? UpdateEmployee(Guid id, Employee employee);

        bool DeleteEmployee(Guid id);

        bool EmailExists(Guid id, string email);

        bool PhoneExists(Guid id, string? phone);

        bool EmailExists(string email);

        bool PhoneExists(string? phone);
    }


}

