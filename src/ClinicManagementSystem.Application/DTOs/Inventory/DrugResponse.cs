namespace ClinicManagementSystem.Application.DTOs.Inventory;

public class DrugResponse
{
    public Guid DrugId { get; set; }
    public string DrugName { get; set; } = string.Empty;
    public string? GenericName { get; set; }
    public string? DrugType { get; set; }
    public string? Strength { get; set; }
    public string? Manufacturer { get; set; }
    public string? DefaultDosage { get; set; }
    public string? DefaultDuration { get; set; }
    public string? DefaultInstructions { get; set; }
    public bool IsActive { get; set; }
}

public class DrugStockResponse
{
    public Guid DrugId { get; set; }
    public string DrugName { get; set; } = string.Empty;
    public string? Strength { get; set; }
    public int QuantityInStock { get; set; }
    public int MinimumStockLevel { get; set; }
    public decimal UnitPrice { get; set; }
    public string StockStatus { get; set; } = "Good"; // Good, Low, Critical
}
