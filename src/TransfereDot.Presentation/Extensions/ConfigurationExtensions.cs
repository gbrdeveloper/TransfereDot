namespace TransfereDot.Presentation.Extensions;

public static class ConfigurationExtensions
{
    public static void AdicionarLeituraAppSettings(this WebApplicationBuilder builder) =>
        builder
            .Configuration.SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile(
                $"appsettings.{builder.Environment.EnvironmentName}.json",
                optional: true,
                reloadOnChange: true
            )
            .AddEnvironmentVariables();
}
