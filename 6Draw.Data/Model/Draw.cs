using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Model
{
    public class Draw : Grid
    {
        public Draw()
        {
            Gain = 10;
            Date = DateTime.UtcNow;
        }

        [Key]
        public override int Id { get; set; }
        [MaxLength(30)]
        public override string? Numbers { get; set; }
        public float Gain { get; set; }
        public DateTime Date { get; set; }
        public List<PlayedGrid>? PlayerGrids { get; set; } = new List<PlayedGrid>();
    }
}
