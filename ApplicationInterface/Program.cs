using System;
using ShapeFigure;
using TriangleFigure;
using RectangleFigure;
using CircleFigure;
using CollectionOfFiguress;

class ApplicationInterface
{
    static CollectionOfFigures col = new CollectionOfFigures();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n----Menu-----");
            Console.WriteLine("1. Add shape");
            Console.WriteLine("2. Remove shape");
            Console.WriteLine("3. Show All");
            Console.WriteLine("4. Show by type");
            Console.WriteLine("5. Sum all areas");
            Console.WriteLine("6. Sum by type");
            Console.WriteLine("7. Save");
            Console.WriteLine("8. Load");
            Console.WriteLine("0. Exit");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": Add(); break;

                case "2":
                    Console.Write("Index: ");
                    col.RemoveAt(int.Parse(Console.ReadLine()));
                    break;

                case "3":
                    col.ShowAll();
                    break;

                case "4":
                    Console.WriteLine("1 Triangle 2 Rectangle 3 Circle");
                    char t = (char)Console.Read();
                    Console.ReadLine();
                    col.ShowByType(t);
                    break;

                case "5":
                    Console.WriteLine("Sum = " + col.TotalArea());
                    break;

                case "6":
                    Console.WriteLine("1 Triangle 2 Rectangle 3 Circle");
                    char t2 = (char)Console.Read();
                    Console.ReadLine();
                    Console.WriteLine("Sum = " + col.AreaByType(t2));
                    break;

                case "7":
                    col.SaveAll("file.txt");
                    break;

                case "8":
                    col.LoadAll("file.txt");
                    break;

                case "0":
                    return;
            }
        }
    }

    
    static void Add()
    {
        Console.WriteLine("1 Triangle 2 Rectangle 3 Circle");
        char s = (char)Console.Read();
        Console.ReadLine();

        Shape f = null;

        if (s == '1')
        {
            f = new Triangle();
            f.SetDimension(5, 10);
        }
        else if (s == '2')
        {
            f = new Rectangle();
            f.SetDimension(4, 6);
        }
        else if (s == '3')
        {
            f = new Circle();
            f.SetDimension(3, 0); 
        }

        if (f != null)
            col.Add(f);
    }
}