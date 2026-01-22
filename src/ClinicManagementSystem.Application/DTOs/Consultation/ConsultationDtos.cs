namespace ClinicManagementSystem.Application.DTOs.Consultation;

public class CreateConsultationRequest
{
    public Guid AppointmentId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public string ChiefComplaint { get; set; } = string.Empty;
    public string? HistoryOfPresentIllness { get; set; }
    public VitalsDto? Vitals { get; set; }
    public string? PhysicalExamination { get; set; }
    public string? ProvisionalDiagnosis { get; set; }
    public string FinalDiagnosis { get; set; } = string.Empty;
    public List<string>? DiagnosisCodes { get; set; }
    public string? TreatmentPlan { get; set; }
    public string? ClinicalNotes { get; set; }
    public bool FollowUpRequired { get; set; }
    public DateTime? FollowUpDate { get; set; }
    public string? FollowUpInstructions { get; set; }
}

public class VitalsDto
{
    public string? BP { get; set; }
    public int? Pulse { get; set; }
    public decimal? Temperature { get; set; }
    public decimal? Weight { get; set; }
    public decimal? Height { get; set; }
    public int? SPO2 { get; set; }
}

public class UploadAttachmentRequest
{
    public string FileName { get; set; } = string.Empty;
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
    public string FileType { get; set; } = string.Empty; // LabReport, XRay, Scan, etc.
}

public class ConsultationResponse
{
    public Guid ConsultationId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime ConsultationDate { get; set; }
    public string ChiefComplaint { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string Status { get; set; } = "Completed";
}

public class ConsultationDetailResponse : ConsultationResponse
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public string? HistoryOfPresentIllness { get; set; }
    public VitalsDto? Vitals { get; set; }
    public string? PhysicalExamination { get; set; }
    public string? TreatmentPlan { get; set; }
    public string? ClinicalNotes { get; set; }
    public bool FollowUpRequired { get; set; }
    public DateTime? FollowUpDate { get; set; }
    public List<AttachmentDto> Attachments { get; set; } = new();
}

public class AttachmentDto
{
    public Guid AttachmentId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
}
