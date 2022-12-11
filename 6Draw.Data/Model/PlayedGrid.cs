using CSharpVitamins;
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
        public PlayedGrid(string numbers)
        {
            Numbers = numbers;
            AccessCode = GenerateShortGUID();
        }

        [Key]
        public override int Id { get; set; }
        [MaxLength(30)]
        public override string? Numbers { get; set; }
        [MaxLength(30)]
        public string AccessCode { get; set; }
        public int? RightNumbers { get; set; }
        public float? GainEarned { get; set; }
        public int DrawId { get; set; }
        public Draw Draw { get; set; }



        public static string GenerateShortGUID()
        {
            Guid guid = Guid.NewGuid();
            ShortGuid shortGuid = guid;

            return shortGuid.ToString();
        }
    }
}
