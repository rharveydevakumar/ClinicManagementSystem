using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Prescription;

namespace ClinicManagementSystem.Application.Features.Prescription.Commands.CreatePrescription;

public class CreatePrescriptionCommand : IRequest<Result<PrescriptionResponse>>
{
    public Guid ConsultationId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid PatientId { get; set; }
    public List<PrescriptionMedicineDto> Medicines { get; set; } = new();
    public string? Instructions { get; set; }
    public DateTime? ValidUntil { get; set; }
}
