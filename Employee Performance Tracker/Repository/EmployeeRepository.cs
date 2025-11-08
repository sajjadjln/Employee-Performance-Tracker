using System.Data;
using Employee_Performance_Tracker.Interfaces;
using Employee_Performance_Tracker.Model;
using Microsoft.Data.SqlClient;

namespace Employee_Performance_Tracker.Repository;

public class EmployeeRepository(IConfiguration configuration) : IEmployeeRepository
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
                                                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        var employees = new List<Employee>();
        const string query = "SELECT EmployeeId, FullName, Email, HireDate, DepartmentId FROM Employee";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(query, connection);
        
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            employees.Add(MapEmployeeFromReader(reader));
        }

        return employees;
    }

    public async Task<int> AddEmployeeAsync(Employee employee)
    {
        const string query = @"
            INSERT INTO Employee (FullName, Email, HireDate, DepartmentId)
            OUTPUT INSERTED.EmployeeId
            VALUES (@FullName, @Email, @HireDate, @DepartmentId)";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(query, connection);
        
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = employee.FullName;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = employee.Email;
        command.Parameters.Add("@HireDate", SqlDbType.DateTime).Value = employee.HireDate;
        command.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = employee.DepartmentId;

        await connection.OpenAsync();
        var employeeId = (int)await command.ExecuteScalarAsync();
        
        return employeeId;
    }

    private static Employee MapEmployeeFromReader(SqlDataReader reader)
    {
        return new Employee
        {
            EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            HireDate = reader.GetDateTime(reader.GetOrdinal("HireDate")),
            DepartmentId = reader.GetInt32(reader.GetOrdinal("DepartmentId"))
        };
    }
}