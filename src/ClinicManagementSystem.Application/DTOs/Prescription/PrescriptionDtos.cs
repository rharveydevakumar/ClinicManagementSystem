namespace ClinicManagementSystem.Application.DTOs.Prescription;

public class PrescriptionMedicineDto
{
    public Guid? DrugId { get; set; }
    public string DrugName { get; set; } = string.Empty;
    public string? Strength { get; set; }
    public string Dosage { get; set; } = string.Empty; // 1-0-1, 0-0-1, etc.
    public string Duration { get; set; } = string.Empty; // "30 days", "2 weeks"
    public string Frequency { get; set; } = "Daily";
    public string? Quantity { get; set; }
    public string? Instructions { get; set; }
}

public class CreatePrescriptionRequest
{
    public Guid ConsultationId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public string? GeneralInstructions { get; set; }
    public string? DietaryAdvice { get; set; }
    public List<PrescriptionMedicineDto> Medicines { get; set; } = new();
}

public class PrescriptionResponse
{
    public Guid PrescriptionId { get; set; }
    public string PrescriptionNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime PrescriptionDate { get; set; }
    public int MedicineCount { get; set; }
    public string Status { get; set; } = "Active";
}

public class PrescriptionDetailResponse : PrescriptionResponse
{
    public Guid PatientId { get; set; }
    public int? PatientAge { get; set; }
    public Guid DoctorId { get; set; }
    public string? GeneralInstructions { get; set; }
    public string? DietaryAdvice { get; set; }
    public List<PrescriptionMedicineDto> Medicines { get; set; } = new();
    public string? QRCodeBase64 { get; set; }
}

public class DrugMasterResponse
{
    public Guid DrugId { get; set; }
    public string DrugName { get; set; } = string.Empty;
    public string? GenericName { get; set; }
    public string? DrugType { get; set; }
    public string? Strength { get; set; }
    public string? Manufacturer { get; set; }
    public string? DefaultDosage { get; set; }
}
