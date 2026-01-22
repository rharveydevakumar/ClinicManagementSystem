namespace ClinicManagementSystem.Application.DTOs.Dashboard;

public class DashboardSummaryResponse
{
    public string Date { get; set; } = string.Empty;
    public AppointmentStatsDto Appointments { get; set; } = new();
    public RevenueStatsDto Revenue { get; set; } = new();
    public PatientStatsDto Patients { get; set; } = new();
    public List<TopDoctorDto> TopDoctors { get; set; } = new();
}

public class AppointmentStatsDto
{
    public int Total { get; set; }
    public int Booked { get; set; }
    public int CheckedIn { get; set; }
    public int Completed { get; set; }
    public int Cancelled { get; set; }
    public int NoShow { get; set; }
}

public class RevenueStatsDto
{
    public decimal TotalBilled { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal Pending { get; set; }
}

public class PatientStatsDto
{
    public int TotalVisits { get; set; }
    public int NewPatients { get; set; }
    public int FollowUps { get; set; }
}

public class TopDoctorDto
{
    public Guid DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public int ConsultationCount { get; set; }
    public decimal Revenue { get; set; }
}

public class RevenueReportResponse
{
    public ReportPeriodDto Period { get; set; } = new();
    public RevenueSummaryDto Summary { get; set; } = new();
    public List<DailyRevenueDto> Breakdown { get; set; } = new();
}

public class ReportPeriodDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
}

public class RevenueSummaryDto
{
    public decimal TotalBilled { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal TotalPending { get; set; }
}

public class DailyRevenueDto
{
    public DateTime Date { get; set; }
    public decimal Billed { get; set; }
    public decimal Collected { get; set; }
    public decimal Pending { get; set; }
}

public class DoctorPerformanceReportResponse
{
    public Guid DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public ReportPeriodDto Period { get; set; } = new();
    public DoctorMetricsDto Metrics { get; set; } = new();
}

public class DoctorMetricsDto
{
    public int TotalConsultations { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageConsultationTime { get; set; }
    public decimal PatientSatisfaction { get; set; }
}
