using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Psm.Core.Exceptions;
using PSM.Services.Currency.Api.Extensions;

namespace PSM.Services.Currency.Api.Middlewares;

internal sealed class ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger)
    : IMiddleware, IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case DbUpdateException { InnerException: SqlException sqlEx }:
                var message = sqlEx.Number switch
                {
                    547 => "خطا: مقدار وارد شده با کلید خارجی مطابقت ندارد (Foreign Key Violation).",
                    2627 => "خطا: رکورد تکراری است (Unique Constraint Violation).",
                    2601 => "خطا: ایندکس یونیک تکراری است (Duplicate Key Row Violation).",
                    1205 => "خطا: توقف به علت Deadlock در دیتابیس.",
                    18456 => "خطا: عدم دسترسی یا لاگین ناموفق به دیتابیس.",
                    4060 => "خطا: عدم امکان اتصال به دیتابیس مشخص شده.",
                    8152 => "خطا: طول داده وارد شده بیشتر از ظرفیت ستون است.",
                    _ => sqlEx.Number.ToString()
                };
                await httpContext.WriteToResponseAsync($"{exception.Message} Sql Error Code:{message}", HttpStatusCode.Conflict);
                return true;
            case NotFoundException notFoundException:
                await httpContext.WriteToResponseAsync(exception.Message, notFoundException.HttpStatusCode);
                return true;
            case BadRequestException badRequestException:
                await httpContext.WriteToResponseAsync(exception.Message, HttpStatusCode.BadRequest,
                    badRequestException.ValidationErrors);
                return true;
            case BaseException baseException:
                await httpContext.WriteToResponseAsync(exception.Message, baseException.HttpStatusCode);
                return true;
        }

        logger.LogCritical(exception, "error while calling endpoint : {RequestPath}", httpContext.Request.Path);
        await httpContext.WriteToResponseAsync("خطایی رخ داد !");
        return true;
    }



    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception e)
        {
            await TryHandleAsync(context, e, context.RequestAborted);
        }
    }
}