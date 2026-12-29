using Microsoft.AspNetCore.Mvc;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Core;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.WebHost.Controller.Base;

namespace Oid85.FinMarket.Analytics.WebHost.Controller;

/// <summary>
/// Сравнение с SMA 200
/// </summary>
[Route("api/compare-sma")]
[ApiController]
public class CompareSmaController(
    ICompareSmaService сompareSmaService)
    : BaseController
{
    /// <summary>
    /// Получить сравнение с SMA 200
    /// </summary>
    [HttpPost("get")]
    [ProducesResponseType(typeof(BaseResponse<CompareSmaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<CompareSmaResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<CompareSmaResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetCompareSmaAsync(
        [FromBody] CompareSmaRequest request) =>
        GetResponseAsync(
            () => сompareSmaService.GetCompareSmaAsync(request),
            result => new BaseResponse<CompareSmaResponse> { Result = result });
}