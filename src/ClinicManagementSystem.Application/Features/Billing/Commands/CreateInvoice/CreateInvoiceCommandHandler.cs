using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Billing;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Billing.Commands.CreateInvoice;

public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, Result<InvoiceResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateInvoiceCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<InvoiceResponse>> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _context.Patients.FindAsync(new object[] { request.PatientId }, cancellationToken: cancellationToken);
            if (patient == null)
                return Result<InvoiceResponse>.Failure("Patient not found");

            var subTotal = request.LineItems.Sum(item => item.Quantity * item.UnitPrice);

            var invoice = new Domain.Entities.InvoiceHeader
            {
                InvoiceId = Guid.NewGuid(),
                PatientId = request.PatientId,
                ConsultationId = request.ConsultationId,
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 6)}",
                InvoiceDate = DateTime.UtcNow,
                SubTotal = subTotal,
                TotalAmount = subTotal,
                PaidAmount = 0,
                PaymentStatus = "Unpaid",
                Notes = request.Notes,
                TenantId = patient.TenantId,
                CreatedAt = DateTime.UtcNow,
            };

            _context.InvoiceHeaders.Add(invoice);
            await _context.SaveChangesAsync(cancellationToken);

            // Add line items
            foreach (var item in request.LineItems)
            {
                var lineItem = new Domain.Entities.InvoiceLineItem
                {
                    LineItemId = Guid.NewGuid(),
                    InvoiceId = invoice.InvoiceId,
                    ItemDescription = item.ItemDescription,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Amount = item.Quantity * item.UnitPrice,
                    CreatedAt = DateTime.UtcNow
                };
                _context.InvoiceLineItems.Add(lineItem);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<InvoiceResponse>(invoice);
            return Result<InvoiceResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<InvoiceResponse>.Failure($"Error creating invoice: {ex.Message}");
        }
    }
}
