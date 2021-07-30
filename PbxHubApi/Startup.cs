using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
//using PbxHubApi.Common.Databases.Microsoft.Pbx.PbxHubService;
using PbxHubApi.Common.Databases.Microsoft.PbxSound.Data;
using System.IO;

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
            //contractor specific database connections
            services.AddDbContext<CdynePBXContext>(opt => opt.UseSqlServer("Data Source=ORF1SVDPBX166;Initial Catalog=CdynePBX;User ID=pbxuser; Password=Fj239GF^2"));
            services.AddDbContext<CdynePBXSoundContext>(opt => opt.UseSqlServer("Data Source=ORF1SVDPBX166;Initial Catalog=CdynePBXSound;User ID=pbxuser; Password=Fj239GF^2"));

            //dev/dev connections
            //services.AddDbContext<CdynePBXContext>(opt => opt.UseSqlServer("Data Source=CCORF2SQDEV\\DEV;Initial Catalog=CdynePBX;User ID=pbxuser; Password=Fj239GF^2"));
            //services.AddDbContext<CdynePBXSoundContext>(opt => opt.UseSqlServer("Data Source=CCORF2SQDEV\\DEV;Initial Catalog=CdynePBXSound;User ID=pbxuser; Password=Fj239GF^2"));

            //services.AddDbContext<CdynePBXContext>(opt => opt.UseSqlServer("Data Source=DESKTOP-MQ7Q7CF\\SQLEXPRESS;Initial Catalog=CdynePBX;User ID=bohan;Password=dev1121"));
            //services.AddDbContext<CdynePBXSoundContext>(opt => opt.UseSqlServer("Data Source=DESKTOP-MQ7Q7CF\\SQLEXPRESS;Initial Catalog=CdynePBXSound;User ID=bohan;Password=dev1121"));

            services.AddControllers();
            services.AddSwaggerGen(c =>
            {
                //c.EnableAnnotations();
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "PbxHubApi", Version = "v1" });
                var filePath = Path.Combine(System.AppContext.BaseDirectory, "PbxHubApi.xml");
                c.IncludeXmlComments(filePath);
            });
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

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
