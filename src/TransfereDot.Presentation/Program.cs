using Microsoft.EntityFrameworkCore;
using Serilog;
using TransfereDot.Infrastructure.Contexts;
using TransfereDot.IoC.DI;
using TransfereDot.Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AdicionarLeituraAppSettings();

builder.Services.AdicionarDependencias(builder.Configuration);

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var provider = scope.ServiceProvider;
    var logger = provider.GetRequiredService<ILogger<Program>>();

    try
    {
        var identityDbContext = provider.GetRequiredService<IdentityApplicationDbContext>();
        var appDbContext = provider.GetRequiredService<TransfereDotDbContext>();

        await identityDbContext.Database.MigrateAsync();
        await appDbContext.Database.MigrateAsync();

        logger.LogInformation("Migrations aplicadas para Identity e App DBs com sucesso.");
    }
    catch (Exception ex)
    {
        provider
            .GetRequiredService<ILogger<Program>>()
            .LogError(ex, "Erro ao aplicar migrations nos bancos de dados.");
        throw;
    }
}

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.DefaultModelsExpandDepth(-1);
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TransfereDot API");
});

// app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
