using EmployeeManagement.Api.Model;

namespace EmployeeManagement.Api.Repositories
{
    public interface IEmployeeRepository
    {
        Task<(IEnumerable<Employee> Items, int TotalCount)> GetEmployeesAsync(
            string? search, int page, int pageSize);

        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(Employee employee);
        Task<bool> EmailExistsAsync(string email, int? ignoreId = null);
    }
}
