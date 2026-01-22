using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Prescription;

namespace ClinicManagementSystem.Application.Features.Prescription.Queries.SearchDrugs;

public class SearchDrugsQuery : IRequest<Result<List<DrugMasterResponse>>>
{
    public string? SearchTerm { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
