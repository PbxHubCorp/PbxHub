using Microsoft.EntityFrameworkCore;

namespace PbxHub.Scheduler;

public class SchedulerDbContext : DbContext
{
    public SchedulerDbContext(DbContextOptions<SchedulerDbContext> options)
        : base(options)
    {
    }
}