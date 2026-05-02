using System;
using ShapeFigure;


namespace TriangleFigure
{
    public class Triangle : Shape
    {
        public override double Area()
        {
            return x * 0.5 * y;
        }

        public override void Show()
        {
            Console.WriteLine("Area of triangle: " + Area());
        }

        public override void Save(StreamWriter sw)
        {
            sw.WriteLine("Triangle " + x + " " + y);
        }

        public override void Load(string[] data)
        {
            x = double.Parse(data[1]);
            y = double.Parse(data[2]);
        }
    }
}