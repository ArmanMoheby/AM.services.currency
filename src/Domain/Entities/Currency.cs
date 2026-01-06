using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PSM.Services.Currency.Domain.Base;

namespace PSM.Services.Currency.Domain.Entities
{
    public class Currency : BaseEntity<long>, ICreatable, IEditable, IRemovable
    {
        public string Code { get; set; } = string.Empty; // مثل USD, EUR, IRR
        public string Title { get; set; } = string.Empty; // مثل "دلار آمریکا"
        public string Symbol { get; set; } = string.Empty; // مثل "$"

        public ICollection<CurrencyRate> Rates { get; set; } = new List<CurrencyRate>();


        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
        public bool IsRemoved { get; set; }
        public string? RemovedBy { get; set; }
        public DateTime? RemovedOn { get; set; }
    }
}
