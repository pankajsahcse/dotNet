namespace DebuggersDemo
{
    internal class Program
    {
        //f10   - line by line execution 
        //f11  - go inside the details (methods)
        //f5  - contiune  - no need to further  
                          //if there is another debugger  it will hit debuuger
        static void Main(string[] args)
        {
            int a = 10, b = 90;
            Add(a,b);
            Mul(a,b);

            Console.WriteLine("Hello, World!");
        }

        static void Add(int a,int b)
        {
            int c = a + b;
            Console.WriteLine("Addition is " +c);
        }

        static void Mul(int a, int b)
        {
            int c = a * b;
            Console.WriteLine("Mul is " + c);
        }


    }
}
