using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OnlineShopping1.Models;

namespace OnlineShopping1.Data
{
    public class OnlineShopping1Context : DbContext
    {
        public OnlineShopping1Context (DbContextOptions<OnlineShopping1Context> options)
            : base(options)
        {
        }

        public DbSet<OnlineShopping1.Models.Category> Category { get; set; } = default!;
        public DbSet<OnlineShopping1.Models.Product> Product { get; set; } = default!;
        public DbSet<OnlineShopping1.Models.User> User { get; set; } = default!;
    }
}
