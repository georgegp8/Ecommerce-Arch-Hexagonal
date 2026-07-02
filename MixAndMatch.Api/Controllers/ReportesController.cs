using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MixAndMatch.Api.Common;
using MixAndMatch.Api.Configuration;
using MixAndMatch.Application.UseCases.Reporte.Queries;
using MixAndMatch.Domain.Common;

namespace MixAndMatch.Api.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = nameof(RolUsuario.ADMIN))]
public class ReportesController(IMediator _mediator) : ApiControllerBase
{
    private const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    [HttpGet("stock")]
    public async Task<IActionResult> ReporteStock([FromQuery] GenerarReporteStockQuery query)
    {
        var bytes = await _mediator.Send(query);
        return File(bytes, ContentType, $"stock_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    [HttpGet("ventas")]
    public async Task<IActionResult> ReporteVentas([FromQuery] GenerarReporteVentasQuery query)
    {
        var bytes = await _mediator.Send(query);
        return File(bytes, ContentType, $"ventas_{query.Periodo}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }
}
