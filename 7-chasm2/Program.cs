using System;
using System.Threading; // Is it going to use Thread.Sleep without the System.Threading before it?

namespace _7_chasm2
{
    internal class Program
    {   
        // Seen this before
        static int ReadMind()
        {
            int number = 0;
            string numberText = "";
            bool isNumber = false;

            Console.WriteLine("There's a chasm ahead. It seems sentient. It pierces your mind searching for a number... ");

            while (isNumber == false)
            {
                numberText = Console.ReadLine();
                isNumber = int.TryParse(numberText, out number);
                if (isNumber == true)
                {
                    Console.WriteLine("The chasm is " + number + " meters wide...");
                }
                else
                {
                    Console.WriteLine("It finds something... but not a number... It tries again...");
                }
            }

            return number;
        }

        // Another function declaration, but this one reads input and gives back a string of characters (text)
        static string ReadEcho()
        {
            Console.WriteLine("You approach the chasm and yell: ");
            string echo = Console.ReadLine();
            return echo;
        }

        static void Main(string[] args)
        {
            int number = ReadMind(); 
            string echo = ReadEcho();

            Console.WriteLine("And you hear back...");

            // Looks very similar to the other chasm... the `for` has no ; at the end, but does have ; inside it
            // It looks like there are three SECTIONS to it:
            // for (A; B; C)
            //
            // part A = runs only once, when the `for` starts. Declares a variable called counter that stores integer number values, starts the counter at 0.
            // part B = runs every time `for` repeats. Continues repeating while counter < number.
            // part C = runs AFTER every time it executes. Adds 1 to the counter and updates its value.
            for (int counter = 0; counter < number; counter = counter + 1)
            {
                Thread.Sleep(1000);
                Console.WriteLine(echo);
                // They don't use `counter = counter + 1` here because it's already in the declaration of the `for`
                // After this block ends at }, it runs part C, and checks if part B is still `true`. If not, it stops executing.
            }
            
            // `for` really looks like another version of `while`, but with some of the setup for the `while` embedded in it.
            // I bet i could modify this so that the echo repeats HALF of the times only...
            // Also, have you seen what happens when you type a variable name, like `echo` and type `.` next to it?
            // We could use attribution (`echo = something`) to change the value of the echo, and use the `echo.Something` to modify its value...
            // Could we make the echo always show up in UPPERCASE?
        }
    }
}
