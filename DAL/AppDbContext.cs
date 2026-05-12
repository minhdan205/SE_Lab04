using DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=MyConnectionString")
        {
        }

        public DbSet<Customer> Customers { get; set; }
    }
}
