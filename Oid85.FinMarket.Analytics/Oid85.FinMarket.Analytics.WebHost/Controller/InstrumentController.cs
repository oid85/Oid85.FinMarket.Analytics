using Microsoft.AspNetCore.Mvc;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Core;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.WebHost.Controller.Base;

namespace Oid85.FinMarket.Analytics.WebHost.Controller;

/// <summary>
/// Инструменты
/// </summary>
[Route("api/instruments")]
[ApiController]
public class InstrumentController(
    IInstrumentService instrumentService)
    : BaseController
{
    /// <summary>
    /// Получить список инструментов
    /// </summary>
    [HttpPost("list")]
    [ProducesResponseType(typeof(BaseResponse<AnalyticInstrumentListResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<AnalyticInstrumentListResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<AnalyticInstrumentListResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetAnalyticInstrumentListAsync(
        [FromBody] AnalyticInstrumentListRequest request) =>
        GetResponseAsync(
            () => instrumentService.GetAnalyticInstrumentListAsync(request),
            result => new BaseResponse<AnalyticInstrumentListResponse> { Result = result });

    /// <summary>
    /// Получить список секторов
    /// </summary>
    [HttpPost("sectors/list")]
    [ProducesResponseType(typeof(BaseResponse<SectorListResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<SectorListResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<SectorListResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetSectorListAsync(
        [FromBody] SectorListRequest request) =>
        GetResponseAsync(
            () => instrumentService.GetSectorListAsync(request),
            result => new BaseResponse<SectorListResponse> { Result = result });

    /// <summary>
    /// Синхронизировать инструменты со Storage
    /// </summary>
    [HttpPost("sync")]
    public async Task<IActionResult> SyncInstrumentListAsync()
    {
        await instrumentService.SyncInstrumentListAsync();
        return Ok();
    }
}