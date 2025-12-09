using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.DTOs
{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "Nome é obrigatório")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sobrenome é obrigatório")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Documento é obrigatório")]
        public string DocNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Data de nascimento é obrigatória")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Senha é obrigatória")]
        [MinLength(6, ErrorMessage = "Senha deve ter no mínimo 6 caracteres")]
        public string Password { get; set; } = string.Empty;

        [Required]
        public EmployeeRole Role { get; set; }

        public Guid? ManagerId { get; set; }

        [MinLength(1, ErrorMessage = "Pelo menos um telefone é obrigatório")]
        public List<CreatePhoneDto> Phones { get; set; } = new();
    }

    public class CreatePhoneDto
    {
        [Required]
        public string Number { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; } = string.Empty;
    }
}
