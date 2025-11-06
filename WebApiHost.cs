using BlazorDesktopApp.Data;
using BlazorDesktopApp.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net.Http;
using static System.Net.WebRequestMethods;

public static class WebApiHost
{
    public static Task<IHost> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();

        // Configuration
        builder.Configuration
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
            .AddEnvironmentVariables();

        // Core services
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddHttpClient();

        // Database configuration
        var mainDbConnection = builder.Configuration.GetConnectionString("DefaultConnection");
        var mainDbVersion = ServerVersion.AutoDetect(mainDbConnection);

        builder.Services.AddDbContext<DatabaseContext>(options =>
        {
            options.UseMySql(mainDbConnection, mainDbVersion);
        });

        // Application services
        builder.Services.AddScoped<EmailService>();
        builder.Services.AddScoped<FileTransferService>();
        builder.Services.AddScoped<UserServices>();
        builder.Services.AddScoped<UserSessionService>();
        builder.Services.AddScoped<PrimaveraAuthService>();
        builder.Services.AddScoped<ExportService>();
        builder.Services.AddScoped<ExportDownload>();
        builder.Services.AddScoped<ScheduledPublishService>();
        // Register the scheduler as a singleton (can be used manually or by hosted service)
        //builder.Services.AddSingleton<ScheduledPublishService>();

        // Manual toggle for scheduler (EnableScheduler in appsettings.json)
        //bool enableScheduler = builder.Configuration.GetValue<bool>("EnableScheduler");

        //if (enableScheduler)
        //{
        //    builder.Services.AddHostedService(provider => provider.GetRequiredService<ScheduledPublishService>());
        //    Console.WriteLine("Publish Service ENABLED via appsettings.json");
        //}
        //else
        //{
        //    Console.WriteLine("Scheduled Publish Service DISABLED via appsettings.json");
        //}

        var app = builder.Build();

        // Swagger setup
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Blazor Desktop API v1");
            });
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        // Run API
        _ = app.RunAsync("https://localhost:5001");

        Console.WriteLine("API with Swagger running at https://localhost:5001/swagger");

        return Task.FromResult<IHost>(app);
    }
}
