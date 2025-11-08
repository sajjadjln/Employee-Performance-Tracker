using Employee_Performance_Tracker.Interfaces;
using Employee_Performance_Tracker.Model;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Performance_Tracker.Controller;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController(IEmployeeRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await repository.GetAllEmployeesAsync();
        return Ok(employees);
    }

    [HttpPost]
    public async Task<IActionResult> AddEmployee(Employee employee)
    {
        await repository.AddEmployeeAsync(employee);
        return Ok("Employee added successfully.");
    }
}
