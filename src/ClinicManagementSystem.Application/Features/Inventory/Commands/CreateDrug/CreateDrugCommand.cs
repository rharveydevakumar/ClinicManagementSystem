using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Inventory;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Inventory.Commands.CreateDrug;

public class CreateDrugCommand : IRequest<Result<DrugResponse>>
{
    public string DrugName { get; set; } = string.Empty;
    public string? GenericName { get; set; }
    public string? DrugType { get; set; }
    public string? Strength { get; set; }
    public string? Manufacturer { get; set; }
    public string? DefaultDosage { get; set; }
    public string? DefaultDuration { get; set; }
    public string? DefaultInstructions { get; set; }
    public int QuantityInStock { get; set; }
    public int MinimumStockLevel { get; set; }
    public decimal UnitPrice { get; set; }
}
