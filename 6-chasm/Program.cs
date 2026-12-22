using System; // Huh?

namespace _6_chasm
{
    internal class Program
    {
        // Oh? This is what they called a FUNCTION DECLARATION
        // So this must be how the other functions we used like Console.ReadLine were created!!
        static int ReadMind()
            // `static` is there so that this can be invoked from the Main function below which is also static. they match!
            // `int` indicates that wherever this function executes, it gives us back an integer number
            // The parenthesis next to it are empty, which means it requires no external parameters to run.
        {
            // All of this is very similar to what we've seen before, just moved to a separate function declaration
            int number = 0;
            string numberText = "";
            bool isNumber = false;

            // It omits the `System.` because of the "using System;" at the start
            // So everything that is inside the System namespace can be accessed without having to type `System.` before it!!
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

        static void Main(string[] args)
        {
            int number = ReadMind(); // We're invoking the ReadMind function here.
                                     // It will return the number it read from us typing in, and put it in the `number` variable.
            
            // This is also very similar to the echo we seen before
            string echo;
            Console.WriteLine("You approach the chasm and yell: ");
            echo = Console.ReadLine();
            Console.WriteLine("And you hear back...");

            // But here there's something NEW
            int counter = 0; // It starts a counter
            while (counter < number) // And repeats this block while counter is less than the number
            {
                System.Threading.Thread.Sleep(1000);
                Console.WriteLine(echo);
                counter = counter + 1; // and increments the counter here by adding 1 to its original value, and setting that value back on counter
            }

            // What if i think of a NEGATIVE number? How many times does the echo happen?
            // Or if i go with a DECIMAL number like 3.14? Can it be *PARSED* into an integer number?

            // There's an interesting part: it declares an `int number;` in the function declaration for ReadMind,
            // but it declares `int number;` again in the Main function...
            // I thought you couldn't declare the same symbol twice.
            // Maybe there's something at play? I read something about "variable scope" for C# that might explain it.
        }
    }
}
