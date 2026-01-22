using ClinicManagementSystem.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem.Application.DTOs.Billing;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Billing.Queries.GetPatientInvoices;

public class GetPatientInvoicesQueryHandler : IRequestHandler<GetPatientInvoicesQuery, Result<List<InvoiceResponse>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetPatientInvoicesQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<InvoiceResponse>>> Handle(GetPatientInvoicesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var query = _context.InvoiceHeaders.Where(i => i.PatientId == request.PatientId);

            if (!string.IsNullOrWhiteSpace(request.Status))
                query = query.Where(i => i.PaymentStatus == request.Status);

            var invoices = await query
                .OrderByDescending(i => i.InvoiceDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var response = _mapper.Map<List<InvoiceResponse>>(invoices);
            return Result<List<InvoiceResponse>>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<List<InvoiceResponse>>.Failure($"Error fetching invoices: {ex.Message}");
        }
    }
}
