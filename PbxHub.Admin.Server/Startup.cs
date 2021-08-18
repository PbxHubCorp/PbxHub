using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MudBlazor;
using MudBlazor.Services;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Services.Middlewares;

namespace PbxHub.Admin.Server
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddRazorPages();

            services.AddServerSideBlazor();

            services.AddMudServices(config =>
            {
                config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;
                config.SnackbarConfiguration.PreventDuplicates = false;
                config.SnackbarConfiguration.NewestOnTop = false;
                config.SnackbarConfiguration.ShowCloseIcon = true;
                config.SnackbarConfiguration.VisibleStateDuration = 10000;
                config.SnackbarConfiguration.HideTransitionDuration = 500;
                config.SnackbarConfiguration.ShowTransitionDuration = 500;
                config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
            });
            
            services.AddScoped<AuthenticationStateProvider, CustomAuthenticationProvider>();

            services.AddAuthorizationCore();

            services.AddScoped<ILocalStorageService, LocalStorageService>();

            services.AddHttpClient<IClientService, ClientService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<IAccountService, AccountService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<IUserService, UserService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<IQueueService, QueueService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<IAttendantService, AttendantService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<IQueueMemberService, QueueMemberService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<INumberRouteService, NumberRouteService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<ICallFlowService, CallFlowService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<ICallerIdPoolsService, CallerIdPoolsService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<IMaintenanceService, MaintenanceService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });

            services.AddHttpClient<IBlockNumberService, BlockNumberService>(client =>
            {
                client.BaseAddress = new Uri(Configuration["apiUrl"]);
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}