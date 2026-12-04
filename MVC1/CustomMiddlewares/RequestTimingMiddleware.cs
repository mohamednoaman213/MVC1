using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace MVC1.CustomMiddlewares
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;
        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next=next;
        }
        public async Task InvokeAsync(HttpContext context )
        {
            var stopwatch= Stopwatch.StartNew();
             
            Console.WriteLine("stop watch Started");
            await _next.Invoke(context);
            stopwatch.Stop();
            Console.WriteLine($"takentime {stopwatch.ElapsedMilliseconds}ms");
        }
    }
}
