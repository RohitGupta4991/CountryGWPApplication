using CountryGWPApplication.Data;
using CountryGWPApplication.Services;
using Microsoft.OpenApi.Models;

namespace CountryGWPApplication
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure Kestrel to listen on port 9091
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenAnyIP(9091);
            });

            // Add services to the container
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Country GWP API",
                    Version = "v1",
                    Description = "API for calculating average Gross Written Premium by country and line of business"
                });
            });

            // Register application services
            builder.Services.AddScoped<IGwpDataRepository, GwpDataRepository>();
            builder.Services.AddScoped<IGwpService, GwpService>();
            builder.Services.AddMemoryCache();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Country GWP API v1");
                });
            }

            app.MapControllers();

            Console.WriteLine("Starting GWP API server on http://localhost:9091");
            await app.RunAsync();
        }
    }
}