
using Psm.Core.Paging;
using PSM.Services.Currency.SharedModel.Dtos;

namespace PSM.Services.Currency.Application.Interfaces
{
    public interface ICurrencyTableService
    {
        Task<PaginatedList<CurrencyRowDto>> GetAllAsync(
        string? search,
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default);
        Task<CurrencyRowDto?> GetOne(long id, CancellationToken cancellationToken);

        Task<bool> AddRangeFavoriteAsync(List<long> ids, CancellationToken cancellationToken);
        Task<List<FavoriteCurrencyDto>> GetAllFavoriteCurrencyWithUserIdAsync(CancellationToken cancellationToken);
        Task<bool> UpdateAllFavoriteCurrencyWithUserIdAsync(List<long> ids, CancellationToken cancellationToken);
        Task<bool> DeleteFavoriteCurrencyWithUserIdAsync(long id, CancellationToken cancellationToken);
    }
}
