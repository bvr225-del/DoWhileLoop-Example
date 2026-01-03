using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoWhileLoop_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Syntax:-
           ===========
initialization
do
{
Increment /decrement;
}
While (condition);




Note: do while  loop will always be executed at least once, even if the condition is false,
     because the code block is executed before the condition is tested
           */
            Console.WriteLine("do while loop program started");
            Console.WriteLine("*****************************");
            //real example wuth dowhile usage
            int i = 1;//initialization(or) variable declaration and along with assign the value
            do   //it will executed at least once, even if the condition is false
            {
                Console.WriteLine(i);//statements
                i++;//Increment the value=>i++=>meaning is=>i=i+1;
            }
            while (i <= 10);//while(condition)


            Console.WriteLine("do while loop program ended");
            Console.ReadLine();
        }
    }
}
