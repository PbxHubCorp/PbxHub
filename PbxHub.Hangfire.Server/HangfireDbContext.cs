using Microsoft.EntityFrameworkCore;

namespace PbxHub.Hangfire.Server;

public class HangfireDbContext : DbContext
{
    public HangfireDbContext(DbContextOptions<HangfireDbContext> options)
    : base(options) { }
}