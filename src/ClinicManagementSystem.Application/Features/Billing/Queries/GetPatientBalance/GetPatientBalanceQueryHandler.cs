using ClinicManagementSystem.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem.Application.DTOs.Billing;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Billing.Queries.GetPatientBalance;

public class GetPatientBalanceQueryHandler : IRequestHandler<GetPatientBalanceQuery, Result<PatientOutstandingBalanceResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetPatientBalanceQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<PatientOutstandingBalanceResponse>> Handle(GetPatientBalanceQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _context.Patients.FindAsync(new object[] { request.PatientId }, cancellationToken: cancellationToken);
            if (patient == null)
                return Result<PatientOutstandingBalanceResponse>.Failure("Patient not found");

            var invoices = await _context.InvoiceHeaders
                .Where(i => i.PatientId == request.PatientId && i.PaymentStatus != "Paid")
                .ToListAsync(cancellationToken);

            var totalOutstanding = invoices.Sum(i => i.TotalAmount - i.PaidAmount);
            var unpaidInvoices = invoices.Select(i => new UnpaidInvoiceDto
            {
                InvoiceId = i.InvoiceId,
                InvoiceNumber = i.InvoiceNumber,
                InvoiceDate = i.InvoiceDate,
                TotalAmount = i.TotalAmount,
                PaidAmount = i.PaidAmount,
                BalanceAmount = i.TotalAmount - i.PaidAmount
            }).ToList();

            var response = new PatientOutstandingBalanceResponse
            {
                PatientId = request.PatientId,
                PatientName = patient.FirstName + " " + patient.LastName,
                TotalOutstanding = totalOutstanding,
                UnpaidInvoices = unpaidInvoices
            };

            return Result<PatientOutstandingBalanceResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<PatientOutstandingBalanceResponse>.Failure($"Error fetching patient balance: {ex.Message}");
        }
    }
}
