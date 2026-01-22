using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Prescription;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;
using System.Text.Json;

namespace ClinicManagementSystem.Application.Features.Prescription.Commands.CreatePrescription;

public class CreatePrescriptionCommandHandler : IRequestHandler<CreatePrescriptionCommand, Result<PrescriptionResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreatePrescriptionCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<PrescriptionResponse>> Handle(CreatePrescriptionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _context.Patients.FindAsync(new object[] { request.PatientId }, cancellationToken: cancellationToken);
            if (patient == null)
                return Result<PrescriptionResponse>.Failure("Patient not found");

            var prescription = new Domain.Entities.Prescription
            {
                PrescriptionId = Guid.NewGuid(),
                ConsultationId = request.ConsultationId,
                DoctorId = request.DoctorId,
                PatientId = request.PatientId,
                PrescriptionDate = DateTime.UtcNow,
                PrescriptionNumber = $"RX-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 6)}",
                GeneralInstructions = request.Instructions,
                Status = "Active",
                TenantId = patient.TenantId,
                CreatedAt = DateTime.UtcNow,
            };

            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync(cancellationToken);

            // Add prescription details
            foreach (var medicine in request.Medicines)
            {
                var detail = new Domain.Entities.PrescriptionDetail
                {
                    PrescriptionDetailId = Guid.NewGuid(),
                    PrescriptionId = prescription.PrescriptionId,
                    DrugId = medicine.DrugId,
                    DrugName = medicine.DrugName ?? "",
                    Dosage = medicine.Dosage,
                    Frequency = medicine.Frequency,
                    Duration = medicine.Duration,
                    Instructions = medicine.Instructions,
                    CreatedAt = DateTime.UtcNow
                };
                _context.PrescriptionDetails.Add(detail);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<PrescriptionResponse>(prescription);
            return Result<PrescriptionResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<PrescriptionResponse>.Failure($"Error creating prescription: {ex.Message}");
        }
    }
}
