using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    public class MCM_DBContextFactory : IDesignTimeDbContextFactory<MCM_DBContext>
    {
        public MCM_DBContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MCM_DBContext>();
            optionsBuilder.UseSqlite(CoreSettings.ConnectionString);

            return new MCM_DBContext(optionsBuilder.Options);
        }
    }

}
