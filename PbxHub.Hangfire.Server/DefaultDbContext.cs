using Microsoft.EntityFrameworkCore;

namespace PbxHub.Hangfire.Server;

public class DefaultDbContext : DbContext
{
    public DefaultDbContext(DbContextOptions<DefaultDbContext> options)
        : base(options) { }
}