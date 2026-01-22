using ClinicManagementSystem.Application.Features.Patient.Commands.CreatePatient;
using ClinicManagementSystem.Application.Features.Patient.Commands.UpdatePatient;
using ClinicManagementSystem.Application.Features.Patient.Queries.GetPatientById;
using ClinicManagementSystem.Application.Features.Patient.Queries.GetPatientVisitHistory;
using ClinicManagementSystem.Application.Features.Patient.Queries.SearchPatients;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new patient
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreatePatient([FromBody] CreatePatientCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetPatientById), new { patientId = result.Data!.PatientId }, result);
    }

    /// <summary>
    /// Search patients with optional filtering and pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SearchPatients(
        [FromQuery] string? search = null,
        [FromQuery] string? phone = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = new SearchPatientsQuery
        {
            SearchTerm = search,
            Phone = phone,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Get patient by ID
    /// </summary>
    [HttpGet("{patientId:guid}")]
    public async Task<IActionResult> GetPatientById(Guid patientId)
    {
        var query = new GetPatientByIdQuery { PatientId = patientId };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Get patient visit history
    /// </summary>
    [HttpGet("{patientId:guid}/visit-history")]
    public async Task<IActionResult> GetPatientVisitHistory(
        Guid patientId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetPatientVisitHistoryQuery
        {
            PatientId = patientId,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Update patient information
    /// </summary>
    [HttpPut("{patientId:guid}")]
    public async Task<IActionResult> UpdatePatient(Guid patientId, [FromBody] UpdatePatientCommand command)
    {
        if (patientId != command.PatientId)
        {
            return BadRequest(new { message = "Patient ID in URL does not match Patient ID in request body" });
        }

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
