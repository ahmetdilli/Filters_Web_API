using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters_Web_API.Filters
{
    // Bu, IResultFilter arayüzünü uygulayan özel bir sonuç filtresidir(result filter).
    public class WrapResultAPIFilter : IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is ObjectResult result)
            {
                var resultWrappedResponse = new
                {
                    statusCode = result.StatusCode,
                    message = "İşlem başarılı.",
                    data = result.Value
                };

                context.Result = new JsonResult(resultWrappedResponse);
            }
        }
        public void OnResultExecuted(ResultExecutedContext context)
        {
            Console.WriteLine("İşlem sonucu icin yanit oluşturuldu..");
        }
    }
}
