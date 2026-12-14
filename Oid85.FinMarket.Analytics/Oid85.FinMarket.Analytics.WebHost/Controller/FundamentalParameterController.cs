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
[Route("api/fundamental-parameters")]
[ApiController]
public class FundamentalParameterController(
    IFundamentalService fundamentalParameterService)
    : BaseController
{
    /// <summary>
    /// Получить фундаментальные параметры
    /// </summary>
    [HttpPost("list")]
    [ProducesResponseType(typeof(BaseResponse<AnalyticFundamentalParameterListResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<AnalyticFundamentalParameterListResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<AnalyticFundamentalParameterListResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetAnalyticFundamentalParameterListAsync(
        [FromBody] AnalyticFundamentalParameterListRequest request) =>
        GetResponseAsync(
            () => fundamentalParameterService.GetFundamentalParameterListAsync(request),
            result => new BaseResponse<AnalyticFundamentalParameterListResponse> { Result = result });

    /// <summary>
    /// Получить рейтинг по фундаментальным данным
    /// </summary>
    [HttpPost("rating/list")]
    [ProducesResponseType(typeof(BaseResponse<FundamentalRatingListResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalRatingListResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalRatingListResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetAnalyticFundamentalRatingListAsync(
        [FromBody] FundamentalRatingListRequest request) =>
        GetResponseAsync(
            () => fundamentalParameterService.GetFundamentalRatingListAsync(request),
            result => new BaseResponse<FundamentalRatingListResponse> { Result = result });

    /// <summary>
    /// Получить данные по дивидендам
    /// </summary>
    [HttpPost("dividend/list")]
    [ProducesResponseType(typeof(BaseResponse<DividendListResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<DividendListResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<DividendListResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetDividendListAsync(
        [FromBody] DividendListRequest request) =>
        GetResponseAsync(
            () => fundamentalParameterService.GetDividendListAsync(request),
            result => new BaseResponse<DividendListResponse> { Result = result });

    /// <summary>
    /// Получить рейтинг по фундаментальным данным
    /// </summary>
    [HttpPost("rating-short/list")]
    [ProducesResponseType(typeof(BaseResponse<FundamentalRatingShortListResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalRatingShortListResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalRatingShortListResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetAnalyticFundamentalRatingShortListAsync(
        [FromBody] FundamentalRatingShortListRequest request) =>
        GetResponseAsync(
            () => fundamentalParameterService.GetFundamentalRatingShortListAsync(request),
            result => new BaseResponse<FundamentalRatingShortListResponse> { Result = result });

    /// <summary>
    /// Создать или изменить фундаментальный параметр
    /// </summary>
    [HttpPost("create-or-update")]
    [ProducesResponseType(typeof(BaseResponse<CreateOrUpdateAnalyticFundamentalParameterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<CreateOrUpdateAnalyticFundamentalParameterResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<CreateOrUpdateAnalyticFundamentalParameterResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> CreateOrUpdateAnalyticFundamentalParameterAsync(
        [FromBody] CreateOrUpdateAnalyticFundamentalParameterRequest request) =>
        GetResponseAsync(
            () => fundamentalParameterService.CreateOrUpdateFundamentalParameterAsync(request),
            result => new BaseResponse<CreateOrUpdateAnalyticFundamentalParameterResponse> { Result = result });

    /// <summary>
    /// Удалить фундаментальный параметр
    /// </summary>
    [HttpPost("delete")]
    [ProducesResponseType(typeof(BaseResponse<DeleteAnalyticFundamentalParameterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<DeleteAnalyticFundamentalParameterResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<DeleteAnalyticFundamentalParameterResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> DeleteAnalyticFundamentalParameterAsync(
        [FromBody] DeleteAnalyticFundamentalParameterRequest request) =>
        GetResponseAsync(
            () => fundamentalParameterService.DeleteFundamentalParameterAsync(request),
            result => new BaseResponse<DeleteAnalyticFundamentalParameterResponse> { Result = result });

    /// <summary>
    /// Получить фундаментальные параметры по сектору
    /// </summary>
    [HttpPost("sector")]
    [ProducesResponseType(typeof(BaseResponse<FundamentalBySectorResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalBySectorResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalBySectorResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetFundamentalBySectorAsync(
        [FromBody] FundamentalBySectorRequest request) =>
        GetResponseAsync(
            () => fundamentalParameterService.GetFundamentalBySectorAsync(request),
            result => new BaseResponse<FundamentalBySectorResponse> { Result = result });

    /// <summary>
    /// Получить фундаментальные параметры по компании
    /// </summary>
    [HttpPost("company")]
    [ProducesResponseType(typeof(BaseResponse<FundamentalByCompanyResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalByCompanyResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(BaseResponse<FundamentalByCompanyResponse>), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> GetFundamentalByCompanyAsync(
        [FromBody] FundamentalByCompanyRequest request) =>
        GetResponseAsync(
            () => fundamentalParameterService.GetFundamentalByCompanyAsync(request),
            result => new BaseResponse<FundamentalByCompanyResponse> { Result = result });
}