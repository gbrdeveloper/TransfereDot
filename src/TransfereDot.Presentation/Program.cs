using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Exceptions;
using TransfereDot.Infrastructure.Contexts;
using TransfereDot.IoC.DI;
using TransfereDot.Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AdicionarLeituraAppSettings();

// Centraliza a configuração do Serilog dentro do IoC (DependencyInjection)
builder.Services.AdicionarDependencias(builder.Configuration);

// Usa o Serilog (Log.Logger é criado em AdicionarLogging)
builder.Host.UseSerilog();

builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var provider = scope.ServiceProvider;
    var logger = provider.GetRequiredService<ILogger<Program>>();

    try
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        await provider
            .GetRequiredService<IdentityApplicationDbContext>()
            .Database.MigrateAsync(cts.Token);
        await provider.GetRequiredService<TransfereDotDbContext>().Database.MigrateAsync(cts.Token);

        logger.LogInformation("Migrations Aplicada com Sucesso.");
    }
    catch (Exception ex)
    {
        provider
            .GetRequiredService<ILogger<Program>>()
            .LogError(ex, "Erro ao aplicar migrations na inicialização.");
        throw;
    }
}

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.DefaultModelsExpandDepth(-1);
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TransfereDot API");
});

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
