using Hangfire;
using PbxHub.Hangfire.Server.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .RegisterHangfireServer(builder.Configuration)
    .RegisterStorage(builder.Configuration);

var app = builder.Build();

app.UseHangfireDashboard(); // url/hangfire

//app.MapGet("/", () => "Hello World!");

app.Run();
