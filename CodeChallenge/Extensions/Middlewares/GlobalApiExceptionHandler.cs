namespace CodeChallenge.Extensions.Middlewares
{
    public class GlobalApiExceptionHandler
    {
        private readonly RequestDelegate _next;

        public GlobalApiExceptionHandler(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await context.Response.WriteAsync("Something went wrong.");
            }
        }
    }
}
