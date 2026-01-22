using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Billing;

namespace ClinicManagementSystem.Application.Features.Billing.Queries.GetPatientInvoices;

public class GetPatientInvoicesQuery : IRequest<Result<List<InvoiceResponse>>>
{
    public Guid PatientId { get; set; }
    public string? Status { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
