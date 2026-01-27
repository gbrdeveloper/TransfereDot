using TransfereDot.IoC.DI;
using TransfereDot.Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AdicionarLeituraAppSettings();

builder.Services.AddControllers();

builder.Services.AdicionarDependencias(builder.Configuration);

var app = builder.Build();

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
