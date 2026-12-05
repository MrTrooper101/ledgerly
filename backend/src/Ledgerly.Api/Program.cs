using System.Globalization;
using System.Text;
using FluentValidation;
using Ledgerly.Api.Data;
using Ledgerly.Api.Models;
using Ledgerly.Api.Services;
using Ledgerly.Api.Swagger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var databaseUrl = RequireSetting(builder.Configuration, "DATABASE_URL");
var jwtSecret = RequireSetting(builder.Configuration, "JWT_SECRET");
if (jwtSecret.Length < 32)
{
    throw new InvalidOperationException("JWT_SECRET must be at least 32 characters long.");
}

var frontendUrl = RequireSetting(builder.Configuration, "FRONTEND_URL");
if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")))
{
    throw new InvalidOperationException("Set the ASPNETCORE_ENVIRONMENT environment variable.");
}

var portValue = Environment.GetEnvironmentVariable("PORT");
var port = string.IsNullOrWhiteSpace(portValue)
    ? 8080
    : int.TryParse(portValue, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedPort)
        ? parsedPort
        : 0;
if (port is < 1 or > 65535)
{
    throw new InvalidOperationException("PORT must be an integer between 1 and 65535.");
}

var enableSwagger = string.Equals(
    builder.Configuration["ENABLE_SWAGGER"],
    "true",
    StringComparison.OrdinalIgnoreCase);
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(ToNpgsqlConnectionString(databaseUrl)));
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(frontendUrl)
        .AllowAnyHeader()
        .AllowAnyMethod()));
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddControllers();

if (enableSwagger)
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });
        options.OperationFilter<BearerAuthorizationOperationFilter>();
    });
}

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.Logger.LogInformation("Checking for pending EF Core migrations.");
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToArray();
    if (pendingMigrations.Length == 0)
    {
        app.Logger.LogInformation("Database is up to date; no migrations to apply.");
    }
    else
    {
        app.Logger.LogInformation(
            "Applying {MigrationCount} pending database migrations: {Migrations}",
            pendingMigrations.Length,
            string.Join(", ", pendingMigrations));
        await dbContext.Database.MigrateAsync();
        app.Logger.LogInformation("Database migrations applied successfully.");
    }
}

app.UseForwardedHeaders();
if (enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

static string RequireSetting(IConfiguration configuration, string name)
{
    var value = configuration[name];
    if (string.IsNullOrWhiteSpace(value))
    {
        throw new InvalidOperationException($"Set the required {name} environment variable.");
    }

    return value;
}

static string ToNpgsqlConnectionString(string databaseUrl)
{
    NpgsqlConnectionStringBuilder connectionString;

    if (Uri.TryCreate(databaseUrl, UriKind.Absolute, out var uri)
        && (uri.Scheme.Equals("postgres", StringComparison.OrdinalIgnoreCase)
            || uri.Scheme.Equals("postgresql", StringComparison.OrdinalIgnoreCase)))
    {
        var credentials = uri.UserInfo.Split(':', 2);
        connectionString = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Username = Uri.UnescapeDataString(credentials[0]),
            Password = credentials.Length > 1 ? Uri.UnescapeDataString(credentials[1]) : string.Empty,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'))
        };

        foreach (var parameter in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = parameter.Split('=', 2);
            var name = Uri.UnescapeDataString(parts[0].Replace('+', ' '));
            var value = parts.Length > 1
                ? Uri.UnescapeDataString(parts[1].Replace('+', ' '))
                : string.Empty;
            connectionString[name] = value;
        }
    }
    else
    {
        try
        {
            connectionString = new NpgsqlConnectionStringBuilder(databaseUrl);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidOperationException(
                "DATABASE_URL must be a postgres:// URL or a valid Npgsql connection string.",
                exception);
        }
    }

    connectionString.SslMode = SslMode.Require;
    return connectionString.ConnectionString;
}
