using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Consultation;

namespace ClinicManagementSystem.Application.Features.Consultation.Commands.CreateConsultation;

public class CreateConsultationCommand : IRequest<Result<ConsultationResponse>>
{
    public Guid AppointmentId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid PatientId { get; set; }
    public string? ChiefComplaint { get; set; }
    public string? Diagnosis { get; set; }
    public string? Treatment { get; set; }
    public VitalsDto? Vitals { get; set; }
    public List<string>? Allergies { get; set; }
}
