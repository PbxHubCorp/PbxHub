using Microsoft.EntityFrameworkCore;

namespace PbxHub.Hangfire;

public class DefaultDbContext : DbContext
{
    public DefaultDbContext(DbContextOptions<DefaultDbContext> options)
        : base(options) { }
}