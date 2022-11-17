using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Data.Model
{
    public class PlayedGrid : Grid
    {
        public PlayedGrid(int? selectedNumberOne, int? selectedNumberTwo, int? selectedNumberThree, int? selectedNumberFour,
            int? selectedNumberFive, int? selectedNumberSix, string accessCode)
        {
            SelectedNumberOne = selectedNumberOne;
            SelectedNumberTwo = selectedNumberTwo;
            SelectedNumberThree = selectedNumberThree;
            SelectedNumberFour = selectedNumberFour;
            SelectedNumberFive = selectedNumberFive;
            SelectedNumberSix = selectedNumberSix;
            AccessCode = accessCode;
        }

        public override int Id { get; set; }
        public override int? SelectedNumberOne { get; set; }
        public override int? SelectedNumberTwo { get; set; }
        public override int? SelectedNumberThree { get; set; }
        public override int? SelectedNumberFour { get; set; }
        public override int? SelectedNumberFive { get; set; }
        public override int? SelectedNumberSix { get; set; }
        public string AccessCode { get; set; }
        public int DrawId { get; set; }
        public Draw Draw { get; set; }
    }
}
