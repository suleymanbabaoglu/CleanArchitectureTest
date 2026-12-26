namespace CAT.API.Extensions
{
    public static class ConfigurePipelineExt
    {
        public static IApplicationBuilder UseConfigurePipelineExt(this WebApplication app)
        {
            app.UseExceptionHandlerExt();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerExt();
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            return app;
        }
    }
}
