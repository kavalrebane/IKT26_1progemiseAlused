namespace geomeetria_töö_Aron_Randmäe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("vali numbriga meetod");
            Console.WriteLine("1. Pyramid");
            Console.WriteLine("2. rectangle");
            Console.WriteLine("3. square");
            Console.WriteLine("4. Trapets");

            string input = Console.ReadLine();

            if (input == "1")
            {
                Pyramid();
            }
            else if(input == "2")
            {
                rectangle();
            }
            else if (input == "3")
            {
                square();
            }
            else if(input == "4")
            {
                trapets();
            }
            else
            {
                Console.WriteLine("Sisestasid vale arvu");
            }
            
            
            
        }

        static void Pyramid()
        {
            Console.WriteLine("püramiid");
            Console.WriteLine("---------");
            Console.WriteLine("\n\n");
            Console.WriteLine("Sisesta suurus");

            int i, j, n;

            n = Convert.ToInt16(Console.ReadLine());

            for (i = 0; i <= n; i++)
            {
                for (j = 1; j <= n - i; j++)
                {

                    Console.Write(" ");
                }
                for (j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
            double alus = 2 * n - 1; 
            double korgus = n;

            
            double haar = Math.Sqrt(Math.Pow(alus / 2.0, 2) + Math.Pow(korgus, 2));
            double umbermoot2D = alus + 2 * haar;

            
            double pohjaPindala = alus * alus;
            
            double kuljePindala = 4 * (alus * haar / 2.0);
            double taisPindala3D = pohjaPindala + kuljePindala;

            Console.WriteLine($"\n2D ümbermõõt: {umbermoot2D:F2}");
            Console.WriteLine($"3D täispindala (ruutpüramiidina): {taisPindala3D:F2}");


        }
        static void rectangle()
        {
            Console.WriteLine("Sisesta ristküliku kahe külje mõõdud!");
            Console.WriteLine("Pikkus");
            double height = double.Parse(Console.ReadLine());
            Console.WriteLine("Laius");
            double width = double.Parse(Console.ReadLine());

            for (int row = 1; row <= height; row++)
            {
                for (int column = 1; column <= width; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }

            double circumference = width + width + height + height;
            Console.WriteLine($"ümbermõõt: {circumference:F2}");
            double area = width * height;
            Console.WriteLine($"pindala: {area:F2}");


        }
        static void square()
        {
            Console.WriteLine("\nRuut");
            Console.WriteLine("---------");
            Console.Write("Sisesta ruudu külje pikkus: ");
            int side = int.Parse(Console.ReadLine());

            for (int row = 1; row <= side; row++)
            {
                for (int column = 1; column <= side; column++)
                {
                    Console.Write("* "); 
                }
                Console.WriteLine();
            }

            double circumference = 4 * side;
            double area = side * side;

            Console.WriteLine($"\nÜmbermõõt: {circumference:F2}");
            Console.WriteLine($"Pindala: {area:F2}");

        }
        static void trapets()
        {

            Console.WriteLine("\nTrapets");
            Console.WriteLine("---------");
            Console.Write("Sisesta alumise aluse pikkus (a): ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Sisesta ülemise aluse pikkus (b): ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Sisesta esimese haara pikkus (c): ");
            double c = double.Parse(Console.ReadLine());
            Console.Write("Sisesta teise haara pikkus (d): ");
            double d = double.Parse(Console.ReadLine());
            Console.Write("Sisesta trapetsi kõrgus (h): ");
            double h = double.Parse(Console.ReadLine());

            double circumference = a + b + c + d;
            double area = ((a + b) / 2.0) * h;

            Console.WriteLine($"\nTrapetsi ümbermõõt: {circumference:F2}");
            Console.WriteLine($"Trapetsi pindala: {area:F2}");
        }
    }
}
