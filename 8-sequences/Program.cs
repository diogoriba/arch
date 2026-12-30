using System;

namespace _8_sequences
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // int[] must be a different type than just int
            int[] sequence = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; // it seems to be storing multiple integers in it

            for (int n = 0; n < sequence.Length; n = n + 1)
            {
                // interesting... N starts at 0?
                int currentNumber = sequence[n]; // sequence[count] must be accessing the Nth number in sequence
                                                 // the [] after the `sequence` symbol is probably the way you access each index of the sequence
                                                 // while `sequence` itself holds information about the sequence itself
                Console.WriteLine(currentNumber);
            }

            // If I understand this correctly, we could use attribution to print the SUCCESSOR to each element in the sequence
            // We could also change the `for` loop to show the numbers in reverse order, though the whole "N starts at 0" is throwing me off
        }
    }
}
