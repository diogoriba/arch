namespace _10_classes
{
    // So it seems the `class` keyword defines a new TYPE
    // And the word in teal after `class` defines its name
    internal class MagicComponent
    {
        // These look a lot like variable declarations, but with a `public` before
        public string name;
        public int quantity;

        // And this looks exactly like a function declaration, but with a `public` before
        public string GetDescription()
        {
            return quantity + " " + name;
        }

        // This entire class declaration doesn't define one particular magic component.
        // It defines what properties a magic component has, but at this point it could be anything.
    }
}
