using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Billing;

namespace ClinicManagementSystem.Application.Features.Billing.Queries.GetPatientBalance;

public class GetPatientBalanceQuery : IRequest<Result<PatientOutstandingBalanceResponse>>
{
    public Guid PatientId { get; set; }
}
