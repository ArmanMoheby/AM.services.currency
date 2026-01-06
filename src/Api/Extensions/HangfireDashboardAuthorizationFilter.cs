namespace PSM.Services.Currency.Api.Extensions
{
    using Hangfire.Dashboard;
    using Microsoft.AspNetCore.Http;

    public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            // اینجا شرط ساده برای ورود می‌ذاری؛ مثلاً چک کردن لاگین بودن:
            // اگر پروژه Identity داره می‌تونی از httpContext.User.Identity.IsAuthenticated استفاده کنی
           // if (httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated)
           // {
                // می‌تونی دسترسی رو به نقش خاص هم محدود کنی:
                // return httpContext.User.IsInRole("Admin");
                return true;
          //  }

         //   return false;
        }
    }

}
