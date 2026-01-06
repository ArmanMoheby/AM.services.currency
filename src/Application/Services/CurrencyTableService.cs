using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Psm.Core.Exceptions;
using Psm.Core.Paging;
using PSM.Services.Currency.Application.Contracts;
using PSM.Services.Currency.Application.Interfaces;
using PSM.Services.Currency.Domain.Entities;
using PSM.Services.Currency.SharedModel.Dtos;

namespace PSM.Services.Currency.Application.Services;

public sealed class CurrencyTableService(
    IAppDbContext dbContext,
    ICurrentUserService currentUser
) : ICurrencyTableService
{

    public async Task<PaginatedList<CurrencyRowDto>> GetAllAsync(
        string? search,
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = dbContext.Set<Domain.Entities.Currency>().Where(x => !string.IsNullOrWhiteSpace(x.Title))
            .AsNoTracking();
        // فیلتر جستجو (اختیاری)
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x =>
                x.Title.Contains(search) ||
                x.Code.Contains(search) ||
                x.Symbol.Contains(search));
        }
        query = query.OrderByDescending(x => x.Id);

        var totalCount = await query.CountAsync(ct);
        var totalPages = totalCount == 0
            ? 1
            : (int)Math.Ceiling(totalCount / (double)pageSize);
        var currentPage = Math.Clamp(page, 1, totalPages);
        var items = await query
           .Skip((currentPage - 1) * pageSize)
           .Take(pageSize)
           .Select(x => new CurrencyRowDto
           {
               Id = x.Id,
               Title = x.Title,
               Symbol = x.Symbol,
               LivePrice = x.Rates
                   .OrderByDescending(r => r.LastExecutedDateTime)
                   .Select(r => r.LivePrice)
                   .FirstOrDefault() ?? "0",
               Change = x.Rates
                   .OrderByDescending(r => r.LastExecutedDateTime)
                   .Select(r => r.Change)
                   .FirstOrDefault() ?? "0",
           })
           .ToListAsync(ct);
        var pagination = new PaginationDto(currentPage, pageSize, totalCount);
        return new PaginatedList<CurrencyRowDto>(items, pagination);
    }
    public async Task<CurrencyRowDto?> GetOne(long id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Set<Domain.Entities.Currency>()
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CurrencyRowDto
            {
                Id = c.Id,
                Title = c.Title,
                Symbol = c.Symbol,
                Code = c.Code,
                LivePrice = c.Rates.OrderByDescending(r => r.LastExecutedDateTime).Select(r => r.LivePrice).FirstOrDefault() ?? "0",
                Change = c.Rates.OrderByDescending(r => r.LastExecutedDateTime).Select(r => r.Change).FirstOrDefault() ?? "0",
                Low = c.Rates.OrderByDescending(r => r.LastExecutedDateTime).Select(r => r.Low).FirstOrDefault() ?? "0",
                High = c.Rates.OrderByDescending(r => r.LastExecutedDateTime).Select(r => r.High).FirstOrDefault() ?? "0",
                DateFa = c.Rates.OrderByDescending(r => r.LastExecutedDateTime).Select(r => r.DateFa).FirstOrDefault() ?? "-",
                LastExecutedDateTime = c.Rates.OrderByDescending(r => r.LastExecutedDateTime).Select(r => r.LastExecutedDateTime).FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<bool> AddRangeFavoriteAsync(List<long> ids, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new NotFoundException("UserId is null");

        if (ids is null || ids.Count == 0)
            return true;

        var distinctIds = ids.Distinct().ToArray();

        var existingCurrencyIds = await dbContext.Set<Domain.Entities.Currency>()
           .AsNoTracking()
           .Where(c => distinctIds.Contains(c.Id))
           .Select(c => c.Id)
           .ToListAsync(cancellationToken);

        if (existingCurrencyIds.Count == 0)
            throw new NotFoundException("Not Found CurrencyIds");

        var alreadyFavIds = await dbContext.Set<FavoriteCurrency>()
           .AsNoTracking()
           .Where(f => f.UserId == currentUser.UserId && existingCurrencyIds.Contains(f.CurrencyId))
           .Select(f => f.CurrencyId)
           .ToListAsync(cancellationToken);

        var toInsertIds = existingCurrencyIds.Except(alreadyFavIds).ToList();
        if (toInsertIds.Count == 0) return true;

        var favorites = toInsertIds.Select(cid => new FavoriteCurrency
        {
            CurrencyId = cid,
            UserId = currentUser.UserId
        });

        await dbContext.Set<FavoriteCurrency>().AddRangeAsync(favorites, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<FavoriteCurrencyDto>> GetAllFavoriteCurrencyWithUserIdAsync(CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null)
            throw new NotFoundException("UserId is null");

        var query = dbContext.Set<FavoriteCurrency>()
           .AsNoTracking()
           .Where(f => f.UserId == currentUser.UserId)
           .Select(f => new FavoriteCurrencyDto
           {
               CurrencyId = f.CurrencyId,
               UserId = f.UserId,
               Title = f.Currency.Title,
               Code = f.Currency.Code,
               Symbol = f.Currency.Symbol,
               LivePrice = f.Currency.Rates
                   .OrderByDescending(r => r.LastExecutedDateTime)
                   .Select(r => r.LivePrice)
                   .FirstOrDefault() ?? "0",
               Change = f.Currency.Rates
                   .OrderByDescending(r => r.LastExecutedDateTime)
                   .Select(r => r.Change)
                   .FirstOrDefault() ?? "0"
           });

        return await query.ToListAsync(cancellationToken);
    }


    public async Task<bool> UpdateAllFavoriteCurrencyWithUserIdAsync(List<long> ids, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new NotFoundException("UserId is null");

        // حذف سریع همه علاقه‌مندی‌های کاربر (EF Core 7+)
        await dbContext.Set<FavoriteCurrency>()
            .Where(f => f.UserId == currentUser.UserId)
            .ExecuteDeleteAsync(cancellationToken);

        // حالا اضافه کن (SaveChanges داخل AddRangeFavorite هست)
        return await AddRangeFavoriteAsync(ids, cancellationToken);
    }

    public async Task<bool> DeleteFavoriteCurrencyWithUserIdAsync(long id, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new NotFoundException("UserId is null");

        // EF Core 7+ حذف مستقیم
        await dbContext.Set<FavoriteCurrency>()
            .Where(f => f.UserId == currentUser.UserId && f.CurrencyId == id)
            .ExecuteDeleteAsync(cancellationToken);

        return true;
    }

}
