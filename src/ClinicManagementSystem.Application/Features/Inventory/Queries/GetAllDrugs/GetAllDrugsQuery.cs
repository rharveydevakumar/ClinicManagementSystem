using ClinicManagementSystem.Application.Common;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Inventory.Queries.GetAllDrugs;

public class GetAllDrugsQuery : IRequest<Result<List<DrugStockResponse>>>
{
}
