using ClinicManagementSystem.Application.DTOs.Billing;
using ClinicManagementSystem.Application.Features.Billing.Commands.CreateInvoice;
using ClinicManagementSystem.Application.Features.Billing.Commands.RecordPayment;
using ClinicManagementSystem.Application.Features.Billing.Queries.GetPatientInvoices;
using ClinicManagementSystem.Application.Features.Billing.Queries.GetPatientBalance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BillingController : ControllerBase
{
    private readonly IMediator _mediator;

    public BillingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new invoice
    /// </summary>
    [HttpPost("invoices")]
    public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceRequest request)
    {
        var command = new CreateInvoiceCommand
        {
            PatientId = request.PatientId,
            ConsultationId = request.ConsultationId,
            LineItems = request.LineItems,
            Notes = request.Notes
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetPatientInvoices), new { patientId = request.PatientId }, result);
    }

    /// <summary>
    /// Get invoices by patient
    /// </summary>
    [HttpGet("invoices/patient/{patientId}")]
    public async Task<IActionResult> GetPatientInvoices(Guid patientId)
    {
        var query = new GetPatientInvoicesQuery { PatientId = patientId };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Get patient outstanding balance
    /// </summary>
    [HttpGet("balance/{patientId}")]
    public async Task<IActionResult> GetPatientBalance(Guid patientId)
    {
        var query = new GetPatientBalanceQuery { PatientId = patientId };
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    /// <summary>
    /// Record payment for an invoice
    /// </summary>
    [HttpPost("payments")]
    public async Task<IActionResult> RecordPayment([FromBody] RecordPaymentRequest request)
    {
        var command = new RecordPaymentCommand
        {
            InvoiceId = request.InvoiceId,
            Amount = request.Amount,
            PaymentMethod = request.PaymentMode,
            TransactionId = request.TransactionId,
            Notes = request.Notes
        };

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
