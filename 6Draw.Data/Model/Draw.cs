using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Model
{
    public class Draw : Grid
    {
        public override int Id { get; set; }
        public override int? SelectedNumberOne { get; set; }
        public override int? SelectedNumberTwo { get; set; }
        public override int? SelectedNumberThree { get; set; }
        public override int? SelectedNumberFour { get; set; }
        public override int? SelectedNumberFive { get; set; }
        public override int? SelectedNumberSix { get; set; }
        public DateTime Date { get; set; }
        public List<PlayedGrid>? PlayerGrids { get; set; }
    }
}
