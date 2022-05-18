using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Services;
using PbxHubApi.Services.Reporting;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.Contexts.Postgresql;
using PbxHubApi.Database.Repos;
using PbxHubApi.Database.Settings;
using PbxHubApi.Repositories;
using Serilog;

namespace PbxHubApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

#if (DEBUG)
            services.AddDbContext<SCdynePBXContext>(opt => opt.UseSqlServer(Configuration.GetConnectionString("PBXDbConnection")));
            services.AddDbContext<SCdynePBXSoundContext>(opt => opt.UseSqlServer(Configuration.GetConnectionString("SoundDbConnection")));
            services.AddDbContext<PCdynePBXSoundContext>(opt => opt.UseNpgsql(Configuration.GetConnectionString("PostgresConnection")));
#else
            //contractor specific database connections
            services.AddDbContext<SCdynePBXContext>(opt => opt.UseSqlServer(Configuration.GetConnectionString("PBXDbConnection")));
            services.AddDbContext<SCdynePBXSoundContext>(opt => opt.UseSqlServer(Configuration.GetConnectionString("SoundDbConnection")));
            services.AddDbContext<PCdynePBXSoundContext>(opt => opt.UseNpgsql(Configuration.GetConnectionString("PostgresConnection")));
#endif
            var logger = CreateLogger(Configuration);

            var tokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ValidAudience = Configuration["JWT:ValidAudience"],
                ValidIssuer = Configuration["JWT:ValidIssuer"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"])),
                ClockSkew = TimeSpan.Zero
            };

            services.AddSingleton(tokenValidationParameters);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = tokenValidationParameters;
            });

            services.AddHttpContextAccessor();

            services.AddSingleton<IUriService>(o =>
            {
                var accessor = o.GetRequiredService<IHttpContextAccessor>();
                var request = accessor.HttpContext.Request;
                var uri = string.Concat(request.Scheme, "://", request.Host.ToUriComponent());
                return new UriService(uri);
            });

            services.AddControllers();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "PbxHubApi", Version = "v1" });
                var filePath = Path.Combine(AppContext.BaseDirectory, "PbxHubApi.xml");
                c.IncludeXmlComments(filePath);
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "bearer"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                  {
                    new OpenApiSecurityScheme
                    {
                      Reference = new OpenApiReference
                      {
                        Type=ReferenceType.SecurityScheme,
                        Id="Bearer"
                      }
                    },
                      new string[]{}
                  }
                });


            });

            services.AddTransient<ILogger>(_ => logger);

            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IClientService, ClientService>();

            services.AddScoped<IAutoAttendantService, AutoAttendantService>();

            services.AddScoped<IBlockNumberService, BlockNumberService>();

            services.AddScoped<ICallerIdPoolService, CallerIdPoolService>();

            services.AddScoped<ICallFlowService, CallFlowService>();

            services.AddScoped<INumberRoutingService, NumberRoutingService>();

            services.AddScoped<IQueueMemberService, QueueMemberService>();

            services.AddScoped<IQueueService, QueueService>();

            services.AddScoped<IRootPhoneNumberService, RootPhoneNumberService>();

            services.AddScoped<IUserService, UserService>();

            services.AddScoped<ISoundFileService, SoundFileService>();

            services.AddScoped<IPbxServerService, PbxServerService>();

            services.AddScoped<IStaticPeerService, StaticPeerService>();

            services.AddScoped<IMonitorStorageLocatioinService, MonitorStorageLocationService>();

            services.AddScoped<IReportsService, ReportsService>();

            services.AddScoped<IFiltersService, FiltersService>();

            services.AddScoped<ICallStateFiltersService, CallStateFiltersService>();

            services.AddScoped<IUserStateFiltersService, UserStateFiltersService>();

            services.AddScoped<ICallRecordingService, CallRecordingService>();

            services.AddScoped<ICallRecordingRepo, CallRecordingRepo>();

            services.AddScoped<IMessagingService, MessagingService>();
            
            services.AddFeatureAppSettings(Configuration);
            services.AddRouteDefaultAppSettings(Configuration);
            services.AddCprServerSettings(Configuration);
            services.AddScoped<IPbxControlService, PbxControlService>();

            services.AddAppServices(); // TODO: move all above DI statements to extensions to clean up this method.
            services.AddRepositories();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => { c.DefaultModelsExpandDepth(1); c.SwaggerEndpoint("/swagger/v1/swagger.json", "PbxHubApi v1"); });
            }
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("./v1/swagger.json", "PbxHubApi v1"));

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        private static ILogger CreateLogger(IConfiguration configuration)
        {
            Serilog.Debugging.SelfLog.Enable(msg =>
            {
                Debug.Print(msg);
                Debugger.Break();
            });

            var logConfig = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .WriteTo.Debug();

            logConfig
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithThreadId();

            Log.Logger = logConfig.CreateLogger();
            return Log.Logger;
        }

    }

    internal static class Installer
    {
        internal static IServiceCollection AddFeatureAppSettings(this IServiceCollection services, IConfiguration configuration)
        {
            return services.Configure<AutoAttendantDefaults>(configuration.GetSection("Features:AutoAttendant:Defaults"));
        }

        internal static IServiceCollection AddRouteDefaultAppSettings(this IServiceCollection services, IConfiguration configuration)
        {
            return services.Configure<DigitRouteDefaults>(configuration.GetSection("Features:DigitRoute:Defaults"));
        }
        
        internal static IServiceCollection AddAppServices(this IServiceCollection services)
        {
            return services
                .AddScoped<ICampaignService, CampaignService>();
        }

        internal static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            return services
                .AddScoped<ICampaignRepository, CampaignRepository>();
        }

        internal static IServiceCollection AddCprServerSettings(this IServiceCollection services, IConfiguration configuration)
        {
            return services.Configure<CprServerSettings>(configuration.GetSection("CprServerSettings"));
        }
    }
}
