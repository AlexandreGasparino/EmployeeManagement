using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.DTOs
{
    public class EmployeeDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DocNumber { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public EmployeeRole Role { get; set; }
        public Guid? ManagerId { get; set; }
        public string? ManagerName { get; set; }
        public List<PhoneDto> Phones { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }

    public class PhoneDto
    {
        public Guid Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }
}
