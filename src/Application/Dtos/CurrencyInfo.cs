using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSM.Services.Currency.Application.Dtos
{
    public class CurrencyInfo
    {
        public string Key { get; set; } = default!;
        public string Price { get; set; } = default!;
        public string High { get; set; } = default!;
        public string Low { get; set; } = default!;
        public string Change { get; set; } = default!;
        public decimal ChangePercent { get; set; }
        public string ChangeType { get; set; } = default!;
        public string DateFa { get; set; } = default!;
        public string DateEn { get; set; } = default!;
        public string DateG { get; set; } = default!;
        public DateTime? Timestamp { get; set; }
    }
}
