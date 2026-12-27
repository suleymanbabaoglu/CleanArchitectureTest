using CAT.API.ExceptionHandlers;

namespace CAT.API.Extensions
{
    public static class ExceptionHandlerExtensions
    {
        public static IServiceCollection AddExceptionHandlerExt(this IServiceCollection services)
        {
            services.AddExceptionHandler<CriciticalExceptionHandler>();
            services.AddExceptionHandler<GlobalExceptionHandler>();

            return services;
        }

        public static IApplicationBuilder UseExceptionHandlerExt(this IApplicationBuilder app)
        {
            app.UseExceptionHandler(x => { });

            return app;
        }
    }
}
