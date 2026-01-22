using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Inventory.Commands.CreateDrug;

public class CreateDrugCommandHandler : IRequestHandler<CreateDrugCommand, Result<DrugResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateDrugCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<DrugResponse>> Handle(CreateDrugCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var tenantId = _currentUserService.TenantId;

            // Check if drug already exists
            var existingDrug = await _context.DrugMasters
                .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.DrugName == request.DrugName, cancellationToken);

            if (existingDrug != null)
                return Result<DrugResponse>.Failure("Drug already exists");

            var drug = new DrugMaster
            {
                DrugId = Guid.NewGuid(),
                TenantId = tenantId,
                DrugName = request.DrugName,
                GenericName = request.GenericName,
                DrugType = request.DrugType,
                Strength = request.Strength,
                Manufacturer = request.Manufacturer,
                DefaultDosage = request.DefaultDosage,
                DefaultDuration = request.DefaultDuration,
                DefaultInstructions = request.DefaultInstructions,
                IsActive = true
            };

            _context.DrugMasters.Add(drug);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<DrugResponse>.Success(new DrugResponse
            {
                DrugId = drug.DrugId,
                DrugName = drug.DrugName,
                GenericName = drug.GenericName,
                DrugType = drug.DrugType,
                Strength = drug.Strength,
                Manufacturer = drug.Manufacturer,
                DefaultDosage = drug.DefaultDosage,
                DefaultDuration = drug.DefaultDuration,
                DefaultInstructions = drug.DefaultInstructions,
                IsActive = drug.IsActive
            });
        }
        catch (Exception ex)
        {
            return Result<DrugResponse>.Failure($"Error creating drug: {ex.Message}");
        }
    }
}
