using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Patient;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Patient.Queries.SearchPatients;

public class SearchPatientsQuery : IRequest<Result<PaginatedResponse<PatientResponse>>>
{
    public string? SearchTerm { get; set; }
    public string? Phone { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
