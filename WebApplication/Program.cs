
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// using WebApplication.App_Start; // Removed as the namespace does not exist
// using System.Web.Optimization; // Removed - System.Web.Optimization is not available in ASP.NET Core

    namespace WebApplication
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews(options =>
                {
                    // Register global filters directly here if needed
                    // Example: options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
                })
                .AddViewOptions(options =>
                {
                    // ClientValidationEnabled from Web.config appSettings
                    options.HtmlHelperOptions.ClientValidationEnabled = true;
                });
                //Added Services

                var app = builder.Build();

                // Register bundles (from Global.asax Application_Start)
                // BundleConfig.RegisterBundles(BundleTable.Bundles); // Commented out - bundling in ASP.NET Core uses different mechanisms like WebOptimizer or build-time tools

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                //Added Middleware

                app.UseRouting();

                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }
