using System;
using System.Collections.Generic;

namespace _9_sequences2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Another new type... List<int>
            List<int> sequence = new List<int>() { 1, 1, 2, 3, 5 }; // This attribution looks different
            // The whole `new List<int>()` wasn't there when we found an example using int[]
            // It must be a different kind of type that requires this

            

            for (int n = 0; n < sequence.Count; n = n + 1)
            {
                // The rest of it looks the same, though
                int currentNumber = sequence[n];
                Console.WriteLine(currentNumber);
            }

            // Did you try typing `sequence.` and seeing what show up? There's a lot of things there that int[] didn't have.
            // If we make another `for` loop BEFORE the one in here, can we MODIFY the sequence?
            // When modifying the list, do we need to do attribution again like with integers? `n = n + 1`? Would it be `sequence = sequence.Add(1)`?
            // Maybe there are functions that RETURN values and require attribution, and others that return VOID and **CHANGE** the original value.
        }
    }
}
