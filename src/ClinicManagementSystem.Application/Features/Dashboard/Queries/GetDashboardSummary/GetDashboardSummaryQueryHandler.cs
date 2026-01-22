using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.Dashboard;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Dashboard.Queries.GetDashboardSummary;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, Result<DashboardSummaryResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetDashboardSummaryQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<DashboardSummaryResponse>> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _currentUserService.TenantId;
        var fromDate = request.FromDate ?? DateTime.UtcNow.Date.AddDays(-30);
        var toDate = request.ToDate ?? DateTime.UtcNow.Date.AddDays(1);

        // Get appointment statistics
        var appointments = await _context.Appointments
            .Where(a => a.TenantId == tenantId && a.CreatedAt >= fromDate && a.CreatedAt < toDate)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var appointmentStats = new AppointmentStatsDto
        {
            Total = appointments.Count,
            Booked = appointments.Count(a => a.Status == "Booked"),
            CheckedIn = appointments.Count(a => a.Status == "CheckedIn"),
            Completed = appointments.Count(a => a.Status == "Completed"),
            Cancelled = appointments.Count(a => a.Status == "Cancelled"),
            NoShow = appointments.Count(a => a.Status == "NoShow")
        };

        // Get patient statistics
        var patients = await _context.Patients
            .Where(p => p.TenantId == tenantId && p.CreatedAt >= fromDate && p.CreatedAt < toDate)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var totalPatients = await _context.Patients
            .Where(p => p.TenantId == tenantId)
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var patientStats = new PatientStatsDto
        {
            TotalVisits = appointments.Count,
            NewPatients = patients.Count,
            FollowUps = appointments.Count(a => a.AppointmentType == "FollowUp")
        };

        // Get revenue statistics
        var invoices = await _context.InvoiceHeaders
            .Where(i => i.TenantId == tenantId && i.CreatedAt >= fromDate && i.CreatedAt < toDate)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var revenueStats = new RevenueStatsDto
        {
            TotalBilled = invoices.Sum(i => i.TotalAmount),
            TotalCollected = invoices.Where(i => i.PaymentStatus == "Paid").Sum(i => i.TotalAmount),
            Pending = invoices.Where(i => i.PaymentStatus == "Unpaid" || i.PaymentStatus == "Partial").Sum(i => i.TotalAmount)
        };

        // Get top doctors
        var topDoctors = await _context.Appointments
            .Where(a => a.TenantId == tenantId && a.CreatedAt >= fromDate && a.CreatedAt < toDate)
            .GroupBy(a => a.DoctorId)
            .AsNoTracking()
            .Take(5)
            .Select(g => new
            {
                DoctorId = g.Key,
                ConsultationCount = g.Count()
            })
            .ToListAsync(cancellationToken);

        var topDoctorsList = new List<TopDoctorDto>();
        foreach (var doctorGroup in topDoctors)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.DoctorId == doctorGroup.DoctorId, cancellationToken);

            if (doctor != null)
            {
                var doctorRevenue = invoices
                    .Where(i => appointments.Any(a => a.DoctorId == doctorGroup.DoctorId))
                    .Sum(i => i.TotalAmount);

                topDoctorsList.Add(new TopDoctorDto
                {
                    DoctorId = doctor.DoctorId,
                    DoctorName = $"{doctor.User?.FirstName} {doctor.User?.LastName}".Trim(),
                    ConsultationCount = doctorGroup.ConsultationCount,
                    Revenue = doctorRevenue
                });
            }
        }

        var response = new DashboardSummaryResponse
        {
            Date = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
            Appointments = appointmentStats,
            Revenue = revenueStats,
            Patients = patientStats,
            TopDoctors = topDoctorsList
        };

        return Result<DashboardSummaryResponse>.Success(response);
    }
}
