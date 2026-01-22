using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Billing;

namespace ClinicManagementSystem.Application.Features.Billing.Commands.RecordPayment;

public class RecordPaymentCommand : IRequest<Result<PaymentResponse>>
{
    public Guid InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // Cash, Card, UPI, etc.
    public string? TransactionId { get; set; }
    public string? Notes { get; set; }
}
