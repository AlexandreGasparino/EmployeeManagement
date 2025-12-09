using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Infrastructure.Interfaces
{
    public interface IEmployeeRepository
    {
        Task AddAsync(Employee employee);
        Task<Employee?> GetByIdAsync(Guid id);
        Task<Employee?> GetByEmailAsync(string email);
        Task<IEnumerable<Employee>> GetAllAsync();
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsByDocNumberAsync(string docNumber);
    }
}
