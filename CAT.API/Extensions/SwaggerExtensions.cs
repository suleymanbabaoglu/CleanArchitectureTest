namespace CAT.API.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerExt(this IServiceCollection services)
        {
            services.AddOpenApi();
            services.AddSwaggerGen();
            return services;
        }

        public static IApplicationBuilder UseSwaggerExt(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            
            return app;
        }
    }
}
