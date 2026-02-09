using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EpsilonWebApp.Models;

namespace EpsilonWebApp.Data
{
    public class EpsilonWebAppContext : DbContext
    {
        public EpsilonWebAppContext (DbContextOptions<EpsilonWebAppContext> options)
            : base(options)
        {
        }

        public DbSet<EpsilonWebApp.Models.Customer> Customer { get; set; } = default!;
        public DbSet<EpsilonWebApp.Models.User> Users { get; set; } = default!;
        public DbSet<EpsilonWebApp.Models.Role> Roles { get; set; } = default!;
    }
}
