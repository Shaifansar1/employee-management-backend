using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<Employee>, int)> GetEmployeesAsync(
            string? search, int page, int pageSize)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(e =>
                    e.Name.Contains(search) || e.Email.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public Task<Employee?> GetByIdAsync(int id) =>
            _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

        public async Task<Employee> AddAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Entry(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Employee employee)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }

        public Task<bool> EmailExistsAsync(string email, int? ignoreId = null)
        {
            var query = _context.Employees.AsQueryable()
                .Where(e => e.Email == email);

            if (ignoreId.HasValue)
                query = query.Where(e => e.Id != ignoreId.Value);

            return query.AnyAsync();
        }
    }
}
