using ClinicManagementSystem.Application.DTOs.Doctor;
using ClinicManagementSystem.Application.Features.Doctor.Commands.CreateDoctor;
using ClinicManagementSystem.Application.Features.Doctor.Queries.SearchDoctors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DoctorsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DoctorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Search doctors by name or specialization
    /// </summary>
    [HttpGet("search")]
    public async Task<IActionResult> SearchDoctors([FromQuery] string? searchTerm = null)
    {
        var query = new SearchDoctorsQuery
        {
            SearchTerm = searchTerm
        };

        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Get available doctors for a specific date
    /// </summary>
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableDoctors([FromQuery] DateTime? date = null)
    {
        var query = new SearchDoctorsQuery
        {
            Date = date ?? DateTime.UtcNow
        };

        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Create a new doctor
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateDoctor([FromBody] CreateDoctorRequest request)
    {
        var command = new CreateDoctorCommand
        {
            UserId = request.UserId,
            Specialization = request.Specialization,
            Qualification = request.Qualification,
            RegistrationNumber = request.RegistrationNumber,
            Experience = request.Experience,
            ConsultationFee = request.ConsultationFee,
            FollowUpFee = request.FollowUpFee ?? 0,
            ConsultationDuration = request.ConsultationDuration
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(CreateDoctor), result);
    }
}
