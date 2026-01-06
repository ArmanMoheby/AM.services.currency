using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PSM.Services.Currency.Domain.Base;

namespace PSM.Services.Currency.Domain.Entities
{
    public class CurrencyRate : BaseEntity<long>, ICreatable, IEditable, IRemovable
    {
         public long CurrencyId { get; set; }
        public Currency Currency { get; set; } = default!;

        public string LivePrice { get; set; } = string.Empty;
        public string Change { get; set; } = string.Empty;
        public string Low { get; set; } = string.Empty;
        public string High { get; set; } = string.Empty;
        public string DateFa { get; set; } = string.Empty;
        public DateTime LastExecutedDateTime { get; set; } = DateTime.Now;

        public string CreatedBy { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
        public bool IsRemoved { get; set; }
        public string? RemovedBy { get; set; }
        public DateTime? RemovedOn { get; set; }
    }
}
