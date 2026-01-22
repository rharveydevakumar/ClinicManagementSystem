namespace ClinicManagementSystem.Application.DTOs.Billing;

public class InvoiceLineItemDto
{
    public string ItemType { get; set; } = string.Empty; // Consultation, Procedure, Medicine, Test
    public string ItemDescription { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
}

public class CreateInvoiceRequest
{
    public Guid PatientId { get; set; }
    public Guid? ConsultationId { get; set; }
    public List<InvoiceLineItemDto> LineItems { get; set; } = new();
    public decimal? DiscountPercent { get; set; }
    public decimal? TaxPercent { get; set; }
    public string? Notes { get; set; }
}

public class InvoiceResponse
{
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public string PaymentStatus { get; set; } = "Unpaid";
}

public class RecordPaymentRequest
{
    public Guid InvoiceId { get; set; }
    public Guid PatientId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMode { get; set; } = string.Empty; // Cash, Card, UPI, Cheque, NetBanking
    public string? TransactionId { get; set; }
    public string? Notes { get; set; }
}

public class PaymentResponse
{
    public Guid PaymentId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMode { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public InvoiceDetailsDto? Invoice { get; set; }
}

public class InvoiceDetailsDto
{
    public Guid InvoiceId { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
}

public class PatientOutstandingBalanceResponse
{
    public Guid PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public decimal TotalOutstanding { get; set; }
    public List<UnpaidInvoiceDto> UnpaidInvoices { get; set; } = new();
}

public class UnpaidInvoiceDto
{
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
}
