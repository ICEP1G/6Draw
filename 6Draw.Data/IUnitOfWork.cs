using _6Draw.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data
{
    public interface IUnitOfWork : IDisposable
    {
        IPlayedGridRepository PlayedGrids { get; }
        IDrawRepository Draws { get; }
        Task<int> Complete();
    }
}
