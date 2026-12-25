using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;
using Starter.Api.Email;
using Starter.Api.Features.Account;
using Starter.Api.Features.Activity;
using Starter.Api.Features.Auth;
using Starter.Api.Features.Overview;
using Starter.Api.Features.Projects;
using Starter.Api.Features.Team;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(config.GetConnectionString("Default")));
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddSingleton<Mailbox>();
builder.Services.AddHostedService<MailSender>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false)));
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    // "email", not "Email", so the web app can match errors to its fields.
    if (context.ProblemDetails is HttpValidationProblemDetails problem)
    {
        problem.Errors = problem.Errors.ToDictionary(e => JsonNamingPolicy.CamelCase.ConvertName(e.Key), e => e.Value);
    }
});
builder.Services.AddValidation();
builder.Services.AddOpenApi();

// These keys sign the login cookie. Keep the folder between deployments, or
// every user is signed out on each one.
builder.Services.AddDataProtection()
    .SetApplicationName("starter")
    .PersistKeysToFileSystem(new DirectoryInfo(config["Auth:KeysPath"] ?? ".keys"));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = config.GetValue("Auth:SecureCookies", true)
        ? CookieSecurePolicy.Always
        : CookieSecurePolicy.SameAsRequest;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Events.OnValidatePrincipal = Session.Check;
    // An API answers with a status code. The web app decides where to go.
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

app.UseExceptionHandler(new ExceptionHandlerOptions
{
    // A request that can't be read is the caller's mistake, not a server error.
    StatusCodeSelector = e => e is BadHttpRequestException bad ? bad.StatusCode : StatusCodes.Status500InternalServerError,
});
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");

var api = app.MapGroup("/api");
api.MapAuth();
api.MapAccount();
api.MapTeam();
api.MapOverview();
api.MapProjects();
api.MapActivity();

app.Run();
