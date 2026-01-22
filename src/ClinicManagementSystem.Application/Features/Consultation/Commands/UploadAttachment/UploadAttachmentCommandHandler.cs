using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Consultation;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Consultation.Commands.UploadAttachment;

public class UploadAttachmentCommandHandler : IRequestHandler<UploadAttachmentCommand, Result<AttachmentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UploadAttachmentCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<AttachmentDto>> Handle(UploadAttachmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var consultation = await _context.Consultations.FindAsync(new object[] { request.ConsultationId }, cancellationToken: cancellationToken);
            if (consultation == null)
                return Result<AttachmentDto>.Failure("Consultation not found");

            // In a real scenario, you would save the file to cloud storage (S3, Azure Blob, etc.)
            // For now, we'll just return success indicating where it would be stored
            var fileName = $"consultation-{request.ConsultationId}/{Guid.NewGuid()}_{request.FileName}";

            var attachment = new AttachmentDto
            {
                FileName = request.FileName,
                FileType = request.FileType,
                FileUrl = $"/attachments/{fileName}"
            };

            return Result<AttachmentDto>.Success(attachment);
        }
        catch (Exception ex)
        {
            return Result<AttachmentDto>.Failure($"Error uploading attachment: {ex.Message}");
        }
    }
}
