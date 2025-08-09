using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_Session4_OOP
{
    internal interface IRectangle: Ishape
    {
        public double Height { get; set; }
        public double Width { get; set; }
    }
}
