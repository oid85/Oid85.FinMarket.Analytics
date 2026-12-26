using Microsoft.AspNetCore.Mvc;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Core;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.WebHost.Controller.Base;

namespace Oid85.FinMarket.Analytics.WebHost.Controller;

/// <summary>
/// Фундаментальные параметры
/// </summary>
[Route("api/fundamental")]
[ApiController]
public class FundamentalController(
    IFundamentalServiceV2 fundamentalService)
    : BaseController
{
    /// <summary>
    /// Получить фундаментальные параметры
    /// </summary>
    [HttpPost("list")]
    [ProducesResponseType(typeof(BaseResponse<FundamentalListResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalListResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalListResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetFundamentalListAsync(
        [FromBody] FundamentalListRequest request) =>
        GetResponseAsync(
            () => fundamentalService.GetFundamentalListAsync(request),
            result => new BaseResponse<FundamentalListResponse> { Result = result });
}