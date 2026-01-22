using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Dashboard;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Dashboard.Queries.GetDashboardSummary;

public class GetDashboardSummaryQuery : IRequest<Result<DashboardSummaryResponse>>
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
