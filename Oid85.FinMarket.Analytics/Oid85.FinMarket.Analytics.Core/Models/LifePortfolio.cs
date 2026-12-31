namespace Oid85.FinMarket.Analytics.Core.Models
{
    public class LifePortfolio
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string BrokerName { get; set; }
        public string Description { get; set; }
        public double? Weight { get; set; }
        public string Type { get; set; }
    }
}
