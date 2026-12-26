namespace CAT.API.Extensions
{
    public static class ControllerExtensions
    {
        public static IServiceCollection AddControllersExt(this IServiceCollection services)
        {
            services.AddControllers(opt =>
            {
                opt.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            });
            return services;
        }
    }
}
