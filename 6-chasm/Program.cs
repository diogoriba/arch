using System; // Huh?

namespace _6_chasm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This all looks very similar to the mind reading runes...
            int number = 0;
            string numberText = "";
            bool isNumber = false;

            // Oh, it omits the `System` part before `Console`, because it has "using System;" at the top
            // So `System` is implied.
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

            string echo;
            Console.WriteLine("You approach the chasm and yell: ");
            echo = Console.ReadLine();
            Console.WriteLine("And you hear back...");

            // But here there's something new
            int counter = 0; // It starts a counter
            while (counter < number) // And repeats this block while counter is less than the number
            {
                System.Threading.Thread.Sleep(1000);
                Console.WriteLine(echo);
                counter = counter + 1; // and increments the counter here by adding 1 to its original value, and setting that value back on counter
            }

            // What if i think of a NEGATIVE number? How many times does the echo happen?
            // Or if i go with a DECIMAL number like 3.14? Can it be *PARSED* into an integer number?
        }
    }
}
