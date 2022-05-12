using Microsoft.EntityFrameworkCore;
using PbxHub.Scheduler;
using Hangfire;
using Hangfire.PostgreSql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var schedulerConnection = builder.Configuration.GetConnectionString("SchedulerConnection");
builder.Services
    .AddEntityFrameworkNpgsql()
    .AddDbContext<SchedulerDbContext>(options => { options.UseNpgsql(schedulerConnection); });

builder.Services
    .AddHangfire(options => options
        .UsePostgreSqlStorage(schedulerConnection))
        .AddHangfireServer();

builder.Services.RegisterAppServices(builder.Configuration);

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseHangfireDashboard("/dashboard"); //Will be available under http://localhost:5000/hangfire"

app.Run();
