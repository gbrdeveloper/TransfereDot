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
        services.AddDbContextFactory<IdentityApplicationDbContext>(e =>
            e.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
        );

        services.AddDbContextFactory<TransfereDotDbContext>(e =>
            e.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
        );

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
