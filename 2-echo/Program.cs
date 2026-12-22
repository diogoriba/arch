// Structure was similar to the first spell

namespace _2_echo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("As the explorer walked hesitantly into the tomb, he utters: ");
            string echo; // Huh? this one is new...
            // Could be a declaration of something that will be used later?
            // I believe the `string` at the start must indicate the type of content that goes in that symbol.
            // `string` could refer to a string of characters. text, maybe?

            echo = System.Console.ReadLine(); // This one looks different...
            // What happens if i delete the () above and type it again?
            // Oh...
            // and the `echo = ` at the start might indicate that the result of that spell is being stored in the echo symbol

            System.Console.WriteLine("And after a while he hears back...");
            System.Threading.Thread.Sleep(2000); // and after a while...
            System.Console.WriteLine(echo); // it comes back to haunt me...

            // What if i changed the number inside the Thread.Sleep() function?
            // I bet that if i copy the runes i could make the echo repeat itself more times.
        }
    }
}
