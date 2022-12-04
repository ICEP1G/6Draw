using _6Draw.Data.Model;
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


        public Draw GetLastDraw()
        {
            return Context.Set<Draw>().OrderByDescending(d => d.Id).FirstOrDefault();
        }


        public _6DrawDbContext _6DrawContext
        {
            get { return Context as _6DrawDbContext; }
        }

        
    }
}
