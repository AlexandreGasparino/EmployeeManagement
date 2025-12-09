using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Services;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeeManagement.Tests
{
    public class EmployeeServiceTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepositoryMock = new();
        private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
        private readonly Mock<IJwtTokenGenerator> _jwtTokenGeneratorMock = new();
        private readonly Mock<ILogger<EmployeeService>> _loggerMock = new();

        private EmployeeService CreateService()
        {
            return new EmployeeService(
                _employeeRepositoryMock.Object,
                _passwordHasherMock.Object,
                _jwtTokenGeneratorMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task CreateAsync_Should_Throw_When_Minor()
        {
            // Arrange
            var service = CreateService();

            var dto = new CreateEmployeeDto
            {
                FirstName = "João",
                LastName = "Silva",
                Email = "joao@example.com",
                DocNumber = "12345678900",
                BirthDate = DateTime.Today.AddYears(-17),
                Password = "Senha@123",
                Role = EmployeeRole.Employee,
                Phones = new List<CreatePhoneDto>
            {
                new CreatePhoneDto { Number = "11999999999", Type = "Mobile" }
            }
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(dto, Guid.NewGuid()));
        }
    }
}