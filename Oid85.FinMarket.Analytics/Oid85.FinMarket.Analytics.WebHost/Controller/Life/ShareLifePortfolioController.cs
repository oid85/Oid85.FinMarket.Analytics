using Microsoft.AspNetCore.Mvc;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Core;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.WebHost.Controller.Base;

namespace Oid85.FinMarket.Analytics.WebHost.Controller.Life;

/// <summary>
/// Реальный портфель (акции)
/// </summary>
[Route("api/share-life-portfolio")]
[ApiController]
public class ShareLifePortfolioController(
    IShareLifePortfolioService portfolioService)
    : BaseController
{
    /// <summary>
    /// Список позиций
    /// </summary>
    [HttpPost("position/list")]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetPositionListAsync(
        [FromBody] LifePortfolioRequest request) =>
        GetResponseAsync(
            () => portfolioService.GetPositionListAsync(request),
            result => new BaseResponse<LifePortfolioResponse> { Result = result });

    /// <summary>
    /// Редактирование позиции
    /// </summary>
    [HttpPost("position/edit")]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioUpdateSizeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioUpdateSizeResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioUpdateSizeResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> UpdateSizeAsync(
        [FromBody] LifePortfolioUpdateSizeRequest request) =>
        GetResponseAsync(
            () => portfolioService.UpdateSizeAsync(request),
            result => new BaseResponse<LifePortfolioUpdateSizeResponse> { Result = result });

    /// <summary>
    /// Импорт позиций
    /// </summary>
    [HttpPost("position/import")]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioImportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioImportResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<LifePortfolioImportResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> ImportPositionListAsync(
        [FromBody] LifePortfolioImportRequest request) =>
        GetResponseAsync(
            () => portfolioService.ImportPositionListAsync(request),
            result => new BaseResponse<LifePortfolioImportResponse> { Result = result });
}