
namespace PSM.Services.Currency.SharedModel.Dtos
{

    public class CurrencyRowDto
    {   public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public string LivePrice { get; set; } = string.Empty;
        public string Change { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Low { get; set; } = string.Empty;
        public string High { get; set; } = string.Empty;
        public string DateFa { get; set; } = string.Empty;
        public DateTime LastExecutedDateTime { get; set; }
    }
}
