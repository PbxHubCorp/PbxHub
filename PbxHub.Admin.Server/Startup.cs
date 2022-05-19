using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Net.Http;
using Blazored.LocalStorage;
using Hangfire;
using Hangfire.PostgreSql;
using MudBlazor;
using MudBlazor.Services;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Middlewares;
using PbxHub.Hangfire;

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
                })
                .AddScoped<INotificationService, NotificationService>();

            services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri(Configuration["apiUrl"])
            });

            services.AddHttpClientServices();

            services.AddBlazoredLocalStorage();
            services.AddAuthorizationCore();
            services.AddScoped<AuthenticationStateProvider, AuthStateProvider>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddHangfireServerConnection(Configuration.GetConnectionString("SchedulerConnection")); //used for fetching dashboard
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
            app.UseHangfireDashboard("/admin/hangfire");

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }

    public static class Installer
    {
        public static IServiceCollection AddHttpClientServices(this IServiceCollection serviceCollection)
        {
            serviceCollection
                .AddScoped<ICampaignService, CampaignService>();

            serviceCollection
                .AddScoped<IAuthService, AuthService>();

            serviceCollection
                .AddScoped<IClientsService, ClientsService>();

            serviceCollection
                .AddScoped<IAutoAttendantsService, AutoAttendantsService>();

            serviceCollection
                .AddScoped<IUsersService, UsersService>();

            serviceCollection
                .AddScoped<IQueuesService, QueuesService>();

            serviceCollection
                .AddScoped<ICallerIdPoolsService, CallerIdPoolsService>();

            serviceCollection
                .AddScoped<ICallFlowsService, CallFlowsService>();

            serviceCollection
                .AddScoped<INumberRoutesService, NumberRoutesService>();

            serviceCollection
                .AddScoped<IBlockNumbersService, BlockNumbersService>();

            serviceCollection
                .AddScoped<ISoundFilesService, SoundFilesService>();

            serviceCollection
                .AddScoped<IReportingService, ReportingService>();

            serviceCollection
                .AddScoped<IMaintenanceService, MaintenanceService>();

            serviceCollection
                .AddScoped<IToolTipService, ToolTipService>();

            return serviceCollection;
        }
    }
}