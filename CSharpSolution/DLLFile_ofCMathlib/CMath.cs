namespace DLLFile_ofCMathlib
{
    // Current Assembly / Same Assembly
    public class CMath
    {
        // Accessible within same assembly and also outside another assembly
        public void Add(int x, int y)
        {
            Console.WriteLine($"Public : Add {x + y}");
        }

        // Accessible only within same class
        private void Sub(int x, int y)
        {
            Console.WriteLine($"Private : Sub {x - y} ");
        }

        // Accessible only within inherited hierarchy (same and outside assembly)
        protected void Mul(int x, int y)
        {
            Console.WriteLine($"Protected : Mult: {x * y}");
        }

        // Accessible only within same assembly / like public but only for same assembly
        internal void Div(int x, int y)
        {
            Console.WriteLine($"Internal : Div: {x / y}");
        }

        // Kind of internal = public - with in same assembly
        // and protected - outside assembly but only within inherited hierarchy.
        protected internal void Square(int x)
        {
            Console.WriteLine($"Protected Internal: Square: {x * x}");
        }

    }

    public class Demo
    {
        public void Wrapper()
        {
            CMath c = new CMath();
            c.Add(1, 2); // Public - accessible
            c.Div(10, 2); // Internal - accessible
            c.Square(5); // protected Internal - accessible
        }
    }
}

