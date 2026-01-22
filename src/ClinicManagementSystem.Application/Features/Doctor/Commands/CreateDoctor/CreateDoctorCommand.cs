using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Doctor;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Doctor.Commands.CreateDoctor;

public class CreateDoctorCommand : IRequest<Result<DoctorResponse>>
{
    public Guid UserId { get; set; }
    public string? Specialization { get; set; }
    public string? Qualification { get; set; }
    public string? RegistrationNumber { get; set; }
    public int? Experience { get; set; }
    public decimal ConsultationFee { get; set; }
    public decimal FollowUpFee { get; set; }
    public int ConsultationDuration { get; set; } = 15;
}
