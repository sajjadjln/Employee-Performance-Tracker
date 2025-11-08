using System.Data;
using Employee_Performance_Tracker.Interfaces;
using Employee_Performance_Tracker.Model;
using Microsoft.Data.SqlClient;

namespace Employee_Performance_Tracker.Repository;

public class ReviewRepository(IConfiguration configuration) : IReviewRepository
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
                                                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    public async Task AddPerformanceReviewAsync(PerformanceReview review)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_AddPerformanceReview", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = review.EmployeeId;
        command.Parameters.Add("@ReviewDate", SqlDbType.DateTime).Value = review.ReviewDate;
        command.Parameters.Add("@Score", SqlDbType.Decimal).Value = review.Score;
        command.Parameters.Add("@Comments", SqlDbType.NVarChar, -1).Value = review.Comments ?? (object)DBNull.Value;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<DepartmentPerformanceSummary>> GetDepartmentPerformanceSummaryAsync()
    {
        var summaries = new List<DepartmentPerformanceSummary>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_GetDepartmentPerformanceSummary", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            summaries.Add(new DepartmentPerformanceSummary
            {
                DepartmentId = reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),
                AverageScore = reader.GetDecimal(reader.GetOrdinal("AverageScore")),
                EmployeeCount = reader.GetInt32(reader.GetOrdinal("EmployeeCount"))
            });
        }

        return summaries;
    }
}

public class DepartmentPerformanceSummary
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; }
    public decimal AverageScore { get; set; }
    public int EmployeeCount { get; set; }
}