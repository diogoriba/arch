using System;

namespace _10_classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Another new type...
            // It could be defined in a different file
            // Select `MagicComponent` below and press F12, it will take you to the file it's defined in.
            MagicComponent component1 = new MagicComponent();

            // We can use the `.` operator to access the variables that are defined as PUBLIC in MagicComponent.
            component1.name = "Diamond Dust";
            component1.quantity = 1;

            MagicComponent component2 = new MagicComponent();
            component2.name = "Phoenix Feather";
            component2.quantity = 5;

            // Now i see what the `new` operator does...
            // If the class declaration for MagicComponent only defines what it is, when we do `new MagicComponent()`,
            // we create an INSTANCE of this class, which can have its own values in it, and its functions might return different results.

            // The `GetDescription` function is also public, and returns a `string`
            // So we can use attribution to store that value in a variable
            string description1 = component1.GetDescription();
            string description2 = component2.GetDescription();

            Console.WriteLine("Found " + component1.GetDescription());
            Console.WriteLine("Found " + component2.GetDescription());

            // I should try editing this file to make new magic components with different names and quantities...
        }
    }
}
