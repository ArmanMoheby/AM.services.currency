using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSM.Services.Currency.SharedModel.Dtos
{
    public class FavoriteCurrencyDto
    {
        public long CurrencyId { get; set; }
        public string UserId { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public string LivePrice { get; set; } = string.Empty;
        public string Change { get; set; } = string.Empty;
    }
}
