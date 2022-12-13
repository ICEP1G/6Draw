using _6Draw.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Repositories
{
    public interface IPlayedGridRepository : IRepository<PlayedGrid>
    {

        Task<PlayedGrid> GetByAccessCodeReloaded(Func<PlayedGrid, bool> predicate);
    }

    

}
