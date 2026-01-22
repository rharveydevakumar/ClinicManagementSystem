using ClinicManagementSystem.Application.Features.Tenant.Commands.CreateTenant;
using ClinicManagementSystem.Application.Features.Tenant.Commands.UpdateTenant;
using ClinicManagementSystem.Application.Features.Tenant.Queries.GetAllTenants;
using ClinicManagementSystem.Application.Features.Tenant.Queries.GetTenantById;
using ClinicManagementSystem.Application.Features.User.Commands.CreateUser;
using ClinicManagementSystem.Application.Features.User.Queries.GetUsersByTenant;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TenantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TenantsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all registered hospitals/tenants (SuperAdmin only)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetAllTenants()
    {
        var query = new GetAllTenantsQuery();
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Get a specific hospital/tenant by ID (SuperAdmin only)
    /// </summary>
    [HttpGet("{tenantId:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetTenantById(Guid tenantId)
    {
        var query = new GetTenantByIdQuery { TenantId = tenantId };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }

    /// <summary>
    /// Create a new hospital/tenant (SuperAdmin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> CreateTenant([FromBody] CreateTenantCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetTenantById), new { tenantId = result.Data!.TenantId }, result);
    }

    /// <summary>
    /// Update an existing hospital/tenant (SuperAdmin only)
    /// </summary>
    [HttpPut("{tenantId:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> UpdateTenant(Guid tenantId, [FromBody] UpdateTenantCommand command)
    {
        command.TenantId = tenantId;
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Get all users for a specific hospital/tenant (SuperAdmin only)
    /// </summary>
    [HttpGet("{tenantId:guid}/users")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetTenantUsers(Guid tenantId, [FromQuery] string? role, [FromQuery] bool? isActive)
    {
        var query = new GetUsersByTenantQuery
        {
            TenantId = tenantId,
            Role = role,
            IsActive = isActive
        };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Create a new user for a specific hospital/tenant (SuperAdmin only)
    /// </summary>
    [HttpPost("{tenantId:guid}/users")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> CreateUserForTenant(Guid tenantId, [FromBody] CreateUserCommand command)
    {
        command.TenantId = tenantId;
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Created($"/api/tenants/{tenantId}/users/{result.Data!.UserId}", result);
    }
}
