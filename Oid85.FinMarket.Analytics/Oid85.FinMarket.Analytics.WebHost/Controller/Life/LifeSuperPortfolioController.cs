using Microsoft.AspNetCore.Mvc;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Core;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.WebHost.Controller.Base;

namespace Oid85.FinMarket.Analytics.WebHost.Controller.Life;

/// <summary>
/// Реальный портфель (общий)
/// </summary>
[Route("api/life-super-portfolio")]
[ApiController]
public class LifeSuperPortfolioController(
    ILifeSuperPortfolioService portfolioService)
    : BaseController
{
    /// <summary>
    /// Общий портфель
    /// </summary>
    [HttpPost("position/list")]
    [ProducesResponseType(typeof(BaseResponse<LifeSuperPortfolioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<LifeSuperPortfolioResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<LifeSuperPortfolioResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetPositionListAsync(
        [FromBody] LifeSuperPortfolioRequest request) =>
        GetResponseAsync(
            () => portfolioService.GetLifeSuperPortfolioAsync(request),
            result => new BaseResponse<LifeSuperPortfolioResponse> { Result = result });

    /// <summary>
    /// Редактирование
    /// </summary>
    [HttpPost("position/edit")]
    [ProducesResponseType(typeof(BaseResponse<LifeSuperPortfolioUpdateWeightResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<LifeSuperPortfolioUpdateWeightResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<LifeSuperPortfolioUpdateWeightResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> UpdateWeightAsync(
        [FromBody] LifeSuperPortfolioUpdateWeightRequest request) =>
        GetResponseAsync(
            () => portfolioService.UpdateWeightAsync(request),
            result => new BaseResponse<LifeSuperPortfolioUpdateWeightResponse> { Result = result });

    /// <summary>
    /// Сохранить суммы
    /// </summary>
    [HttpPost("save-money")]
    public async Task<IActionResult> SaveMoneyAsync()
    {
        await portfolioService.SaveMoneyAsync();
        return Ok();
    }
}