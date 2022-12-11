using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Web.Shared
{
    public class DrawDTO
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(30)]
        public string? Numbers { get; set; }
        public float Gain { get; set; }
        public DateTime Date { get; set; }
    }
}
