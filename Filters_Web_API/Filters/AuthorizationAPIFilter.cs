using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters_Web_API.Filters
{
    //Bu, IAuthorizationFilter özelliklerini uygulayan özel bir yetkilendirme filtresidir(yetkilendirme filtresi).
    public class AuthorizationAPIFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (context.HttpContext.Request.Headers["X-api-key"] != "123456")
            {
                context.HttpContext.Response.StatusCode = 401;
                context.Result = new JsonResult(new { statusCode = 401,
                    message = "Kimlik doğrulama başarısız oldu. Geçersiz API anahtarı." });
            }
        }
    }
}
