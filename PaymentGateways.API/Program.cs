using FaysalFundsWhatsapp.Infrastructure.ExternalServices;
using Hangfire;
using Hangfire.Common;
using Hangfire.Oracle.Core;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using PaymentGateways.Api.Middlewares;
using PaymentGateways.Application;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using PaymentGateways.Domain;
using PaymentGateways.Infrastructure;
using PaymentGateways.Infrastructure.ExternalServices;
using PaymentGateways.Infrastructure.Hangfire_Jobs;
using PaymentGateways.Infrastructure.Persistence;
using PaymentGateways.Infrastructure.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddApplication().AddInfrastructure();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "RAAST P2M, 1Link",
        Version = "v1",
        Description = @"This middleware enables the Operations team to fetch account titles and verify
                        CNIC-to-account pairing status through CDC RAAST P2M.",
        Contact = new OpenApiContact
        {
            Name = "Digital Transformation Team",
            Email = "digital.transformation@faysalfunds.com"
        }
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.Configure<JsonOptions>(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
});

//*********************************** C O N N E C T I O N   S T R I N G  *******************************************//

builder.Services.AddDbContext<PaymentGatewaysContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("CS"),
    b => b.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19)));


//************************************************** H A N G F I R E  *********************************************************//

builder.Services.AddHangfire(config =>
    config.UseSimpleAssemblyNameTypeSerializer()
          .UseRecommendedSerializerSettings()
          .UseStorage(
              new OracleStorage(
                  builder.Configuration.GetConnectionString("CS")
              )
          ));

builder.Services.AddHangfireServer();

//************************************************** J W T  *********************************************************//

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = async context =>
        {
            var httpContext = context.HttpContext;
            string userCnic = "Unknown User";
            string requestPayload = string.Empty;

            try
            {
                string authHeader = httpContext.Request.Headers["Authorization"].ToString();
                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    string tokenStr = authHeader.Substring("Bearer ".Length).Trim();
                    var handler = new JwtSecurityTokenHandler();

                    if (handler.CanReadToken(tokenStr))
                    {
                        var jwtToken = handler.ReadJwtToken(tokenStr);
                        var cnicClaim = jwtToken.Claims.FirstOrDefault(c => c.Type.Equals("Cnic", StringComparison.OrdinalIgnoreCase))?.Value;
                        if (!string.IsNullOrEmpty(cnicClaim))
                        {
                            userCnic = cnicClaim;
                        }
                    }
                }

                httpContext.Request.EnableBuffering();
                httpContext.Request.Body.Position = 0;

                using (var reader = new StreamReader(httpContext.Request.Body, Encoding.UTF8, leaveOpen: true))
                {
                    requestPayload = await reader.ReadToEndAsync();
                    httpContext.Request.Body.Position = 0;
                }
                if (string.IsNullOrEmpty(requestPayload) && httpContext.Request.QueryString.HasValue)
                {
                    requestPayload = httpContext.Request.QueryString.Value;
                }
            }
            catch (Exception ex)
            {
                requestPayload = $"[Payload Read Failed: {ex.Message}]";
            }

            var errorMessage = context.Exception.Message.Replace("\r", "").Replace("\n", "");
            Logger.WriteLogInText(userCnic, httpContext.Connection.RemoteIpAddress?.ToString(), requestPayload, httpContext.Request.Path, errorMessage);
        },

        OnChallenge = async context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            var response = new AppResponse
            {
                ResponseCode = Enums.ResponseCode.UNAUTHORIZED,
                ResponseMessage = "Unauthorized",
                ResponseDescription = "Invalid Token / Token Expired.",
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    };
});


//************************************************ S E R V I C E S ****************************************************//

var appSettingsSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingsSection);
var emailSettingsSection = builder.Configuration.GetSection("EmailSettings");
builder.Services.Configure<EmailSettings>(emailSettingsSection);
var smsSettingsSection = builder.Configuration.GetSection("SmsSettings");
builder.Services.Configure<SmsSettings>(smsSettingsSection);

builder.Services.AddHttpClient<ICdcRaastService, CdcRaastService>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(2);
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler();

    if (builder.Environment.IsDevelopment() || builder.Environment.IsStaging())
    {
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
    }

    return handler;
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRaastP2MService, RaastP2MService>();
builder.Services.AddScoped<IRaastP2PService, RaastP2PService>();
builder.Services.AddScoped<ICdcRaastService, CdcRaastService>();
builder.Services.AddScoped<IIbanRepository, IbanRepository>();
builder.Services.AddScoped<IEmailService, FamlEmailService>();

builder.Services.AddScoped<Jobs>();

//************************************************************************************************************************//

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

builder.Services.AddMemoryCache(options =>
{
    options.SizeLimit = 30000;
    options.CompactionPercentage = 0.2; // 20% data discard if memory limit is reached
});

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    recurringJobManager.AddOrUpdate<Jobs>(
        "verify-cnic-iban-pairing-status-job",
        job => job.VerifyPendingPairingStatus(),
        Cron.MinuteInterval(5)
    );

}

app.UseForwardedHeaders();
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? "";
    if (!path.Contains("/swagger"))
    {
        context.Response.Headers.TryAdd("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
        context.Response.Headers.TryAdd("X-Frame-Options", "DENY");
        context.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
        context.Response.Headers.TryAdd("Content-Security-Policy", "default-src 'self'; frame-ancestors 'none'; object-src 'none';");
        context.Response.Headers.TryAdd("Referrer-Policy", "no-referrer");
        context.Response.Headers.TryAdd("Cross-Origin-Opener-Policy", "same-origin");
        context.Response.Headers.TryAdd("Cross-Origin-Resource-Policy", "same-origin");
        context.Response.Headers.TryAdd("X-XSS-Protection", "1; mode=block");
        context.Response.Headers.TryAdd("Cache-Control", "no-store, no-cache, must-revalidate, max-age=0");
        context.Response.Headers.TryAdd("Pragma", "no-cache");
        context.Response.Headers.TryAdd("Expires", "0");
    }
    context.Response.Headers.Remove("Server");
    context.Response.Headers.Remove("X-Powered-By");
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "V1 Docs");
        c.DocumentTitle = "Payment Gateways";
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.Use(async (context, next) =>
{
    context.Request.EnableBuffering();

    try
    {
        await next(context);
    }
    catch (Exception ex)
    {
        string payload = string.Empty;
        var user = context.User.FindFirst("Cnic")?.Value ?? "Unknown User";
        var Ip = context.Connection.RemoteIpAddress?.ToString() ?? "N/A";
        context.Request.Body.Position = 0;
        using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
        {
            payload = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
        }
        Logger.WriteLogInText(user, Ip, payload, context.Request.Path, $"{ex.Message} | Inner: {ex.InnerException?.Message}");
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        string safeMessage = Helpers.SanitizeExceptionMessage(ex);

        var errorResponse = new AppResponse
        {
            ResponseCode = Enums.ResponseCode.EXCEPTION,
            ResponseMessage = "Exception",
            ResponseDescription = safeMessage,
        };

        var json = JsonConvert.SerializeObject(errorResponse);
        await context.Response.WriteAsync(json);
    }
});

app.UseRouting();
app.UseHangfireDashboard("/hangfire");
app.UseMiddleware<IpWhitelist>();
app.UseAuthentication();
app.UseAuthorization();
//app.UseMiddleware<IdentityValidation>();
app.UseMiddleware<Logging>();
app.MapControllers();
app.Run();