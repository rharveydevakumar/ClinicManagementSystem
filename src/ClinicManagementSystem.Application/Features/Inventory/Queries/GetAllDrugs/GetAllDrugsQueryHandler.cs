using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Inventory.Queries.GetAllDrugs;

public class GetAllDrugsQueryHandler : IRequestHandler<GetAllDrugsQuery, Result<List<DrugStockResponse>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetAllDrugsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<DrugStockResponse>>> Handle(GetAllDrugsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var tenantId = _currentUserService.TenantId;

            var drugs = await _context.DrugMasters
                .Where(d => d.TenantId == tenantId && d.IsActive)
                .AsNoTracking()
                .Select(d => new DrugStockResponse
                {
                    DrugId = d.DrugId,
                    DrugName = d.DrugName,
                    Strength = d.Strength,
                    QuantityInStock = 0, // TODO: Get from stock table
                    MinimumStockLevel = 10,
                    UnitPrice = 0m,
                    StockStatus = "Good"
                })
                .ToListAsync(cancellationToken);

            return Result<List<DrugStockResponse>>.Success(drugs);
        }
        catch (Exception ex)
        {
            return Result<List<DrugStockResponse>>.Failure($"Error retrieving drugs: {ex.Message}");
        }
    }
}
