using System.Text;

namespace OpenResearch.Api.Middleware
{
    /*
    
    This is basically only useful for debugging.
    To enable it, uncomment the following line in OpenResearch.Api/Program.cs:
    app.UseMiddleware<RequestBodyLogging>();
     
    */

    public class RequestBodyLogging
    {
        private readonly RequestDelegate _next;

        public RequestBodyLogging(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.ContentType == "application/json")
            {
                context.Request.EnableBuffering();

                var buffer = new byte[Convert.ToInt32(context.Request.ContentLength)];
                await context.Request.Body.ReadAsync(buffer, 0, buffer.Length);
                var requestBody = Encoding.UTF8.GetString(buffer);
                context.Request.Body.Seek(0, SeekOrigin.Begin);

                Console.WriteLine(requestBody);
            }

            // Call the next delegate/middleware in the pipeline
            await _next(context);
        }
    }
}
