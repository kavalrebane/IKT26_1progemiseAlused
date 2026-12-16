namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            FileWordReader();
        }

        static void FileWordReader()
        {
            string line;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    int count = 0;
                    while (sr.EndOfStream == false) 
                    {

                        count++; // lisab ühe numbri juurde
                        line = sr.ReadLine();
                        //Length loeb tähemärkide arvu line muutujas
                        Console.WriteLine($"{count + " "} {line} {line.Length}");
                    }
                    sr.Close(); //faili lugemise lõpetamine
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("faili ei saa lugeda");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}
