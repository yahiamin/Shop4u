using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Shop4u.Models
{
    public class shopContext : DbContext
    {
        public shopContext() : base("name=shopbase") { }
        
        public DbSet<product> products { get; set; }
    }
}