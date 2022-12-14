using _6Draw.Data.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Repositories
{
    public class DrawRepository : Repository<Draw> ,IDrawRepository
    {
        public DrawRepository(_6DrawDbContext context) : base(context)
        {

        }


        public async Task<Draw> GetLastDraw()
        {
            return await Context.Set<Draw>().Include(d => d.PlayerGrids).OrderByDescending(d => d.Id).FirstOrDefaultAsync();
        }

        public async Task<Draw> GetLastDrawReloaded()
        {
            var draw = Context.Set<Draw>().OrderByDescending(d => d.Id).FirstOrDefaultAsync();
            Context.Entry(draw).Reload();

            return await draw;
        }



        public _6DrawDbContext _6DrawContext
        {
            get { return Context as _6DrawDbContext; }
        }

        
    }
}
