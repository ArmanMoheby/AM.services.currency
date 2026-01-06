using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PSM.Services.Currency.Domain.Base;

namespace PSM.Services.Currency.Domain.Entities
{
    public class FavoriteCurrency :BaseEntity<long> ,ICreatable,IEditable,IRemovable
    {
        public long CurrencyId { get; set; }
        public Currency Currency { get; set; } = null!;

        public string UserId { get; set; } = null!;
        public string CreatedBy { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
        public bool IsRemoved { get; set; }
        public string? RemovedBy { get; set; }
        public DateTime? RemovedOn { get; set; }
    }
}
