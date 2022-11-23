using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Model
{
    public class PlayedGrid : Grid
    {
        public PlayedGrid(string numbers, string accessCode)
        {
            Numbers = numbers;
            AccessCode = accessCode;
        }

        [Key]
        public override int Id { get; set; }
        [MaxLength(30)]
        public override string? Numbers { get; set; }
        [MaxLength(30)]
        public string AccessCode { get; set; }
        public int DrawId { get; set; }
        public Draw Draw { get; set; }
    }
}
