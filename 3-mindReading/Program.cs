namespace _3_mindReading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number; // This one looks similar to the one we've seen before.
            // `int` must refer to an integer number

            string numberText;

            System.Console.WriteLine("The runes search your mind for a number... ");
            
            numberText = System.Console.ReadLine(); // what if i type 1?
            number = int.Parse(numberText); // this "Parse" spell shows up in more places.
            // it seems to refer to the process of transforming a string of characters into other representations of the same idea
            // changing the type of the original content into something else, that can be manipulated in different ways

            number = number + 1; // and since now the "number" symbol is an integer, and not text, it adds 1 to it

            System.Console.WriteLine(number); // and it shows me the number i thought + 1
            System.Console.WriteLine("A sucessor...");

            // What if i changed the line that adds 1 to add something else?
            // Or if i used another operator like -, * or /
            // What if i thought of something that isn't a number? Like "banana"?
        }
    }
}
