using ClinicManagementSystem.Application.DTOs.Appointment;
using ClinicManagementSystem.Application.Features.Appointment.Commands.CancelAppointment;
using ClinicManagementSystem.Application.Features.Appointment.Commands.CreateAppointment;
using ClinicManagementSystem.Application.Features.Appointment.Commands.UpdateAppointmentStatus;
using ClinicManagementSystem.Application.Features.Appointment.Queries.GetAppointmentById;
using ClinicManagementSystem.Application.Features.Appointment.Queries.GetTodayAppointments;
using ClinicManagementSystem.Application.Features.Appointment.Queries.GetDoctorAppointments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new appointment
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentRequest request)
    {
        var appointmentDateParsed = DateTime.TryParse(request.AppointmentDate, out var parsedDate) 
            ? parsedDate 
            : DateTime.UtcNow.AddDays(1);

        var command = new CreateAppointmentCommand
        {
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
            AppointmentDate = appointmentDateParsed,
            TimeSlot = $"{request.SlotStartTime}-{request.SlotEndTime}",
            Reason = request.ChiefComplaint,
            Notes = request.ChiefComplaint
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetAppointmentById), new { id = result.Data?.AppointmentId }, result);
    }

    /// <summary>
    /// Get appointment by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAppointmentById(Guid id)
    {
        var query = new GetAppointmentByIdQuery { AppointmentId = id };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }

    /// <summary>
    /// Get today's appointments
    /// </summary>
    [HttpGet("today")]
    public async Task<IActionResult> GetTodayAppointments([FromQuery] Guid? doctorId, [FromQuery] DateTime? date)
    {
        var query = new GetTodayAppointmentsQuery
        {
            DoctorId = doctorId,
            Date = date
        };

        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Get appointments for a specific doctor
    /// </summary>
    [HttpGet("doctor/{doctorId}")]
    public async Task<IActionResult> GetDoctorAppointments(Guid doctorId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var query = new GetDoctorAppointmentsQuery
        {
            DoctorId = doctorId,
            FromDate = fromDate,
            ToDate = toDate
        };

        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Update appointment status
    /// </summary>
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateAppointmentStatus(Guid id, [FromBody] UpdateAppointmentStatusRequest request)
    {
        var command = new UpdateAppointmentStatusCommand
        {
            AppointmentId = id,
            Status = request.Status
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Cancel an appointment
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelAppointment(Guid id, [FromBody] CancelAppointmentRequest request)
    {
        var command = new CancelAppointmentCommand
        {
            AppointmentId = id,
            CancellationReason = request.CancellationReason
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
