using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_Session4_OOP
{
    public class Rectangle : IRectangle
    {
        public double Height { get; set; }
        public double Width { get; set; }
        public double Area 
        { 
            get {  return Height * Width; }
        }

        double Ishape.Area { get ; set; }

        public void DisplayShapInfo()
        {
            Console.WriteLine($"Height : {Height} , Width  : {Width} , Area : {Area}");
        }
    }
}
