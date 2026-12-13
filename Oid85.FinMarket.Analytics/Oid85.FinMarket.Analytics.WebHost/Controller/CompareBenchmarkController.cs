using Microsoft.AspNetCore.Mvc;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Core;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.WebHost.Controller.Base;

namespace Oid85.FinMarket.Analytics.WebHost.Controller;

/// <summary>
/// Сравнение с индексом
/// </summary>
[Route("api/compare-benchmark")]
[ApiController]
public class CompareBenchmarkController(
    ICompareBenchmarkService сompareBenchmarkService)
    : BaseController
{
    /// <summary>
    /// Получить сравнение с индексом
    /// </summary>
    [HttpPost("get")]
    [ProducesResponseType(typeof(BaseResponse<CompareBenchmarkResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<CompareBenchmarkResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<CompareBenchmarkResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetCompareBenchmarkAsync(
        [FromBody] CompareBenchmarkRequest request) =>
        GetResponseAsync(
            () => сompareBenchmarkService.GetCompareBenchmarkAsync(request),
            result => new BaseResponse<CompareBenchmarkResponse> { Result = result });
}