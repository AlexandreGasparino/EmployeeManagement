using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Infrastructure.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(Employee employee);
    }
}
