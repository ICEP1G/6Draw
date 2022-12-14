using _6Draw.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Repositories
{
    public interface IDrawRepository : IRepository<Draw>
    {
        Task<Draw> GetLastDraw();
        Task<Draw> GetLastDrawReloaded();

    }
}
