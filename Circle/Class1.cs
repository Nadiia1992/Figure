using System;
using System.IO;
using ShapeFigure;

namespace CircleFigure
{
    public class Circle : Shape
    {
 
        public override double Area()
        {
            return 3.14 * x * x;
        }

        public override void Show()
        {
            Console.WriteLine("Area of circle: " + Area());
        }

        public override void Save(StreamWriter sw)
        {
            sw.WriteLine("Circle " + x + " " + y + "");
        }

        public override void Load(string[] data)
        {
            x = double.Parse(data[1]);
            y = double.Parse(data[2]);
           
        }
    }
}