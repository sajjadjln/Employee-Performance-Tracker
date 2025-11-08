namespace Employee_Performance_Tracker.Model;

public class PerformanceReview
{
    public int ReviewId { get; set; }
    public int EmployeeId { get; set; }
    public DateTime ReviewDate { get; set; }
    public int Score { get; set; }
    public string Comments { get; set; } = string.Empty;
}
