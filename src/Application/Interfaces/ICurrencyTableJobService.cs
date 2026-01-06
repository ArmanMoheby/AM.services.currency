using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSM.Services.Currency.Application.Interfaces
{
    public interface ICurrencyTableJobService
    {
        Task<bool> FetchAll(CancellationToken cancellationToken = default);

    }
}
