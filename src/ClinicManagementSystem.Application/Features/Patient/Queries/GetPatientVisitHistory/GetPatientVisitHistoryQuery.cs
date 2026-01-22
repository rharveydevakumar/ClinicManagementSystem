using ClinicManagementSystem.Application.Common;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Patient.Queries.GetPatientVisitHistory;

public class PatientVisitDto
{
    public Guid ConsultationId { get; set; }
    public DateTime ConsultationDate { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string ChiefComplaint { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public Guid? PrescriptionId { get; set; }
}

public class GetPatientVisitHistoryQuery : IRequest<Result<PaginatedResponse<PatientVisitDto>>>
{
    public Guid PatientId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
