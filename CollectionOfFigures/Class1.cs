using System;
using System.IO;
using ShapeFigure;
using TriangleFigure;
using RectangleFigure;
using CircleFigure;

namespace CollectionOfFiguress
{
    public class CollectionOfFigures
    {
        private Shape[] arr = new Shape[100];
        private int count = 0;

       
        public void Add(Shape s)
        {
            if (count < arr.Length)
                arr[count++] = s;
        }

        
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count) return;

            for (int i = index; i < count - 1; i++)
                arr[i] = arr[i + 1];

            count--;
        }

        
        public void ShowAll()
        {
            for (int i = 0; i < count; i++)
                arr[i].Show();
        }

        
        public void ShowByType(char t)
        {
            for (int i = 0; i < count; i++)
            {
                if (t == '1' && arr[i] is Triangle)
                    arr[i].Show();

                if (t == '2' && arr[i] is Rectangle)
                    arr[i].Show();

                if (t == '3' && arr[i] is Circle)
                    arr[i].Show();
            }
        }

        
        public double TotalArea()
        {
            double sum = 0;

            for (int i = 0; i < count; i++)
                sum += arr[i].Area();

            return sum;
        }

        
        public double AreaByType(char t)
        {
            double sum = 0;

            for (int i = 0; i < count; i++)
            {
                if (t == '1' && arr[i] is Triangle)
                    sum += arr[i].Area();

                if (t == '2' && arr[i] is Rectangle)
                    sum += arr[i].Area();

                if (t == '3' && arr[i] is Circle)
                    sum += arr[i].Area();
            }

            return sum;
        }

        
        public void SaveAll(string file)
        {
            using (StreamWriter sw = new StreamWriter(file))
            {
                for (int i = 0; i < count; i++)
                    arr[i].Save(sw);
            }
        }

        
        public void LoadAll(string file)
        {
            string[] lines = File.ReadAllLines(file);
            count = 0;

            foreach (string line in lines)
            {
                string[] d = line.Split(' ');
                Shape s = null;

                if (d[0] == "Triangle") s = new Triangle();
                if (d[0] == "Rectangle") s = new Rectangle();
                if (d[0] == "Circle") s = new Circle();

                if (s != null)
                {
                    s.Load(d);
                    arr[count++] = s;
                }
            }
        }
    }
}
