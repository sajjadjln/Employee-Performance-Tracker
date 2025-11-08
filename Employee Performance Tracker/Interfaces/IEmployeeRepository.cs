using Employee_Performance_Tracker.Model;

namespace Employee_Performance_Tracker.Interfaces;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllEmployeesAsync();
    Task<int> AddEmployeeAsync(Employee employee);
}
