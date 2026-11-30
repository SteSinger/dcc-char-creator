using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace DccCharCreator.web
{
    public class CounterMiddleware
    {
        private static long _count = 0;

        private readonly RequestDelegate _next;

        private static readonly string CounterFile = "counter.txt";

        static CounterMiddleware()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                CounterFile = "/app/persisted/" + CounterFile;
            }

            if (File.Exists(CounterFile))
            {
                var lastLine = File.ReadLines(CounterFile).Last();
                _count = int.Parse(lastLine);
            }
        }

        public CounterMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.Value != null && context.Request.Path.Value.Contains("Character"))
            {
                Interlocked.Increment(ref _count);
                context.Items["count"] = _count;

                try
                {
                    if (_count % 100 == 0)
                        await File.WriteAllLinesAsync(CounterFile, [_count.ToString()]);
                    else
                        await File.AppendAllLinesAsync(CounterFile, [_count.ToString()]);
                }
                catch
                {
                    // ignored
                }
            }
            
            // Call the next delegate/middleware in the pipeline
            await _next(context);
        }
    }
}
