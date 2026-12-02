namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //vaja teha string array H, e, l, l, o
            //kasuta for loopi iga tähe välja printimisel

            string[] hello = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < hello.Length; i++)
            {
                Console.WriteLine(hello[i]);
            }

            Console.WriteLine("-----------------------");
            //kasutage foreachi, et saada sama tulemus
            foreach (string letter in hello)
            {
                Console.WriteLine(letter);
            }

        }
    }
}
