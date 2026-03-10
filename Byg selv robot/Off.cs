using System;
using System.Collections.Generic;
using System.Text;

namespace Byg_selv_robot
{
  public class Off
    {


        public Off()
        {


        }


        public void TurnOff()
        {

            Console.WriteLine("Your rebot is shutting down , please wait ");
            Console.WriteLine("Saving the good memories  ");
            Thread.Sleep(2000);
            Console.WriteLine("Clearing my RAM ");
            Thread.Sleep(3000);
            Console.WriteLine("Shutting down my drivers ");
            Thread.Sleep(2000);
            Console.WriteLine("Taking a last look at you  ");
            Thread.Sleep(1000);
            Console.WriteLine("The system has been shutdown now . bye ");
            Console.ReadKey();

        }

    }
    
    
   
}
