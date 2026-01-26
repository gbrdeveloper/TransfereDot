using Asp.Versioning;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TransfereDot.Infrastructure.Contexts;

namespace TransfereDot.IoC.DI;

public static class DependencyInjection
{
    public static void AdicionarDependencias(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AdicionarDbContexts(configuration);
        services.AdicionarIdentity();
        services.AdicionarVersionamentoApi();
    }

    public static void AdicionarVersionamentoApi(this IServiceCollection services)
    {
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1);
                options.ReportApiVersions = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ApiVersionReader = ApiVersionReader.Combine(
                    new UrlSegmentApiVersionReader(),
                    new HeaderApiVersionReader("X-Api-Version")
                );
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'V";
                options.SubstituteApiVersionInUrl = true;
            });
    }

    public static void AdicionarDbContexts(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContextFactory<IdentityApplicationDbContext>(e =>
            e.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
        );

        services.AddDbContextFactory<TransfereDotDbContext>(e =>
            e.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
        );
    }

    private static void AdicionarIdentity(this IServiceCollection services)
    {
        services
            .AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 1;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<IdentityApplicationDbContext>();
    }
}
