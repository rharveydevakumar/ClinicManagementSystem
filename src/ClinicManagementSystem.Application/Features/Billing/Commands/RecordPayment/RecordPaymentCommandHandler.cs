using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Billing;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Billing.Commands.RecordPayment;

public class RecordPaymentCommandHandler : IRequestHandler<RecordPaymentCommand, Result<PaymentResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public RecordPaymentCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<PaymentResponse>> Handle(RecordPaymentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var invoice = await _context.InvoiceHeaders.FindAsync(new object[] { request.InvoiceId }, cancellationToken: cancellationToken);
            if (invoice == null)
                return Result<PaymentResponse>.Failure("Invoice not found");

            if (request.Amount > invoice.TotalAmount - invoice.PaidAmount)
                return Result<PaymentResponse>.Failure("Payment amount exceeds outstanding balance");

            var payment = new Domain.Entities.Payment
            {
                PaymentId = Guid.NewGuid(),
                InvoiceId = request.InvoiceId,
                PatientId = invoice.PatientId,
                Amount = request.Amount,
                PaymentMode = request.PaymentMethod,
                TransactionId = request.TransactionId,
                PaymentDate = DateTime.UtcNow,
                Notes = request.Notes,
                TenantId = invoice.TenantId,
                CreatedAt = DateTime.UtcNow,
            };

            _context.Payments.Add(payment);

            // Update invoice
            invoice.PaidAmount += request.Amount;
            if (invoice.PaidAmount >= invoice.TotalAmount)
                invoice.PaymentStatus = "Paid";
            else
                invoice.PaymentStatus = "Partial";

            invoice.UpdatedAt = DateTime.UtcNow;

            _context.InvoiceHeaders.Update(invoice);
            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<PaymentResponse>(payment);
            return Result<PaymentResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<PaymentResponse>.Failure($"Error recording payment: {ex.Message}");
        }
    }
}
