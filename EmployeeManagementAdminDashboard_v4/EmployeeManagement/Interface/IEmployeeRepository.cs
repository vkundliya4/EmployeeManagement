using EmployeeManagement.Models;

namespace EmployeeManagement.Interface
{
    public interface IEmployeeRepository
    {
        // IEnumerable<Employee> GetAll(int pageNumber, int pageSize, string? search);
        LoginRequest? GetLoginDetails(string username, string password);
        (IEnumerable<Employee>, int) GetAllEmployees(int pageNumber, int pageSize, string? search);
        Employee GetEmpById(int id);
        void AddEmployee(Employee employee);
        void UpdateEmployee(Employee employee);
        
    }
        
}
