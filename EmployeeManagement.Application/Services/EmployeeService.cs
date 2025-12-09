using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(
            IEmployeeRepository repository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator,
            ILogger<EmployeeService> logger)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
            _logger = logger;
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, Guid currentUserId)
        {
            _logger.LogInformation("Criando novo funcionário: {Email}", dto.Email);

            // Validar idade
            var birthDate = dto.BirthDate;
            var age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 18)
            {
                _logger.LogWarning("Tentativa de criar funcionário menor de idade");
                throw new InvalidOperationException("Não é permitido cadastrar menores de idade");
            }

            // Validar documento único
            if (await _repository.ExistsByDocNumberAsync(dto.DocNumber))
            {
                _logger.LogWarning("Documento já cadastrado: {DocNumber}", dto.DocNumber);
                throw new InvalidOperationException("Documento já cadastrado");
            }

            // Validar permissões
            var currentUser = await _repository.GetByIdAsync(currentUserId);
            if (currentUser != null && dto.Role > currentUser.Role)
            {
                _logger.LogWarning("Usuário {UserId} tentou criar funcionário com permissão superior", currentUserId);
                throw new UnauthorizedAccessException("Você não pode criar um usuário com permissões superiores às suas");
            }

            // Validar manager
            if (dto.ManagerId.HasValue)
            {
                var manager = await _repository.GetByIdAsync(dto.ManagerId.Value);
                if (manager == null)
                {
                    throw new InvalidOperationException("Manager não encontrado");
                }
            }

            var employee = new Employee
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                DocNumber = dto.DocNumber,
                BirthDate = DateTime.SpecifyKind(dto.BirthDate, DateTimeKind.Utc),
                PasswordHash = _passwordHasher.HashPassword(dto.Password),
                Role = dto.Role,
                ManagerId = dto.ManagerId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Phones = dto.Phones.Select(p => new Phone
                {
                    Id = Guid.NewGuid(),
                    Number = p.Number,
                    Type = p.Type
                }).ToList()
            };

            await _repository.AddAsync(employee);
            _logger.LogInformation("Funcionário criado com sucesso: {EmployeeId}", employee.Id);

            return MapToDto(employee);
        }

        public async Task<EmployeeDto> GetByIdAsync(Guid id)
        {
            var employee = await _repository.GetByIdAsync(id);
            if (employee == null)
            {
                throw new KeyNotFoundException("Funcionário não encontrado");
            }
            return MapToDto(employee);
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
        {
            var employees = await _repository.GetAllAsync();
            return employees.Select(MapToDto);
        }

        public async Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeDto dto, Guid currentUserId)
        {
            _logger.LogInformation("Atualizando funcionário: {EmployeeId}", id);

            var employee = await _repository.GetByIdAsync(id);
            if (employee == null)
            {
                throw new KeyNotFoundException("Funcionário não encontrado");
            }

            var currentUser = await _repository.GetByIdAsync(currentUserId);

            // Validar permissões para mudança de role
            if (dto.Role.HasValue && dto.Role.Value != employee.Role)
            {
                if (currentUser != null && dto.Role.Value > currentUser.Role)
                {
                    throw new UnauthorizedAccessException("Você não pode atribuir permissões superiores às suas");
                }
            }

            if (dto.FirstName != null) employee.FirstName = dto.FirstName;
            if (dto.LastName != null) employee.LastName = dto.LastName;
            if (dto.Email != null) employee.Email = dto.Email;
            if (dto.BirthDate.HasValue) employee.BirthDate = dto.BirthDate.Value;
            if (dto.Role.HasValue) employee.Role = dto.Role.Value;
            if (dto.ManagerId.HasValue) employee.ManagerId = dto.ManagerId.Value;
            if (dto.IsActive.HasValue) employee.IsActive = dto.IsActive.Value;

            if (dto.Phones != null)
            {
                employee.Phones.Clear();
                employee.Phones = dto.Phones.Select(p => new Phone
                {
                    Id = Guid.NewGuid(),
                    Number = p.Number,
                    Type = p.Type,
                    EmployeeId = employee.Id
                }).ToList();
            }

            employee.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(employee);

            _logger.LogInformation("Funcionário atualizado: {EmployeeId}", id);
            return MapToDto(employee);
        }

        public async Task DeleteAsync(Guid id)
        {
            _logger.LogInformation("Deletando funcionário: {EmployeeId}", id);
            await _repository.DeleteAsync(id);
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var employee = await _repository.GetByEmailAsync(dto.Email);
            if (employee == null || !_passwordHasher.VerifyPassword(dto.Password, employee.PasswordHash))
            {
                _logger.LogWarning("Login falhou para: {Email}", dto.Email);
                throw new UnauthorizedAccessException("Email ou senha inválidos");
            }

            if (!employee.IsActive)
            {
                throw new UnauthorizedAccessException("Usuário inativo");
            }

            var token = _jwtTokenGenerator.GenerateToken(employee);

            _logger.LogInformation("Login bem-sucedido: {Email}", dto.Email);

            return new LoginResponseDto
            {
                Token = token,
                Employee = MapToDto(employee)
            };
        }

        private EmployeeDto MapToDto(Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                DocNumber = employee.DocNumber,
                BirthDate = DateTime.SpecifyKind(employee.BirthDate, DateTimeKind.Utc),
                Role = employee.Role,
                ManagerId = employee.ManagerId,
                ManagerName = employee.Manager != null ? $"{employee.Manager.FirstName} {employee.Manager.LastName}" : null,
                Phones = employee.Phones.Select(p => new PhoneDto
                {
                    Id = p.Id,
                    Number = p.Number,
                    Type = p.Type
                }).ToList(),
                CreatedAt = employee.CreatedAt,
                IsActive = employee.IsActive
            };
        }
    }
}
