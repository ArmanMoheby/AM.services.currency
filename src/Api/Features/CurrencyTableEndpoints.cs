using Microsoft.AspNetCore.Mvc;
using Psm.Core.Extensions;
using Psm.Core.Paging;
using Psm.Core.Response;
using Psm.Packages.FluentValidation.Extensions;
using Psm.Services.Identity.Authorization.Constants;
using PSM.Services.Currency.Api.BackgroundJob;
using PSM.Services.Currency.Api.Contracts;
using PSM.Services.Currency.Api.Extensions;
using PSM.Services.Currency.Application.Interfaces;
using PSM.Services.Currency.SharedModel.Dtos;

namespace PSM.Services.Currency.Api.Features;

public class CurrencyTable : IModule
{
    public IEndpointRouteBuilder RegisterEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/CurrencyTable")
            .WithTags("CurrencyTable")
            .WithName("CurrencyTable")
            .AddGroupDisplayName("CurrencyTable", "سرویس جدول نرخ ارز")
            .MapToApiVersion(1);

        group.MapGet("/GetAll",
              async Task<ApiResponse<PaginatedList<CurrencyRowDto>>> (
                  [AsParameters] SearchData pageData,
                  [FromServices] ICurrencyTableService service,
                  CancellationToken cancellationToken) =>
              {
                  var result = await service.GetAllAsync(pageData.SearchText, pageData.PageIndex ?? 1, pageData.PageSize ?? 10, cancellationToken);
                  return ApiResponse<PaginatedList<CurrencyRowDto>>.Success(result);
              })
          .WithName("GetAllCurrencyTable")
          .WithDisplayName("لیست جدول ارز")
          .WithSummary("دریافت لیست نرخ ارزها (صفحه‌بندی شده)")
          .WithDescription("این متد لیست نرخ ارزها را با پشتیبانی از صفحه‌بندی و جستجو برمی‌گرداند.")
          .Produces<ApiResponse<PaginatedList<CurrencyRowDto>>>()
          .Produces<ApiResponse>(StatusCodes.Status400BadRequest)
          .Produces<ApiResponse>(StatusCodes.Status500InternalServerError)
          .AddFluentValidationFilters();


        group.MapGet("/GetOne/{id:long}",
                async Task<ApiResponse<CurrencyRowDto>> (
                    [FromRoute] long id,
                    [FromServices] ICurrencyTableService service,
                    CancellationToken cancellationToken) =>
                {
                    var result = await service.GetOne(id, cancellationToken);
                    return ApiResponse<CurrencyRowDto>.Success(result);
                })
            .WithName("GetOneCurrencyTable")
            .WithDisplayName("جزییات ردیف ارز")
            .WithSummary("دریافت یک ردیف جدول ارز بر اساس شناسه")
            .WithDescription("این متد اطلاعات یک ردیف مشخص از جدول ارز را بر اساس id برمی‌گرداند.")
            .Produces<ApiResponse<CurrencyRowDto>>()
            .Produces<ApiResponse>(StatusCodes.Status404NotFound)
            .Produces<ApiResponse>(StatusCodes.Status500InternalServerError);

        group.MapPost("/AddRangeFavorite",
               async Task<ApiResponse<bool>> (
                   [FromBody] List<long> ids,
                   [FromServices] ICurrencyTableService service,
                   CancellationToken cancellationToken) =>
               {
                   var result = await service.AddRangeFavoriteAsync(ids, cancellationToken);
                   return ApiResponse<bool>.Success(result);
               })
           .WithName("AddRangeFavorite")
           .WithDisplayName("افزودن چند ارز به علاقه‌مندی‌ها")
           .WithSummary("ثبت علاقه‌مندی‌های جدید برای کاربر جاری")
           .WithDescription("این متد چند شناسه ارز را به لیست علاقه‌مندی‌های کاربر جاری اضافه می‌کند.")
           .Produces<ApiResponse<bool>>()
           .Produces<ApiResponse>(StatusCodes.Status400BadRequest)
           .Produces<ApiResponse>(StatusCodes.Status500InternalServerError)
           .AddFluentValidationFilters()
           .RequireAuthorization(PermissionConstants.DynamicPermission);

        group.MapGet("/GetAllFavoriteCurrencyWithUserIdAsync",
               async Task<ApiResponse<List<FavoriteCurrencyDto>>> (
                   [FromServices] ICurrencyTableService service,
                   CancellationToken cancellationToken) =>
               {
                   var result = await service.GetAllFavoriteCurrencyWithUserIdAsync(cancellationToken);
                   return ApiResponse<List<FavoriteCurrencyDto>>.Success(result);
               })
           .WithName("GetAllFavoriteCurrencyWithUserIdAsync")
           .WithDisplayName("لیست ارزهای علاقه‌مندی کاربر")
           .WithSummary("دریافت همه ارزهای علاقه‌مندی کاربر جاری")
           .WithDescription("این متد لیست علاقه‌مندی‌های کاربر جاری را برمی‌گرداند.")
           .Produces<ApiResponse<List<FavoriteCurrencyDto>>>()
           .Produces<ApiResponse>(StatusCodes.Status500InternalServerError)
           .RequireAuthorization(PermissionConstants.DynamicPermission);

        group.MapPut("/UpdateAllFavoriteCurrencyWithUserIdAsync",
               async Task<ApiResponse<bool>> (
                   [FromBody] List<long> ids,
                   [FromServices] ICurrencyTableService service,
                   CancellationToken cancellationToken) =>
               {
                   var result = await service.UpdateAllFavoriteCurrencyWithUserIdAsync(ids, cancellationToken);
                   return ApiResponse<bool>.Success(result);
               })
           .WithName("UpdateAllFavoriteCurrencyWithUserIdAsync")
           .WithDisplayName("بروزرسانی علاقه‌مندی‌های کاربر")
           .WithSummary("جایگزینی کامل لیست علاقه‌مندی‌های کاربر جاری")
           .WithDescription("این متد لیست علاقه‌مندی‌های کاربر جاری را به صورت کامل با ids ارسال‌شده جایگزین می‌کند.")
           .Produces<ApiResponse<bool>>()
           .Produces<ApiResponse>(StatusCodes.Status400BadRequest)
           .Produces<ApiResponse>(StatusCodes.Status500InternalServerError)
           .AddFluentValidationFilters()
           .RequireAuthorization(PermissionConstants.DynamicPermission);

        group.MapDelete("/DeleteFavoriteCurrencyWithUserIdAsync/{id:long}",
               async Task<ApiResponse<bool>> (
                   [FromRoute] long id,
                   [FromServices] ICurrencyTableService service,
                   CancellationToken cancellationToken) =>
               {
                   var result = await service.DeleteFavoriteCurrencyWithUserIdAsync(id, cancellationToken);
                   return ApiResponse<bool>.Success(result);
               })
           .WithName("DeleteFavoriteCurrencyWithUserIdAsync")
           .WithDisplayName("حذف ارز از علاقه‌مندی‌ها")
           .WithSummary("حذف یک ارز از علاقه‌مندی‌های کاربر جاری")
           .WithDescription("این متد یک مورد از علاقه‌مندی‌های کاربر جاری را بر اساس id حذف می‌کند.")
           .Produces<ApiResponse<bool>>()
           .Produces<ApiResponse>(StatusCodes.Status404NotFound)
           .Produces<ApiResponse>(StatusCodes.Status500InternalServerError)
           .RequireAuthorization(PermissionConstants.DynamicPermission);

        group.MapGet("/FetchAllCurrency",
               async Task<ApiResponse<bool>> (
                   [FromServices] ICurrencyTableJobService service,
                   CancellationToken cancellationToken) =>
               {
                   var result = await service.FetchAll(cancellationToken);
                   return ApiResponse<bool>.Success(result);
               })
           .WithName("FetchAllCurrency")
           .WithDisplayName("دریافت و بروزرسانی نرخ ارزها")
           .WithSummary("اجرای دستی فرآیند Fetch نرخ ارزها")
           .WithDescription("این متد فرآیند دریافت/بروزرسانی نرخ ارزها را به صورت دستی اجرا می‌کند (برای تست یا اجرا توسط ادمین).")
           .Produces<ApiResponse<bool>>()
           .Produces<ApiResponse>(StatusCodes.Status500InternalServerError);

        group.MapPost("/notify",
               ([FromServices] HealthWebhook healthWebhook) =>
               {
                   _ = Task.Run(async () => await healthWebhook.HealthNotifier());
                   return Task.CompletedTask;
               })
           .WithName("NotifyHealthStatus")
           .Produces<ApiResponse>()
           .ExcludeFromDescription()
           .ProducesProblem(StatusCodes.Status500InternalServerError);

        return group;
    }
}
