using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Model
{
    public abstract class Grid
    {
        public abstract int Id { get; set; }
        public abstract string? Numbers { get; set; }
    }
}
