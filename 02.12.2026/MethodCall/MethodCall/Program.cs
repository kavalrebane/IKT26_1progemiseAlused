namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //tee meetod SayHello ja SayGoodbye
            //mõlema meetodi sees on tekst, mis ütlevad vastavalt 
            //Hello ja Goodbye
            //peale seda tuleb meetod valja kutsuda

            

            
            
                SayHello();
            
            
            
                SayGoodbye();
            

        }
        static void SayHello()
        {
            Console.WriteLine("Hello");
        }

        static void SayGoodbye()
        {
            Console.WriteLine("Goodbye");
        }
    }
}
