namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali numbriga meetod");
            Console.WriteLine("1. For Loop");
            Console.WriteLine("2. While loop");

            string input = Console.ReadLine();



            if (input == "1")
            {
                ForLoop();
            }
            else if (input == "2")
            {
                WhileLoop();
            }
            else
            {
                Console.WriteLine("Vale valik");
            }


            ForLoop();

            WhileLoop();
            //kasutaja saab valida if ja else kahe meetodi vahel
        }

        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast for loop");

            }

        }

        //meetod nimega WhileLoop ja kolm korda ütleb,
        //et Tere tulemast While Loop
        static void WhileLoop()
        {
            int nr = 0;

            do
            {
                Console.WriteLine("tere tulemast While Loop");
                nr++;
            } while (nr > 3);
        }

    }

}
