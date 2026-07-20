using EmployeeAdministrationPortal.Data;
using EmployeeAdministrationPortal.Models.Entities;

namespace EmployeeAdministrationPortal.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeeRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Employee> GetAllEmployees()
        {
            return dbContext.Employees.ToList();
        }

        public Employee? GetEmployeeById(Guid id)
        {
            return dbContext.Employees.Find(id);
        }

        public Employee AddEmployee(Employee employee)
        {
            dbContext.Employees.Add(employee);
            dbContext.SaveChanges();

            return employee;
        }

        public Employee? UpdateEmployee(Guid id, Employee updatedEmployee)
        {
            var employee = dbContext.Employees.Find(id);

            if (employee == null)
                return null;

            employee.Name = updatedEmployee.Name;
            employee.Email = updatedEmployee.Email;
            employee.Phone = updatedEmployee.Phone;
            employee.Salary = updatedEmployee.Salary;

            dbContext.SaveChanges();

            return employee;
        }

        public bool DeleteEmployee(Guid id)
        {
            var employee = dbContext.Employees.Find(id);

            if (employee == null)
                return false;

            dbContext.Employees.Remove(employee);
            dbContext.SaveChanges();

            return true;
        }

        public bool EmailExists(Guid id, string email)
        {
            return dbContext.Employees.Any(x =>
                x.Email == email &&
                x.Id != id);
        }

        public bool PhoneExists(Guid id, string? phone)
        {
            if (phone == null)
                return false;

            return dbContext.Employees.Any(x =>
                x.Phone == phone &&
                x.Id != id);
        }

        public bool EmailExists(string email)
        {
            return  dbContext.Employees.Any(x => x.Email == email);
        }

        public bool PhoneExists(string? phone)
        {
            return dbContext.Employees.Any(x => x.Phone == phone);
        }

    }
}
