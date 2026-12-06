using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Filters_Web_API.Filters
{
    //Resource filter, bir eylem yöntemi(action method) çalıştırılmadan önce ve sonra çalıştırılan bir filtredir.
    public class ResourceAPIFilter : IResourceFilter
    {
        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            Console.WriteLine("Resource filter başlangıç..");

            if (int.Parse(context.HttpContext.Request.RouteValues["id"].ToString()) <= 0)
            {
                context.HttpContext.Response.StatusCode = 400;
                context.Result = new Microsoft.AspNetCore.Mvc.JsonResult(new { statusCode = 400, message = "Geçersiz id değeri." });
            }
        }
        public void OnResourceExecuted(ResourceExecutedContext context)
        {
            Console.WriteLine("Resource Filter bitiş..");
        }
    }
}
