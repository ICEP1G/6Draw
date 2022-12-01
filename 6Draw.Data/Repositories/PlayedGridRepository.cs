using _6Draw.Data.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Repositories
{
    public class PlayedGridRepository : Repository<PlayedGrid>, IPlayedGridRepository
    {
        public PlayedGridRepository(_6DrawDbContext context) : base(context)
        {

        }



        public _6DrawDbContext _6DrawContext
        {
            get { return Context as _6DrawDbContext;}
        }
    }
}
