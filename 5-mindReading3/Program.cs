// Another version of it...
// This one seems quite... insistent.

namespace _5_mindReading3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // it is giving starting values to the declarations this time, instead of doing it in a separate line
            int number = 0; // number starts with value 0
            string numberText = ""; // numberText starts with empty text
            bool isNumber = false; // isNumber starts with `false`

            System.Console.WriteLine("The runes search your mind for a number... ");

            while (isNumber == false) // Another one without the ; at the end
                // It must also make decisions of what to run
                // It repeats whatever is inside the { } until the condition defined in the () gets satisfied
            {
                numberText = System.Console.ReadLine();
                isNumber = int.TryParse(numberText, out number);

                if (isNumber == false)
                {
                    System.Console.WriteLine("The runes insist...");
                }
                else
                {
                    number = number + 1;
                    System.Console.WriteLine("The runes respond: " + number);
                }

                // If i type something that is not a number, it loops back to the beginning of the { block
            }

            System.Console.WriteLine("The runes seem satisfied.");

            // Can i make it run forever? What if i change the value in the parenthesis after `while` to something like `true`?
            // Can i make it run until i type a certain number? Let's say 7.
            #region HINT
            // I would need to use both `isNumber` and `number` for that.
            // We've seen && before, and it requires BOTH values to be `true` in order to satisfy the condition
            // But i've seen || too, and ir requires EITHER value to be `true` to satisfy the condition
            // Maybe i should talk to my peers
            #endregion
        }
    }
}
