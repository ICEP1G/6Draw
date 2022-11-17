using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Model
{
    public abstract class Grid
    {
        public abstract int Id { get; set; }
        public abstract int? SelectedNumberOne { get; set; }
        public abstract int? SelectedNumberTwo { get; set; }
        public abstract int? SelectedNumberThree { get; set; }
        public abstract int? SelectedNumberFour { get; set; }
        public abstract int? SelectedNumberFive { get; set; }
        public abstract int? SelectedNumberSix { get; set; }
    }
}
