using System.Data;
using Employee_Performance_Tracker.Model;
using Employee_Performance_Tracker.Repository;

namespace Employee_Performance_Tracker.Interfaces;

public interface IReviewRepository
{
    Task AddPerformanceReviewAsync(PerformanceReview review);
    Task<List<DepartmentPerformanceSummary>> GetDepartmentPerformanceSummaryAsync();
}
