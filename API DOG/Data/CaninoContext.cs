using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using API_DOG.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api_dog.Data
{
    public class CaninoContext : DbContext
    {
        public CaninoContext (DbContextOptions<CaninoContext> options) : base(options)
        {

        }

        public DbSet<Dog> Dogs { get; set; }
    }
}