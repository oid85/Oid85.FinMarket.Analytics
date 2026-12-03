using Microsoft.AspNetCore.Mvc;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Core;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.WebHost.Controller.Base;

namespace Oid85.FinMarket.Analytics.WebHost.Controller.Life;

/// <summary>
/// Реальный портфель (облигации)
/// </summary>
[Route("api/bond-life-portfolio")]
[ApiController]
public class BondLifePortfolioController(
    IBondLifePortfolioService portfolioService)
    : BaseController
{
    /// <summary>
    /// Список позиций
    /// </summary>
    [HttpPost("position/list")]
    [ProducesResponseType(typeof(BaseResponse<LifeBondPortfolioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<LifeBondPortfolioResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<LifeBondPortfolioResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> BondLifePortfolioAsync(
        [FromBody] LifePortfolioRequest request) =>
        GetResponseAsync(
            () => portfolioService.GetPositionListAsync(request),
            result => new BaseResponse<LifeBondPortfolioResponse> { Result = result });

    /// <summary>
    /// Импорт позиций
    /// </summary>
    [HttpPost("position/import")]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioImportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioImportResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioImportResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> BondLifePortfolioImportAsync(
        [FromBody] LifePortfolioImportRequest request) =>
        GetResponseAsync(
            () => portfolioService.ImportPositionListAsync(request),
            result => new BaseResponse<LifePortfolioImportResponse> { Result = result });
}