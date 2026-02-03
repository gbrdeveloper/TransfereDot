using System.IO;
using System.Reflection;
using Asp.Versioning;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using TransfereDot.Application.Interfaces;
using TransfereDot.Application.UseCases.Autenticacao.Login;
using TransfereDot.Application.UseCases.Autenticacao.Registrar;
using TransfereDot.Application.UseCases.Autenticacao.Resetar;
using TransfereDot.Application.UseCases.Carteira.Saldo;
using TransfereDot.Application.UseCases.Transferencia;
using TransfereDot.Domain.Interfaces.Repositories;
using TransfereDot.Infrastructure.Contexts;
using TransfereDot.Infrastructure.Interfaces;
using TransfereDot.Infrastructure.Options.Configuration;
using TransfereDot.Infrastructure.Options.Models;
using TransfereDot.Infrastructure.Repositories;
using TransfereDot.Infrastructure.Security.Interfaces;
using TransfereDot.Infrastructure.Security.Services;
using TransfereDot.Infrastructure.Services;
using TransfereDot.Shared.Identity;

namespace TransfereDot.IoC.DI;

public static class DependencyInjection
{
    public static void AdicionarDependencias(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AdicionarLogging(configuration);
        services.AdicionarDbContexts(configuration);
        services.AdicionarIdentity();
        services.AdicionarVersionamentoApi();
        services.AdicionarSwagger();
        services.AdicionarOptions();
        services.AdicionarServicosInfraestrutura();
        services.AdicionarServicosApplication();
    }

    public static void AdicionarLogging(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .Enrich.WithExceptionDetails()
            .CreateLogger();

        services.AddLogging(builder =>
            builder.ClearProviders().AddSerilog(Log.Logger, dispose: true)
        );
    }

    public static void AdicionarServicosInfraestrutura(this IServiceCollection services)
    {
        services.TryAddScoped<IServiceTokenJwt, ServiceTokenJwt>();
        services.TryAddScoped<IUsuarioRepository, UsuarioRepository>();
        services.TryAddScoped<ICarteiraRepository, CarteiraRepository>();
        services.TryAddScoped<ITransferenciaRepository, TransferenciaRepository>();
        services.TryAddTransient<IEmailService, EmailService>();
    }

    public static void AdicionarServicosApplication(this IServiceCollection services)
    {
        services.TryAddScoped<ILoginUsuarioUseCase, LoginUsuarioUseCase>();
        services.TryAddScoped<IRegistrarUsuarioUseCase, RegistrarUsuarioUseCase>();
        services.TryAddScoped<IEsqueceuSenhaUseCase, EsqueceuSenhaUseCase>();
        services.TryAddScoped<IResetarSenhaUseCase, ResetarSenhaUseCase>();
        services.TryAddScoped<IAdicionarSaldoCarteiraUseCase, AdicionarSaldoCarteiraUseCase>();
        services.TryAddScoped<ICreditoUsuarioUseCase, CreditoCarteiraUseCase>();
        services.TryAddScoped<ITransferenciaUseCase, TransferenciaUseCase>();
        services.TryAddScoped<ISaqueCarteiraUseCase, SaqueCarteiraUseCase>();
    }

    public static void ConfigurarAutenticacao(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>();

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "JwtBearer";
                options.DefaultChallengeScheme = "JwtBearer";
            })
            .AddJwtBearer(
                "JwtBearer",
                options =>
                {
#pragma warning disable CS8604 // Possible null reference argument.
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtOptions?.emissor,
                        ValidAudience = jwtOptions?.auditor,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            System.Text.Encoding.UTF8.GetBytes(jwtOptions?.chave)
                        ),
                        ClockSkew = TimeSpan.FromHours(jwtOptions.expiracaoHoras),
                    };
#pragma warning restore CS8604 // Possible null reference argument.
                }
            );
    }

    public static void AdicionarOptions(this IServiceCollection services)
    {
        services.ConfigureOptions<JwtOptionsConfiguration>();
        services.ConfigureOptions<SmtpOptionsConfiguration>();
    }

    public static void AdicionarSwagger(this IServiceCollection services) =>
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc(
                "v1",
                new OpenApiInfo
                {
                    Title = "TransfereDot API",
                    Description = "API para gerenciamento de transferências financeiras.",
                    Version = "1.0.0",
                    Contact = new OpenApiContact
                    {
                        Email = "gbrdev.contato@gmail.com",
                        Name = "Gabriel Silva",
                        Url = new Uri("https://www.linkedin.com/in/gbrgabriel/"),
                    },
                    License = new OpenApiLicense
                    {
                        Name = "MIT",
                        Url = new Uri("https://opensource.org/licenses/MIT"),
                    },
                }
            );

            var arquivoXml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var caminhoXml = Path.Combine(AppContext.BaseDirectory, arquivoXml);
            if (File.Exists(caminhoXml))
            {
                c.IncludeXmlComments(caminhoXml);
            }
        });

    public static void AdicionarVersionamentoApi(this IServiceCollection services) =>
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

    private static void AdicionarIdentity(this IServiceCollection services) =>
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
            .AddDefaultTokenProviders()
            .AddEntityFrameworkStores<IdentityApplicationDbContext>()
            .AddErrorDescriber<IdentityMensagensTraduzidasErrorDescriber>();
}
