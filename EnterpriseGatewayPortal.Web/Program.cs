using DinkToPdf;
using DinkToPdf.Contracts;
using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Persistance.Repositories;
using EnterpriseGatewayPortal.Core.Services;
using EnterpriseGatewayPortal.Core.Utilities;
using EnterpriseGatewayPortal.Web.Attribute;
using EnterpriseGatewayPortal.Web.Extensions;
using EnterpriseGatewayPortal.Web.Helper;
using EnterpriseGatewayPortal.Web.Utilities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using NLog;
using NLog.Web;
using VaultSharp;
using VaultSharp.V1.AuthMethods.Token;
using VaultSharp.V1.Commons;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Info("Init main");
try
{
    var builder = WebApplication.CreateBuilder(args);

    var securityConfig = builder.Configuration
                          .GetSection("SecurityConfig")
                          .Get<SecurityConfig>();

    // Move feature-specific configuration into helper
    ConfigureFeatureExtensions(builder, securityConfig, logger);

    // Centralized service configuration (still async for Vault secrets)
    await ConfigureServices(builder);

    ConfigureLogging(builder);

    // Add controller/view support (kept explicit)
    builder.Services.AddControllersWithViews();

    var app = BuildApp(builder);

    // Configure middleware/routing and run
    await ConfigureAndRunAppAsync(app, securityConfig, logger);
}
catch (Exception ex)
{
    // NLog: catch setup errors and terminate the process (handled)
    logger.Error(ex, "Unhandled exception during application startup. Terminating.");
    // Graceful shutdown; prevents the exception from being rethrown (avoids duplicate logging).
    Environment.Exit(1);
}
finally
{
    // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
    NLog.LogManager.Shutdown();
}

static void ConfigureFeatureExtensions(WebApplicationBuilder builder, SecurityConfig? securityConfig, Logger logger)
{
    if (securityConfig?.UseRateLimiting == true)
        EnterpriseGatewayPortal.Web.Extensions.WebHostExtensions.ConfigureRateLimiting(builder.Services, securityConfig, logger);

    if (securityConfig?.UseKestrelSettings == true)
        EnterpriseGatewayPortal.Web.Extensions.WebHostExtensions.ConfigureKestrel(builder.WebHost, securityConfig, logger);
}

static void ConfigureLogging(WebApplicationBuilder builder)
{
    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
    builder.Host.UseNLog();
}

static WebApplication BuildApp(WebApplicationBuilder builder)
{
    return builder.Build();
}

static async Task ConfigureAndRunAppAsync(WebApplication app, SecurityConfig? securityConfig, Logger logger)
{
    ApplyBasePath(app);

    if (securityConfig?.UseSecurityHeaders == true)
        EnterpriseGatewayPortal.Web.Extensions.WebHostExtensions.ConfigureSecurityHeaders(app, securityConfig, logger);

    ConfigureEnvironmentAndErrors(app);

    ConfigureStaticFileProviders(app);

    ConfigureRoutingAndAuth(app);

    await app.RunAsync();
}

static void ApplyBasePath(WebApplication app)
{
    string basePath = app.Configuration["BasePath"];
    if (!string.IsNullOrEmpty(basePath))
    {
        app.Use(async (context, next) =>
        {
            context.Request.PathBase = basePath;
            await next.Invoke();
        });
    }
}

static void ConfigureEnvironmentAndErrors(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
        app.UseForwardedHeaders();
    }
    else
    {
        app.UseExceptionHandler("/Error");
        app.UseStatusCodePagesWithReExecute("/Error/{0}");
        app.UseForwardedHeaders();
    }
}

static void ConfigureStaticFileProviders(WebApplication app)
{
    var provider = new FileExtensionContentTypeProvider();
    // Add new MIME type mappings
    provider.Mappings[".res"] = "application/octet-stream";
    provider.Mappings[".pexe"] = "application/x-pnacl";
    provider.Mappings[".nmf"] = "application/octet-stream";
    provider.Mappings[".mem"] = "application/octet-stream";
    provider.Mappings[".wasm"] = "application/wasm";

    app.UseStaticFiles();

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),
        ContentTypeProvider = provider
    });
}

static void ConfigureRoutingAndAuth(WebApplication app)
{
    app.UseRouting();

    app.UseCookiePolicy();

    app.UseAuthentication();

    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Login}/{action=Index}/{id?}");
}

async Task ConfigureServices(WebApplicationBuilder builder)
{
    // Http client configuration
    ConfigureHttpClient(builder);

    var configuration = builder.Configuration;

    var origins = configuration.GetSection("Origin_url").Get<string[]>();
    if (origins == null)
    {
        Console.WriteLine("origins is null");
    }
    else
    {
        Console.WriteLine(origins.Length > 1 ? origins[1] : origins[0]);
    }

    // Load secrets from Vault only in Staging or Production
    await LoadVaultSecretsIfNecessary(builder);

    var egpConnectionString = builder.Configuration.GetConnectionString("DBConnection");

    logger.Info("Enterprise Database ConnString: " + egpConnectionString);

    ConfigureCors(builder, configuration);

    builder.Services.AddLogging(loggingBuilder =>
    {
        loggingBuilder.AddConsole();
        loggingBuilder.AddDebug();
    });

    ConfigurePdfConverter(builder);

    RegisterApplicationServices(builder);

    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
               .AddCookie(Config =>
               {
                   Config.LoginPath = "/Session";
                   Config.Cookie.Name = "EnterpriseGatewayPortal";
                   Config.LogoutPath = "/Logout";
                   Config.AccessDeniedPath = new PathString("/Error/401");
               });

    // Use the IServiceProvider overload to avoid capturing a deleted local lambda during hot reload.
    // This resolves "Attempted to invoke a deleted lambda or local function implementation" errors.
    builder.Services.AddDbContext<EnterprisegatewayportalDbContext>((serviceProvider, options) =>
    {
        var conn = serviceProvider.GetRequiredService<IConfiguration>().GetConnectionString("DBConnection");
        options.UseNpgsql(conn);
    });
}

static void ConfigureHttpClient(WebApplicationBuilder builder)
{
    if (builder.Environment.IsDevelopment())
    {
        // Allowed development hosts (use config instead in real projects)
        var allowedDevHosts = new[] { "localhost", "127.0.0.1" };

        builder.Services.AddHttpClient("ignoreSSL")
               .ConfigurePrimaryHttpMessageHandler(() =>
                   CreateHttpClientHandler(builder.Configuration, allowedDevHosts));
    }
    else
    {
        builder.Services.AddHttpClient("ignoreSSL");
    }
}

static HttpClientHandler CreateHttpClientHandler(IConfiguration config, string[] allowedDevHosts)
{
    return new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (request, cert, chain, errors) =>
            IsAllowedDevHost(request?.RequestUri, allowedDevHosts)
            || errors == System.Net.Security.SslPolicyErrors.None
            || HasExpectedThumbprint(config, cert)
    };
}

static bool IsAllowedDevHost(Uri? requestUri, string[] allowedDevHosts)
{
    if (requestUri == null) return false;
    return allowedDevHosts.Contains(requestUri.Host, StringComparer.OrdinalIgnoreCase);
}

static bool HasExpectedThumbprint(IConfiguration config, object? cert)
{
    if (cert is not System.Security.Cryptography.X509Certificates.X509Certificate2 cert2) return false;
    var expectedThumbprint = config["DevCertificateThumbprint"];
    if (string.IsNullOrEmpty(expectedThumbprint)) return false;
    return cert2.GetCertHashString().Equals(expectedThumbprint, StringComparison.OrdinalIgnoreCase);
}

static async Task LoadVaultSecretsIfNecessary(WebApplicationBuilder builder)
{
    var environment = builder.Environment;
    if (environment.IsStaging() || environment.IsProduction())
    {
        var vaultAddress = builder.Configuration["Vault:Address"];
        var vaultToken = builder.Configuration["Vault:Token"];
        var secretPath = builder.Configuration["Vault:SecretPath"];

        // Initialize Vault client
        var authMethod = new TokenAuthMethodInfo(vaultToken);
        var vaultClientSettings = new VaultClientSettings(vaultAddress, authMethod);
        var vaultClient = new VaultClient(vaultClientSettings);

        // Fetch secret data from Vault
        Secret<SecretData> secret = await vaultClient.V1.Secrets.KeyValue.V2.ReadSecretAsync(
            path: secretPath,
            mountPoint: "secret"
        );

        var data = secret.Data.Data;

        // Override configuration values
        var memoryConfig = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DBConnection"] = data["ConnectionStrings:DBConnection"]?.ToString()
        };

        // Inject Vault secrets into configuration
        builder.Configuration.AddInMemoryCollection(memoryConfig);
    }
    else
    {
        Console.WriteLine("Skipping Vault secrets loading (Development environment).");
    }
}

static void ConfigureCors(WebApplicationBuilder builder, ConfigurationManager configuration)
{
    var origins = configuration.GetSection("Origin_url").Get<string[]>();
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("CorsPolicy", policy =>
            policy.WithOrigins(origins!)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials()
        );
    });
}

static void ConfigurePdfConverter(WebApplicationBuilder builder)
{
    var context = new CustomAssemblyLoadContext();
    if (builder.Environment.IsDevelopment())
    {
        context.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll"));
    }
    else
    {
        context.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.so"));
    }
    builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
}

static void RegisterApplicationServices(WebApplicationBuilder builder)
{
    builder.Services.AddScoped<IClientService, ClientService>();
    builder.Services.AddScoped<IOrganizationService, EnterpriseGatewayPortal.Core.Services.OrganizationService>();
    builder.Services.AddScoped<IBussinessUserService, BussinessUserService>();
    builder.Services.AddScoped<IESealDetailService, ESealDetailService>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
    builder.Services.AddScoped<DataExportService>();
    builder.Services.AddScoped<ILocalClientService, LocalClientService>();
    builder.Services.AddScoped<IMCValidationService, MCValidationService>();
    builder.Services.AddScoped<ILocalBusinessUsersService, LocalBusinessUsersService>();
    builder.Services.AddScoped<IOrganizationDetailService, OrganizationDetailService>();
    builder.Services.AddScoped<IOrganizationCertificateService, OrganizationCertificateService>();
    builder.Services.AddScoped<IOrgEmailDomainService, OrgEmailDomainService>();
    builder.Services.AddScoped<IAdminLogReportsService, AdminLogReportsService>();
    builder.Services.AddScoped<IRazorRendererHelper, RazorRendererHelper>();
    builder.Services.AddScoped<IUserPasswordService, UserPasswordService>();
    builder.Services.AddScoped<LoginHelper>();
    builder.Services.AddScoped<SessionValidationAttribute>();
    builder.Services.AddScoped<ISubscriberOrgTemplateService, SubscriberOrgTemplateService>();
    builder.Services.AddScoped<IDeviceService, DeviceService>();
    builder.Services.AddScoped<IUsageReportsService, UsageReportsService>();
    builder.Services.AddScoped<IScopeService, ScopeService>();
    builder.Services.AddScoped<IAdminLogService, AdminLogService>();
    builder.Services.AddScoped<ILocalBeneficiaryValiditiesService, LocalBeneficiaryValiditiesService>();
    builder.Services.AddScoped<ILocalPrivilegesService, LocalPrivilegesService>();
    builder.Services.AddScoped<IWalletService, WalletService>();
    builder.Services.AddScoped<IUserProfileService, UserProfileService>();
    builder.Services.AddScoped<IEmailSender, EmailSender>();

    builder.Services.AddSingleton<EnterpriseGatewayPortal.Core.Utilities.BackgroundService>();
    builder.Services.AddScoped<IPasswordHelper, PasswordHelper>();
    builder.Services.AddScoped<IPasswordHasher<object>, PasswordHasher<object>>();
    builder.Services.AddScoped<IStatisticsService, StatisticsService>();
    builder.Services.AddScoped<IConfigurationService, ConfigurationService>();
    builder.Services.AddScoped<IRoleManagementService, RoleManagementService>();
}