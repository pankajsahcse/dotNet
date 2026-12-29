//namespace _15Demo_Generic
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            #region Swapping without Genric
//            int p = 10, q = 20;

//            CMath cmath = new CMath();

//            Console.WriteLine($"Before Swapping : P = {p}, Q = {q}");
//            cmath.Swap(ref p, ref q);
//            Console.WriteLine($"After Swapping : P = {p}, Q = {q}");

//            Console.WriteLine("-------------------------------\n");

//            string a = "Hello", b = "Bye";

//            Console.WriteLine($"Before Swapping : A = {a}, B = {b}");
//            cmath.Swap(ref a, ref b);
//            Console.WriteLine($"After Swapping : A = {a}, B = {b}");

//            Console.WriteLine("-------------------------------\n");

//            double d1 = 11.11, d2 = 22.22;

//            Console.WriteLine($"Before Swapping : D1 = {d1}, D2 = {d2}");
//            cmath.Swap(ref d1, ref d2);
//            Console.WriteLine($"After Swapping : D1 = {d1}, D2 = {d2}"); 
//            #endregion



//        }
//    }

//    public class CMath
//    {
//        #region old code

//        public void Swap(ref int x, ref int y)
//        {
//            int temp;
//            temp = x;
//            x = y;
//            y = temp;
//        }
//        public void Swap(ref string x, ref string y)
//        {
//            string temp;
//            temp = x;
//            x = y;
//            y = temp;
//        }
//        public void Swap(ref double x, ref double y)
//        {
//            double temp;
//            temp = x;
//            x = y;
//            y = temp;
//        }
//        #endregion
//    }
//}
