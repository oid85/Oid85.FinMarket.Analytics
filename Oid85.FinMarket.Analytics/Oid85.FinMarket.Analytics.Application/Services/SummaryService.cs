using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services
{
    public class SummaryService : ISummaryService
    {
        public async Task<SummaryResponse> GetSummaryAsync(SummaryRequest request)
        {
            var response = new SummaryResponse();



            return response;
        }
    }
}
