using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Doctor;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Doctor.Queries.SearchDoctors;

public class SearchDoctorsQuery : IRequest<Result<List<DoctorResponse>>>
{
    public string? SearchTerm { get; set; }
    public DateTime? Date { get; set; }
}

public class DoctorResponse
{
    public Guid DoctorId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public decimal ConsultationFee { get; set; }
    public bool IsAvailable { get; set; }
}
