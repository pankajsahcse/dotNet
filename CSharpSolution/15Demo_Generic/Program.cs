namespace _15Demo_Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Swapping without Genric
            //int p = 10, q = 20;

            //CMath cmath = new CMath();

            //Console.WriteLine($"Before Swapping : P = {p}, Q = {q}");
            //cmath.Swap(ref p, ref q);
            //Console.WriteLine($"After Swapping : P = {p}, Q = {q}");

            //Console.WriteLine("-------------------------------\n");

            //string a = "Hello", b = "Bye";

            //Console.WriteLine($"Before Swapping : A = {a}, B = {b}");
            //cmath.Swap(ref a, ref b);
            //Console.WriteLine($"After Swapping : A = {a}, B = {b}");

            //Console.WriteLine("-------------------------------\n");

            //double d1 = 11.11, d2 = 22.22;

            //Console.WriteLine($"Before Swapping : D1 = {d1}, D2 = {d2}");
            //cmath.Swap(ref d1, ref d2);
            //Console.WriteLine($"After Swapping : D1 = {d1}, D2 = {d2}"); 
            #endregion

            #region Generic and Pass byb Reference

            CMath cmath = new CMath();

            int p = 10, q = 20;
            Console.WriteLine($"Before Swapping : P = {p}, Q = {q}");

            cmath.Swap<int>(ref p, ref q); // Genric Method Call

            Console.WriteLine($"After Swapping : P = {p}, Q = {q}");

            string s1 = "Hello", s2 = "Bye";
            Console.WriteLine($"Before Swapping : S1 = {s1}, S2 = {s2}");

            cmath.Swap<string>(ref s1, ref s2); // Genric Method Call

            Console.WriteLine($"After Swapping : S1 = {s1}, S2 = {s2}");
            #endregion

            Console.WriteLine("\n----------- Dynamic Keyword -------------------------\n");

            #region Dynamic Type demo

            int n1 = 20, n2 = 10;

            int sum = cmath.Add<int>(n1, n2);
            Console.WriteLine($"Sum = {sum}");

            double n11 = 20.2, n21 = 10.2;
            double sum1 = cmath.Add<double>(n11, n21);
            Console.WriteLine($"Double / Sum = {sum1}");

            #endregion

            #region In Out Keyword 
            int r = 5;
            double area = 0, circumference = 0;

            cmath.Calculate(in r, out area, out circumference);

            Console.WriteLine("\n----------- In out Keyword -------------------------\n");

            Console.WriteLine($"With radius {r}, Area = {area}, Circumference = {circumference} "); 
            #endregion


            #region Tuple 
            Console.WriteLine("\n----------- Tuple  -------------------------\n");

            String fullName = "Pankaj Kumar";
            var (fnm, lnm) = cmath.GetName(fullName);

            Console.WriteLine($"Hello {fnm} {lnm} !! ");
            #endregion

            #region Params keyword demo
            Console.WriteLine("\n----------- Params Keyword -------------------------\n");

            string[] guest = new string[] { "Krishna", "Shyam", "Radha", "Me" };
            cmath.GreetGuests(guest);

            Console.WriteLine("\n------------------------------------\n");

            cmath.GreetPlayers(10, "Tom");
            cmath.GreetPlayers(20, "Tom", "Jack");
            cmath.GreetPlayers(30, "Tom", "Jack", "David");


            #endregion

        }
    }

    public class CMath
    {
        #region old code

        //public void Swap(ref int x, ref int y)
        //{
        //    int temp;
        //    temp = x;
        //    x = y;
        //    y = temp;
        //}
        //public void Swap(ref string x, ref string y)
        //{
        //    string temp;
        //    temp = x;
        //    x = y;
        //    y = temp;
        //}
        //public void Swap(ref double x, ref double y)
        //{
        //    double temp;
        //    temp = x;
        //    x = y;
        //    y = temp;
        //}
        #endregion

        // Generic Method
        public void Swap<T>(ref T x, ref T y)
        {
            T temp;
            temp = x;
            x = y;
            y = temp;
        }


        // dynamic keyword
        public T Add<T>(T x, T y)
        {
            dynamic x1 = x;
            dynamic y1 = y;

            return x1 + y1;
        }

        // In ANd Out Keyword 
        public void Calculate(in int radius, out double area, out double cirumference)
        {
            area = 3.14 * radius * radius;
            cirumference = 2 * 3.14 * radius;
        }

        // Tuple
        // If you want to return multiple elements from a method we use Tuple syntax
        // Please note: it is used only for limited no of. parameters
        public (string fnm, string lnm) GetName(string fullName)
        {
            string[] names = fullName.Split(" ");
            string firstName = names[0];
            string lastName = names[1];

            return (firstName, lastName);
        }

        #region Param Keyword 

        public void GreetGuests(params string[] guest_Name)
        {
            for(int i = 0; i < guest_Name.Length; i++)
            {
                Console.WriteLine($"Welcome {guest_Name[i]} !");
            }
        }

        public void GreetPlayers(int x, params string[] player_names)
        {
            Console.WriteLine($"X = {x}");
            for (int i = 0; i < player_names.Length; i++)
            {
                Console.WriteLine($"Hello, {player_names[i]} !");
            }
        }

        #endregion

    }
}
