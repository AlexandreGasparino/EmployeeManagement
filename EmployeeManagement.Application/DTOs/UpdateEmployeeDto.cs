using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.DTOs
{
    public class UpdateEmployeeDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public DateTime? BirthDate { get; set; }
        public EmployeeRole? Role { get; set; }
        public Guid? ManagerId { get; set; }
        public List<CreatePhoneDto>? Phones { get; set; }
        public bool? IsActive { get; set; }
    }
}
