using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_Session4_OOP
{
    public class Circle : ICircle
    {
        public double Radius { get; set; }
        public double Area 
        {
            get { return Math.PI * Radius * Radius; }
        }

        double Ishape.Area { get ; set ; }

        public void DisplayShapInfo()
        {
            Console.WriteLine($"Circle with Radius : {Radius} , Area : {Area}");
        }
    }
}
