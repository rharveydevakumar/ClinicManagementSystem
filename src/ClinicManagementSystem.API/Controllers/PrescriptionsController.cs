using ClinicManagementSystem.Application.DTOs.Prescription;
using ClinicManagementSystem.Application.Features.Prescription.Commands.CreatePrescription;
using ClinicManagementSystem.Application.Features.Prescription.Queries.GetPrescriptionById;
using ClinicManagementSystem.Application.Features.Prescription.Queries.SearchDrugs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrescriptionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PrescriptionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new prescription
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreatePrescription([FromBody] CreatePrescriptionRequest request)
    {
        var command = new CreatePrescriptionCommand
        {
            ConsultationId = request.ConsultationId,
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
            Medicines = request.Medicines,
            Instructions = request.GeneralInstructions
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetPrescriptionById), new { id = result.Data?.PrescriptionId }, result);
    }

    /// <summary>
    /// Get prescription by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPrescriptionById(Guid id)
    {
        var query = new GetPrescriptionByIdQuery { PrescriptionId = id };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }

    /// <summary>
    /// Search available drugs
    /// </summary>
    [HttpGet("drugs/search")]
    public async Task<IActionResult> SearchDrugs([FromQuery] string searchTerm)
    {
        var query = new SearchDrugsQuery { SearchTerm = searchTerm };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
