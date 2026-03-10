using Byg_selv_robot;

namespace Byg_selv_med_Class_prøve
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Robot Saif = new Robot();
            Console.WriteLine("Skriv start for at start robotten Saif ");
            Console.WriteLine("Skriv blink for at få robotten til at blinke til dig  ");
            Console.WriteLine("Skriv walk  for at få robotten at gå  ");
            Console.WriteLine("Skriv wave for at få robotten vinke ");
            Console.WriteLine("Skriv off for at få robotten til at slukke sig selv  ");
            Console.Write("Indtast her : ");
            string input = Console.ReadLine().ToLower();


            if (input == "start")
            {
                Saif.Start();
                Console.ReadKey();


            }

            if (input == "blink")
            {

                Saif.Blink();
                Console.ReadKey();

            }

            if (input == "walk") 
            
            {
                Saif.Walk();
                Console.ReadKey();
            }
            
            if(input == "wave")
            {

                Saif.Wave();
                Console.ReadKey();
            }

            if (input == "off")
            {
                Saif.Off();

            }
        }
    }
}
