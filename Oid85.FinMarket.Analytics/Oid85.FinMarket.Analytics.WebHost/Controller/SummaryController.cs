using Microsoft.AspNetCore.Mvc;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Core;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.WebHost.Controller.Base;

namespace Oid85.FinMarket.Analytics.WebHost.Controller;

/// <summary>
/// Сводная информация
/// </summary>
[Route("api/summary")]
[ApiController]
public class SummaryController(
    ISummaryService summaryService)
    : BaseController
{
    /// <summary>
    /// Получить сводную информацию
    /// </summary>
    [HttpPost("get")]
    [ProducesResponseType(typeof(BaseResponse<SummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<SummaryResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<SummaryResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetSummaryAsync(
        [FromBody] SummaryRequest request) =>
        GetResponseAsync(
            () => summaryService.GetSummaryAsync(request),
            result => new BaseResponse<SummaryResponse> { Result = result });
}