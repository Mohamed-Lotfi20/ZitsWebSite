using companySystem.EF.Data;
using companyZITS.Api.Filters;
using companyZITS.Api.Handlers;
using companyZITS.Api.Helpers;
using companyZITS.Api.SystemImageServices;
using companyZITS.Core.SearchModels;
using companyZITS.Core.Settings;
using companyZITS.EF.Data;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Globalization;
using System.Reflection;
using System.Text;
using static companyZITS.Services.Services.ReportService;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).CreateLogger();

builder.Host.UseSerilog();

try
{
    Log.Information("Application Starting");

    builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));

    ConfigureDbContext<ApplicationDbContext>(builder.Services, builder.Configuration, "DefaultConnection");
    ConfigureDbContext<AppDbContext>(builder.Services, builder.Configuration, "CompanySystem");

    InitializeFirebase(builder.Configuration);

    builder.Services
        .AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options => ConfigureJwtBearer(options, builder.Configuration));

    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ValidationFilter>();
    });

    builder.Services.Configure<ApiBehaviorOptions>(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
    });

    builder.Services.AddSignalR();
    builder.Services.AddLocalization();
    builder.Services.AddDistributedMemoryCache();

    builder.Services.AddProblemDetails(options =>
    {
        options.CustomizeProblemDetails = context =>
        {
            context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
            context.ProblemDetails.Extensions["requestId"] = context.HttpContext.TraceIdentifier;
        };
    });

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.RegisterServices();
    builder.Services.AddScoped<SystemImageService>();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.SetIsOriginAllowed(_ => true)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
    });

    builder.Services
        .AddMvc()
        .AddDataAnnotationsLocalization(options =>
        {
            options.DataAnnotationLocalizerProvider = (_, factory) =>
                factory.Create(typeof(JsonStringLocalizerFactory));
        });

    builder.Services.Configure<RequestLocalizationOptions>(options =>
    {
        var supportedCultures = new[]
        {
            new CultureInfo("en-US"),
            new CultureInfo("ar-EG")
        };

        options.DefaultRequestCulture = new RequestCulture(supportedCultures[1]);
        options.SupportedCultures = supportedCultures;
        options.SupportedUICultures = supportedCultures;
    });

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options => ConfigureSwagger(options));

    var app = builder.Build();

    app.ConfigurePipeline();
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "The application failed to start!");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

static void ConfigureDbContext<T>(IServiceCollection services, IConfiguration configuration, string connectionName)
    where T : DbContext
{
    services.AddDbContext<T>(options =>
        options.UseSqlServer(
            configuration.GetConnectionString(connectionName),
            sqlOptions =>
            {
                sqlOptions.UseCompatibilityLevel(120);
                sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
            }));
}

static void InitializeFirebase(IConfiguration configuration)
{
    if (FirebaseApp.DefaultInstance is not null)
        return;

    var credentialsFile = configuration["Firebase:CredentialsFile"];
    if (string.IsNullOrWhiteSpace(credentialsFile))
        return;

    var firebasePath = Path.Combine(Directory.GetCurrentDirectory(), credentialsFile);

    FirebaseApp.Create(new AppOptions
    {
        Credential = GoogleCredential.FromFile(firebasePath)
    });
}

static void ConfigureJwtBearer(JwtBearerOptions options, IConfiguration configuration)
{
    var jwtKey = configuration["JWT:key"] ?? throw new InvalidOperationException("JWT:key is missing.");

    options.RequireHttpsMetadata = false;
    options.SaveToken = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = configuration["JWT:Issuer"],
        ValidAudience = configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/delivery-orders"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
}

static void ConfigureSwagger(SwaggerGenOptions options)
{
    var xmlPath = Path.Combine(
        AppContext.BaseDirectory,
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT key"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            Array.Empty<string>()
        }
    });

    options.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });

    MapEnumSchema<DateFilterType>(options);
    MapEnumSchema<ReportType>(options);
    MapEnumSchema<GroupByType>(options);
}

static void MapEnumSchema<TEnum>(SwaggerGenOptions options) where TEnum : struct, Enum
{
    options.MapType<TEnum>(() => new OpenApiSchema
    {
        Type = "string",
        Enum = Enum.GetNames<TEnum>()
            .Select(name => (IOpenApiAny)new OpenApiString(name))
            .ToList()
    });
}