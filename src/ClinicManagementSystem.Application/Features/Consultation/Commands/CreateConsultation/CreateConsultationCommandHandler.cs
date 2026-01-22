using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Consultation;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;
using System.Text.Json;

namespace ClinicManagementSystem.Application.Features.Consultation.Commands.CreateConsultation;

public class CreateConsultationCommandHandler : IRequestHandler<CreateConsultationCommand, Result<ConsultationResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateConsultationCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<ConsultationResponse>> Handle(CreateConsultationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _context.Patients.FindAsync(new object[] { request.PatientId }, cancellationToken: cancellationToken);
            if (patient == null)
                return Result<ConsultationResponse>.Failure("Patient not found");

            var consultation = new Domain.Entities.Consultation
            {
                ConsultationId = Guid.NewGuid(),
                AppointmentId = request.AppointmentId,
                DoctorId = request.DoctorId,
                PatientId = request.PatientId,
                ConsultationDate = DateTime.UtcNow,
                ChiefComplaint = request.ChiefComplaint,
                ProvisionalDiagnosis = request.Diagnosis,
                TreatmentPlan = request.Treatment,
                Vitals = request.Vitals != null ? System.Text.Json.JsonSerializer.Serialize(request.Vitals) : null,
                TenantId = patient.TenantId,
                CreatedAt = DateTime.UtcNow,
            };

            _context.Consultations.Add(consultation);
            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<ConsultationResponse>(consultation);
            return Result<ConsultationResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<ConsultationResponse>.Failure($"Error creating consultation: {ex.Message}");
        }
    }
}
