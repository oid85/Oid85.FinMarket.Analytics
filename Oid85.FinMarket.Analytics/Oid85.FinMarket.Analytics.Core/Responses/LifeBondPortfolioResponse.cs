using Oid85.FinMarket.Analytics.Common.KnownConstants;

namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class LifeBondPortfolioResponse
    {
        public double TotalSum { get; set; } = 0.0;
        public double Money { get; set; } = 0.0;
        public List<LifeBondEmitentPosition> EmitentPositions { get; set; } = [];        
        public MoneyStatistics MoneyStatistics { get; set; } = new();
    }

    /// <summary>
    /// Эмитенты
    /// </summary>
    public class LifeBondEmitentPosition
    {
        /// <summary>
        /// Порядковый номер
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Наименование эмитента
        /// </summary>
        public string EmitentName { get; set; } = string.Empty;

        /// <summary>
        /// Кредитный рейтинг эмитента
        /// </summary>
        public string Rating { get; set; } = string.Empty;

        /// <summary>
        /// Сектор
        /// </summary>
        public string Sector { get; set; } = string.Empty;

        /// <summary>
        /// Стоимость позиции (life)
        /// </summary>
        public double LifeCost { get; set; }

        /// <summary>
        /// Доля (расч.)
        /// </summary>
        public double LifePercent { get; set; }

        /// <summary>
        /// Цвет
        /// </summary>
        public string ColorFill { get; set; } = string.Empty;

        /// <summary>
        /// Облигации
        /// </summary>
        public List<LifeBondPosition> BondPositions { get; set; } = [];
    }

    public class LifeBondPosition
    {
        /// <summary>
        /// Порядковый номер
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Тикер
        /// </summary>
        public string Ticker { get; set; } = string.Empty;

        /// <summary>
        /// Наименование
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Стоимость позиции (life)
        /// </summary>
        public double LifeCost { get; set; }

        /// <summary>
        /// Размер (life)
        /// </summary>
        public double LifeSize { get; set; }

        /// <summary>
        /// Цвет
        /// </summary>
        public string ColorFill { get; set; } = string.Empty;
    }
}
