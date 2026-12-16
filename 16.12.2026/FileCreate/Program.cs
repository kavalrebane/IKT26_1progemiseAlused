namespace FileCreate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjutab faili konsooli");

            string FilePath = "C:/Users/opilane/Desktop/WritToFile";
            string input = Console.ReadLine();

            File.WriteAllText(FilePath, input);
        }
    }
}
