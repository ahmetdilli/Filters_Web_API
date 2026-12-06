using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters_Web_API.Filters
{
    // Bu, IExceptionFilter arayüzünü uygulayan özel bir istisna filtresidir(exception filter).
    public class GlobalExceptionAPIFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var exception = context.Exception;

            var errorResponse = new
            {
                statusCode = 500,
                message = "Genel Bir hata oluştu.",
                details = exception.Message
            };
            context.Result = new JsonResult(errorResponse)
            {
                StatusCode = 500
            };

            //Bundan sonraki işlemlerin yapılmaması için ExceptionHandled özelliğini true yapıyoruz.
            context.ExceptionHandled = true;
        }
    }
}
