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
        /// <summary>
        /// Return an instance of a Data Transfert Object Draw by his Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<DrawDTO> GetDraw(int id);

        /// <summary>
        /// Return an instance of a Data Transfert Object Draw by a PlayedGrid AccessCode
        /// </summary>
        /// <param name="accessCode"></param>
        /// <returns></returns>
        public Task<DrawDTO> GetDrawByAccessCode(string accessCode);

        /// <summary>
        /// Return an instance of a Data Transfert Object who represent the last Draw created
        /// </summary>
        /// <returns></returns>
        public Task<DrawDTO> GetTheLastDraw();

        ///// <summary>
        ///// Retrieve an instance of a Data Transfert Object Draw to create a real object Draw
        ///// </summary>
        ///// <param name="drawDTO"></param>
        ///// <returns></returns>
        //public Task<bool> CreateDraw(DrawDTO drawDTO);
    }
}
