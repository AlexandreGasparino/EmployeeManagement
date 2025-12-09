using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Domain.Entities
{
    public class Employee
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DocNumber { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public EmployeeRole Role { get; set; }
        public Guid? ManagerId { get; set; }
        public Employee? Manager { get; set; }
        public ICollection<Phone> Phones { get; set; } = new List<Phone>();
        public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;

        public int GetAge()
        {
            var today = DateTime.Today;
            var age = today.Year - BirthDate.Year;
            if (BirthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        public bool IsMinor() => GetAge() < 18;
    }
}
