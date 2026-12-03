using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Puls.Data;

public class PulsDbContextFactory : IDesignTimeDbContextFactory<PulsDbContext>
{
    public PulsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PulsDbContext>().UseSqlServer().Options;

        return new PulsDbContext(options);
    }
}
