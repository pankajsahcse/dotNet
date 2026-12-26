namespace _10Demo_Delegates

{
    // Delegate - Type safe function/method pointer
    public delegate void MyDelegate();
    public delegate void MyDelegate2(string name);
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDelegate md1 = new MyDelegate(Show);
            md1.Invoke(); // 1st Way to call Delegate
            MyDelegate md2 = new MyDelegate(Show2);
            md2(); // 2nd Way to call Delegate

            MyDelegate2 md3 = new MyDelegate2(Greet);
            md3("Robin");

            Greet("Pankaj"); // Without Delegate Call
        }
        static void Show()
        {
            Console.WriteLine("Say Hello MyDelegate");
        }
        static void Show2()
        {
            Console.WriteLine("Say Hello2 MyDelegate");
        }

        static void Greet(string name)
        {
            Console.WriteLine($"Namastey {name} ");
        }

    }
}
