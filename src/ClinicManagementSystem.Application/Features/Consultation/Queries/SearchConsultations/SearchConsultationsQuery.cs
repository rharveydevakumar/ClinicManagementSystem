using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Consultation;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Consultation.Queries.SearchConsultations;

public class SearchConsultationsQuery : IRequest<Result<List<ConsultationListResponse>>>
{
    public Guid? PatientId { get; set; }
    public Guid? DoctorId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class ConsultationListResponse
{
    public Guid ConsultationId { get; set; }
    public Guid PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public Guid DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string ChiefComplaint { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public DateTime ConsultationDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
