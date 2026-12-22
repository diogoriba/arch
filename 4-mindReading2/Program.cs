// Looks like a later, more developed version of the previous incantation

namespace _4_mindReading2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number;
            string numberText;
            bool isNumber; // This one is new...
            // It seems to only store 2 values: `true` and `false`
            // Useful to make decisions...

            // This part is similar
            System.Console.WriteLine("The runes search your mind for a number... ");
            numberText = System.Console.ReadLine();
            isNumber = int.TryParse(numberText, out number); // But this one is slightly different...
            // TryParse might be trying to convert the TEXT in my thoughts into an integer
            // If it succeeds, it OUTs the `number` as an integer, and puts the value `true` in `isNumber`
            // If it fails, it OUTs nothing, and puts the value `false` in `isNumber`

            if (isNumber == true) // This inscription doesn't end with ;
                // As it's not a spell, it's deciding what to do
                // If `isNumber` is true, it executes everything in the { } that follow
                // Also, quite smart: they use == to compare if two values are equal.
                // Because = alone is used to set values to symbols, like `numberText = System.Console.ReadLine()`
            {
                // This part is very similar to the previous one.
                number = number + 1;
                System.Console.WriteLine(number);
            }
            else // Otherwise if `isNumber` is false, it skips the { } above and execute everything in the { } that follow
            {
                System.Console.WriteLine("The runes wonder what number " + numberText + " is...");
                // Is it... mocking me?
            }

            // That `if` looks powerful.
            // What happens if i change the value in the ()? The conditions that decide whether it will run the first set of {} or the ones after the `else`?
            // I could try adding things like `isNumber && number > 10`
            // I could try changing it to `true` or `false`
        }
    }
}
