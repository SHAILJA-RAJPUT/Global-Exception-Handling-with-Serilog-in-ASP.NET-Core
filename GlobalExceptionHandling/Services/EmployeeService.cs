using GlobalExceptionHandling.Models;
using GlobalExceptionHandling.Services;

public class EmployeeService : IEmployeeService
{
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(
        ILogger<EmployeeService> logger)
    {
        _logger = logger;
    }

    public Employee GetEmployee(int id)
    {
        _logger.LogInformation(
            "Fetching employee with Id {EmployeeId}", id);

        if (id <= 0)
        {
            _logger.LogWarning(
                "Invalid Employee Id {EmployeeId}", id);

            throw new ArgumentException(
                "Employee Id must be greater than zero.");
        }

        if (id == 100)
        {
            _logger.LogError(
                "Database connection failed.");

            throw new Exception(
                "Database connection failed.");
        }

        _logger.LogInformation(
            "Employee found successfully.");

        return new Employee
        {
            Id = id,
            Name = "Shailja",
            Department = "IT"
        };
    }
}