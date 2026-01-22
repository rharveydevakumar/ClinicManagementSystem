using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Billing;

namespace ClinicManagementSystem.Application.Features.Billing.Commands.CreateInvoice;

public class CreateInvoiceCommand : IRequest<Result<InvoiceResponse>>
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid? ConsultationId { get; set; }
    public List<InvoiceLineItemDto> LineItems { get; set; } = new();
    public string? Notes { get; set; }
}
