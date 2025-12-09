using EmployeeManagement.Application.DTOs;

namespace EmployeeManagement.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, Guid currentUserId);
        Task<EmployeeDto> GetByIdAsync(Guid id);
        Task<IEnumerable<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeDto dto, Guid currentUserId);
        Task DeleteAsync(Guid id);
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
    }
}
