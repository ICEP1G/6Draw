using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Web.Shared
{
    public class PlayedGridDTO
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(30)]
        public string? Numbers { get; set; }
        [MaxLength(30)]
        public string? AccessCode { get; set; }
        public int? RightNumbers { get; set; }
        public float? GainEarned { get; set; }
        public int DrawId { get; set; }
    }
}
