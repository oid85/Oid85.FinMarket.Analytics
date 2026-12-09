using Microsoft.AspNetCore.Mvc;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Core;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.WebHost.Controller.Base;

namespace Oid85.FinMarket.Analytics.WebHost.Controller;

/// <summary>
/// Графики
/// </summary>
[Route("api/diagrams")]
[ApiController]
public class DiagramsController(
    IDiagramService diagramService)
    : BaseController
{
    /// <summary>
    /// График индикатора TrendAggregate
    /// </summary>
    [HttpPost("trend-aggregate")]
    [ProducesResponseType(typeof(BaseResponse<GetTrendAggregateDiagramResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<GetTrendAggregateDiagramResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<GetTrendAggregateDiagramResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetTrendAggregateDiagramAsync(
        [FromBody] GetTrendAggregateDiagramRequest request) =>
        GetResponseAsync(
            () => diagramService.GetTrendAggregateDiagramAsync(request),
            result => new BaseResponse<GetTrendAggregateDiagramResponse> { Result = result });
}