using ClinicManagementSystem.Application.DTOs.Attendance;
using ClinicManagementSystem.Application.Features.Attendance.Commands.CheckIn;
using ClinicManagementSystem.Application.Features.Attendance.Commands.CheckOut;
using ClinicManagementSystem.Application.Features.Attendance.Queries.GetAttendanceReport;
using ClinicManagementSystem.Application.Features.Attendance.Queries.GetAttendanceSummary;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public AttendanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Check-in for staff
    /// </summary>
    [HttpPost("check-in")]
    public async Task<IActionResult> CheckIn([FromBody] CheckInRequest request)
    {
        var command = new CheckInCommand
        {
            StaffId = request.UserId,
            BiometricId = request.BiometricDeviceId,
            Location = null
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Check-out for staff
    /// </summary>
    [HttpPost("check-out")]
    public async Task<IActionResult> CheckOut([FromBody] CheckOutRequest request)
    {
        // For now, use a placeholder AttendanceId - this would be retrieved from context in production
        var command = new CheckOutCommand
        {
            AttendanceId = Guid.NewGuid(),
            CheckOutLocation = null,
            Notes = null
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Get attendance report for staff
    /// </summary>
    [HttpGet("report")]
    public async Task<IActionResult> GetAttendanceReport([FromQuery] Guid userId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var query = new GetAttendanceReportQuery
        {
            UserId = userId,
            StartDate = startDate,
            EndDate = endDate
        };

        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Get attendance summary for staff
    /// </summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetAttendanceSummary([FromQuery] Guid userId, [FromQuery] int year, [FromQuery] int month)
    {
        var query = new GetAttendanceSummaryQuery
        {
            UserId = userId,
            Year = year,
            Month = month
        };

        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
