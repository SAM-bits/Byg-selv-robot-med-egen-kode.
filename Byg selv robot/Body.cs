using System;
using System.Collections.Generic;
using System.Text;

namespace Byg_selv_med_Class_prøve
{
    public class Body
    {


        public Body()
        {


        }

        public void HeartBeat()
        {

            Console.WriteLine("Robotten Saif has now started");
            Console.WriteLine("Loading my start up-files ");
            Thread.Sleep(2000);
            Console.WriteLine("Loading logic ");
            Thread.Sleep(3000);
            Console.WriteLine("Loading drivers ");
            Thread.Sleep(2000);
            Console.WriteLine("Clearing my Memory and optimizing  ");
            Thread.Sleep(1000);
            Console.WriteLine("Loading has been completed . what can i do for you ? ");
            Console.ReadKey();



        }

    }
}
