using ClinicManagementSystem.Application.DTOs.Consultation;
using ClinicManagementSystem.Application.Features.Consultation.Commands.CreateConsultation;
using ClinicManagementSystem.Application.Features.Consultation.Commands.UpdateConsultation;
using ClinicManagementSystem.Application.Features.Consultation.Commands.UploadAttachment;
using ClinicManagementSystem.Application.Features.Consultation.Queries.GetConsultationById;
using ClinicManagementSystem.Application.Features.Consultation.Queries.SearchConsultations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsultationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ConsultationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Search consultations with optional filtering
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SearchConsultations(
        [FromQuery] Guid? patientId = null,
        [FromQuery] Guid? doctorId = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = new SearchConsultationsQuery
        {
            PatientId = patientId,
            DoctorId = doctorId,
            FromDate = fromDate,
            ToDate = toDate,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Create a new consultation
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateConsultation([FromBody] CreateConsultationRequest request)
    {
        var command = new CreateConsultationCommand
        {
            AppointmentId = request.AppointmentId,
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
            ChiefComplaint = request.ChiefComplaint,
            Diagnosis = request.FinalDiagnosis,
            Treatment = request.TreatmentPlan,
            Vitals = request.Vitals,
            Allergies = request.DiagnosisCodes
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetConsultationById), new { id = result.Data?.ConsultationId }, result);
    }

    /// <summary>
    /// Get consultation by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetConsultationById(Guid id)
    {
        var query = new GetConsultationByIdQuery { ConsultationId = id };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }

    /// <summary>
    /// Update a consultation
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateConsultation(Guid id, [FromBody] CreateConsultationRequest request)
    {
        var command = new UpdateConsultationCommand
        {
            ConsultationId = id,
            Diagnosis = request.FinalDiagnosis,
            Treatment = request.TreatmentPlan,
            Vitals = request.Vitals
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Upload attachment for consultation
    /// </summary>
    [HttpPost("{id}/attachments")]
    public async Task<IActionResult> UploadAttachment(Guid id, [FromBody] UploadAttachmentRequest request)
    {
        var command = new UploadAttachmentCommand
        {
            ConsultationId = id,
            FileName = request.FileName,
            FileContent = request.FileContent,
            FileType = request.FileType
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
