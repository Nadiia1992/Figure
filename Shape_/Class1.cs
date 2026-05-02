using System;
using System.IO;

namespace ShapeFigure
{

    public abstract class Shape
    {
        protected double x;
        protected double y;

        public void SetDimension(double i, double j)
        {
            x = i;
            y = j;
        }

        public abstract double Area();
        public abstract void Show();
        public abstract void Save(StreamWriter sw);
        public abstract void Load(string[] data);
    }
}