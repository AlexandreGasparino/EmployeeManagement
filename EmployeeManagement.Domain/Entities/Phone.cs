namespace EmployeeManagement.Domain.Entities
{
    public class Phone
    {
        public Guid Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Mobile, Home, Work
        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
    }
}
