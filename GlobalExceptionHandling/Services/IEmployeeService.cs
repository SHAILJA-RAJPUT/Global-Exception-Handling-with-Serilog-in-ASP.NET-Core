using GlobalExceptionHandling.Models;

namespace GlobalExceptionHandling.Services
{
    public interface IEmployeeService
    {
        Employee GetEmployee(int id);
    }
}
