using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioAutomate.Library.Models
{
    internal class Labware
    {
        public string Name { get; set; }
        public double Height { get; set; }

        public double Width { get; set; }
        public double Length { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public int Wells { get; set; }
        public double ZOffSet { get; set; }
        public double LidOffSet { get; set; }


    }
}
