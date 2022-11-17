using _6Draw.Data.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data
{
    public class _6DrawDbContext : DbContext
    {
        public _6DrawDbContext(DbContextOptions options) : base(options)
        {

        }

        DbSet<PlayedGrid> PlayedGrids { get; set; }
        DbSet<Draw> Draws { get; set; }
    }
}
