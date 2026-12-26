using CAT.API.Extensions;
using CAT.Application.Extensions;
using CAT.BUS;
using CAT.Persistence.Extensions;
using DotNetEnv;

// Load .env from this or a parent directory; real environment variables take precedence.
Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllersExt()
    .AddSwaggerExt()
    .AddPersistenceExt(builder.Configuration)
    .AddApplicationExt(builder.Configuration)
    .AddExceptionHandlerExt()
    .AddCachingExt(builder.Configuration)
    .AddBus(builder.Configuration);


var app = builder.Build();

app.UseConfigurePipelineExt();

app.MapControllers();

app.Run();
