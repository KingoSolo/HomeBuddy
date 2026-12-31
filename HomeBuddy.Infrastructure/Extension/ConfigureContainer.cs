using HomeBuddy.Domain.Settings;
using HomeBuddy.Infrastructure.Filters;
using HomeBuddy.Infrastructure.Middleware;
using HomeBuddy.Persistence;
using HomeBuddy.Persistence.Seeds;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace HomeBuddy.Infrastructure.Extension
{
    public static class ConfigureContainer
    {
        public static void ConfigureCustomExceptionMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<CustomExceptionMiddleware>();
        }

        public static void ConfigureSwagger(this IApplicationBuilder app)
        {
            app.UseSwagger();

            app.UseSwaggerUI(setupAction =>
            {
                setupAction.SwaggerEndpoint("/swagger/OpenAPISpecification/swagger.json", "HomeBuddy Admin API");
                setupAction.RoutePrefix = "OpenAPI";
            });
        }

        public static void ConfigureCors(this IApplicationBuilder app, IConfiguration configuration)
        {
            AdminOptions adminOptions = new AdminOptions();
            configuration.Bind("AdminOptions", adminOptions);

            app.UseCors(options =>
                 options.WithOrigins(adminOptions.AllowedHosts)
                 .AllowAnyHeader()
                 .WithExposedHeaders("Content-Disposition")
                 .AllowAnyMethod());
        }

        // Updates the tables and creates the development users before the app starts taking requests.
        public static void ConfigureDbContext(this IApplicationBuilder app, IConfiguration configuration)
        {
            using (var serviceScope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.Migrate();

                var password = configuration["DevSeed:Password"];
                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine("DevSeed:Password is not set in user secrets, so the development users were not created.");
                }
                else
                {
                    DevelopmentUsers.SeedAsync(serviceScope.ServiceProvider, password).GetAwaiter().GetResult();
                }
            }
        }

        public static void ConfigureHangfire(this IApplicationBuilder app)
        {
            app.UseHangfireDashboard("/hangfire", new DashboardOptions()
            {
                DashboardTitle = "HomeBuddy Admin - Hangfire",
                Authorization = new[] { new HangfireAuthFilter() },
                IgnoreAntiforgeryToken = true
            });
        }
    }
}
