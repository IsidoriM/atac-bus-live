using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace WriteLog.Models
{
    public partial class appDbContext : DbContext
    {
        public string strConf { get; set; }

        public appDbContext()
            : base("name=DBConnectionString")
        {
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<LogLandscape> LogLandscape { get; set; }
    }
}
