using _6Draw.Data.Model;
using _6Draw.Web.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Services
{
    public interface IDrawService
    {
        public Task<Draw[]> GetDraw(int id);
        public Task<Draw[]> GetDrawByAccessCode(string accessCode);
        public Task CreateDraw();
    }
}
