using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Diagnostics;

namespace Filters_Web_API.Filters
{
    // Bu, IActionFilter arayüzünü uygulayan özel bir eylem filtresidir(action filter).
    // Bir eylem yönteminin(action method) yürütülme süresini ölçer ve bunu konsola kaydeder.
    public class ActionAPIFilter : IActionFilter
    {
        private Stopwatch _stopwatch = new Stopwatch();
        public void OnActionExecuting(ActionExecutingContext context)
        {
            Console.WriteLine("ActionFilter başladı.. "+context.ActionDescriptor.DisplayName);

            _stopwatch.Start();
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
            Console.WriteLine("ActionFilter Bitti.. Süre: "+_stopwatch.ElapsedMilliseconds);
        }
    }
}
