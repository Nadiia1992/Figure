using System;
using System.IO;
using ShapeFigure;

namespace RectangleFigure
{
    public class Rectangle : Shape
    {
        public override double Area()
        {
            return x * y;
        }

        public override void Show()
        {
            Console.WriteLine("Area of rectangle: " + Area());
        }

        public override void Save(StreamWriter sw)
        {
            sw.WriteLine("Rectangle " + x + " " + y);
        }

        public override void Load(string[] data)
        {
            x = double.Parse(data[1]);
            y = double.Parse(data[2]);
        }
    }
}