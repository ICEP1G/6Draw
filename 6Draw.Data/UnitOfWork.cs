using _6Draw.Data.Model;
using _6Draw.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly _6DrawDbContext _context;
        public IPlayedGridRepository PlayedGrids { get; set; }
        public IDrawRepository Draws { get; set; }

        public UnitOfWork(_6DrawDbContext context)
        {
            _context = context;
            PlayedGrids = new PlayedGridRepository(_context);
            Draws = new DrawRepository(_context);
        }


        public async Task<int> Complete()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

    }
}
