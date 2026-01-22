using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Consultation;

namespace ClinicManagementSystem.Application.Features.Consultation.Commands.UploadAttachment;

public class UploadAttachmentCommand : IRequest<Result<AttachmentDto>>
{
    public Guid ConsultationId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
}
