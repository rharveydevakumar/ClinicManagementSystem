using ClinicManagementSystem.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem.Application.DTOs.Prescription;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Prescription.Queries.SearchDrugs;

public class SearchDrugsQueryHandler : IRequestHandler<SearchDrugsQuery, Result<List<DrugMasterResponse>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public SearchDrugsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<DrugMasterResponse>>> Handle(SearchDrugsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var query = _context.DrugMaster.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(d => d.GenericName.Contains(request.SearchTerm) || 
                                        d.DrugName.Contains(request.SearchTerm) ||
                                        d.Manufacturer.Contains(request.SearchTerm));
            }

            var drugs = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var response = _mapper.Map<List<DrugMasterResponse>>(drugs);
            return Result<List<DrugMasterResponse>>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<List<DrugMasterResponse>>.Failure($"Error searching drugs: {ex.Message}");
        }
    }
}
