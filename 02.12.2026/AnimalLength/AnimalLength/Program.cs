namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //>>>>>>>>>>>>>>
            //Koer, kass, jänes, sipelgasiil, ja lendorav hakkasid vaidlema,
            //Kellel on kõige pikem nimetus. Koosta programm, kus on antud loomanimedejärjend
            //Loo meetod, mis saab argumendina ette looma nime ja tagastab(mitte ei trüki)
            //selle pikkuse. Lase programmil kutsuda metod välja
            //iga loomanimede järjendielemendiga ja trükib ekraanile nime pikkuse.
            //Pärast pikkuste kontrollimist peab programm väljastama kõige pikema loomanime
            //(võrdsete pikkuste puhul võib esitada vaid ühe pikimatest).

            //1. masiivi tegemine
            string[] animalName = { "Koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            //2. programm peab aru saama sõna pikkusest 
            int longerName = animalName[0].Length;
            string longerNameString = animalName[0];
            //3. for loop tuleb teha, et saaks nimede pikkusest omavahel võrrelda
            //for loopi see tuleks kasutada if-1
            for (int i = 0; i < animalName.Length; i++)
            {
                //tuleb kasutada if-i
                //selle sees vaadatakse, kas longerName on väiksem võrreldes
                //uue nimega, mida hakatakse võrdlema
                int currentLength = AnimalLength(animalName[i]);
                Console.WriteLine($"{animalName[i]} = {currentLength}");

                if (longerName < currentLength)
                {
                    longerName = currentLength;
                    longerNameString = animalName[i];
                }
                
            }
            Console.WriteLine($" Kõige pikem loomanimi on: {longerNameString}");
        }
        //4. teed meetodi
        static int AnimalLength(string animalName)
        {
            return animalName.Length;
        }
    }
}
