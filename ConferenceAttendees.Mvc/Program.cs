using ConferenceAttendees.Mvc.Services.Base;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Serilog;
using System.Net;

namespace ConferenceAttendees.Mvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddOpenApi();

            builder.Host.UseSerilog((context, config) =>
            {
                config.ReadFrom.Configuration(context.Configuration);
            });

            builder.Services.AddScoped<IServiceClient, ServiceClient>(service =>
            {
                var config = service.GetRequiredService<IConfiguration>();
                var authProvider = new AnonymousAuthenticationProvider();
                var adapter = new HttpClientRequestAdapter(authProvider)
                {
                    BaseUrl = config.GetConnectionString("Api")
                };

                return new ServiceClient(adapter);
            });

            builder.Services.AddControllersWithViews();

            var app = builder.Build();
            
            app.MapOpenApi();
            
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
