using System.Linq.Expressions;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Oid85.FinMarket.Analytics.Application.Factories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Factories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Application.Services;
using Oid85.FinMarket.Analytics.Application.Services.Life;

namespace Oid85.FinMarket.Analytics.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static void ConfigureApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IDataService, DataService>();
        services.AddScoped<IDataServiceV2, DataServiceV2>();
        services.AddScoped<IFundamentalDataService, FundamentalDataService>();
        services.AddScoped<ITrendDynamicService, TrendDynamicService>();
        services.AddScoped<IWeekTrendDynamicService, WeekTrendDynamicService>();
		services.AddScoped<ICompareBenchmarkService, CompareBenchmarkService>();
        services.AddScoped<ISummaryService, SummaryService>();
        services.AddScoped<IInstrumentService, InstrumentService>();
        services.AddScoped<IFundamentalService, FundamentalService>();
        services.AddScoped<IFundamentalServiceV2, FundamentalServiceV2>();
        services.AddScoped<IFundamentalScoreService, FundamentalScoreService>();
        services.AddScoped<IMacroService, MacroService>();
        services.AddScoped<IPortfolioBacktestService, PortfolioBacktestService>();
        services.AddScoped<IFundamentalParameterRatioService, FundamentalParameterRatioService>();
        services.AddScoped<IBlogService, BlogService>();
        services.AddTransient<IJobService, JobService>();

        services.AddScoped<IBondLifePortfolioService, BondLifePortfolioService>();
        services.AddScoped<IThreeEtfLifePortfolioService, ThreeEtfLifePortfolioService>();
        services.AddScoped<ISevenEtfLifePortfolioService, SevenEtfLifePortfolioService>();
        services.AddScoped<IShareLifePortfolioService, ShareLifePortfolioService>();
        services.AddScoped<IShareMomentumLifePortfolioService, ShareMomentumLifePortfolioService>();
        services.AddScoped<IShareFollowTrendLifePortfolioService, ShareFollowTrendLifePortfolioService>();
        services.AddScoped<IEtfFollowTrendLifePortfolioService, EtfFollowTrendLifePortfolioService>();
        services.AddScoped<ILifeSuperPortfolioService, LifeSuperPortfolioService>();

        services.AddScoped<IAnalyseParameterFactory, AnalyseParameterFactory>();
    }

    public static async Task RegisterHangfireJobs(
    this IHost host,
    IConfiguration configuration)
    {
        var scopeFactory = host.Services.GetRequiredService<IServiceScopeFactory>();
        await using var scope = scopeFactory.CreateAsyncScope();
        var jobService = scope.ServiceProvider.GetRequiredService<IJobService>();

        RegisterJob("SyncInstruments", () => jobService.SyncInstrumentsAsync());
        RegisterJob("SaveMoney", () => jobService.SaveMoneyAsync());

        void RegisterJob(string configurationSection, Expression<Func<Task>> methodCall)
        {
            bool enable = configuration.GetValue<bool>($"Hangfire:{configurationSection}:Enable");
            string jobId = configuration.GetValue<string>($"Hangfire:{configurationSection}:JobId")!;
            string cron = configuration.GetValue<string>($"Hangfire:{configurationSection}:Cron")!;

            if (enable)
                RecurringJob.AddOrUpdate(jobId, methodCall, cron);
        }
    }
}