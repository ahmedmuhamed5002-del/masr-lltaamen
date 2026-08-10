namespace MyInternProject.Middleware
{
    // middleware receive request 
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        // contect represent request and response 
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // بقول للطلب كمل طريقك 
                //افضل ماشي لحد ما توصل للcontroller
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = ex.Message
                });
            }
        }
    }
}

// asp.net builds PIPLIne 
// pipline orginzes Middlewares
// بايب لاين سلسله الخطوات اللي بيمشي فيها الطلب 
