namespace _10Demo_Delegates

{
    // Delegate - Type safe function/method pointer
    public delegate void MyDelegate();
    public delegate void MyDelegate2(string name);
    public delegate void MyDelegate3(int id);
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


            MyClass obj = new MyClass();

            MyDelegate md4 = new MyDelegate(obj.Foo);
            md4();

            MyDelegate3 md5 = new MyDelegate3(obj.Bar);
            md5(111);

            MyDelegate md6 = new MyDelegate(MyClass.Welcome);
            md6();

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

    public class MyClass
    {
        public void Foo()
        {
            Console.WriteLine("Foo method from MyClass");
        }
        public void Bar(int id)
        {
            Console.WriteLine($"Id : {id}");
        }

        public static void Welcome()
        {
            Console.WriteLine("Welcome");
        }
    }
}
