namespace _16Demo_GenricAdvance
{
    public delegate void MyDelegate<T>(T x);
    public delegate T3 Mydelegate2<T1, T2, T3, T4>(T1 x1, T2 x2, T3 x3, T4 x4);

    internal class Program
    {
        static void Main(string[] args)
        {
            Demo d = new Demo();

            MyDelegate<string> delegate1 = new MyDelegate<string>(d.Show);
            delegate1("pankaj");

            Mydelegate2<int, string, bool, double> delegate2 = new Mydelegate2<int, string, bool, double>(d.Display);
            bool ans = delegate2(111, "Something", true, 121.11);

            Console.WriteLine($"Answer : {ans}");

        }
    }

    public class Demo
    {
        public void Show<T>(T arg)
        {
            Console.WriteLine($"Show: {arg}");
        }
        public R Display<P, Q, R, S>(P x, Q y, R n, S j)
        {
            Console.WriteLine($"{x} ,{y}, {j}");
            return n;
        }

        public void Greet(string fnm, string lnm, string city = "Pune")
        {
            Console.WriteLine($"Hello, {fnm} {lnm}, from {city}!!!");
        }
    }
}
