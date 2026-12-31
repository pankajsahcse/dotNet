namespace _32Demo_CSharpCollections
{
    internal class Program
    {
        // Creating a delegate
        public delegate bool Mydelegate(int x);
        static void Main(string[] args)
        {

            Demo demo = new Demo();

            #region Normal Call without Delegate
            //int num = 8;

            //if (demo.Check(num))
            //{
            //    Console.WriteLine($"{num} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{num} is less than 10");
            //} 
            #endregion

            #region Call With MyDelegate
            //int no = 20;


            //Mydelegate del = new Mydelegate(demo.Check);
            ////MyDelegate del = demo.Check;

            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //} 
            #endregion


            #region Checking condition without creating method manually by help with delegate
            ////NOTE: for this we dont have create another method here we can do without creating an object
            //int num = 15;
            //Mydelegate del = delegate (int x)
            //{
            //    Console.WriteLine("Calll By Annonymous Method help with Delegate");

            //    return x > 10;

            //};  // note semicolon is compulsory

            //if (del(num))
            //{
            //    Console.WriteLine($"{num} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{num} is less than 10");
            //} 
            #endregion


            #region Condition With the help of Lambda Expression
            //int n = 18;

            //Mydelegate del = (x) => x > 10;

            //if (del(n))
            //{
            //    Console.WriteLine($"{n} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{n} is less than 10");
            //} 
            #endregion

            #region Checking even or Odd using Lambda Expression
            //int no = 6;

            //Mydelegate delEven = (x) => x % 2 == 0;

            //if (delEven(no))
            //{
            //    Console.WriteLine($"{no} is even");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is odd");
            //} 
            #endregion

            #region Without Using custom Delegate Used Predefined Delegate for Condition : (Predicate)
            //int n = 16;
            //Predicate<int> predicate = (x) => x % 2 == 0;

            //if (predicate(n))
            //{
            //    Console.WriteLine($"{n} is even");
            //}
            //else
            //{
            //    Console.WriteLine($"{n} is Odd");
            //} 
            #endregion


            #region Action Delegate use 



            //Action deleg = demo.Show;
            //deleg.Invoke();

            //Action deleg2 = delegate ()
            //{
            //    Console.WriteLine("Hello !!!");
            //    Console.WriteLine("Hiii !!!");
            //    Console.WriteLine("Bye...");
            //};

            //deleg2(); 

            #endregion

            #region Action Delegate with Generic Parameter Type
            //Action<int, int> del = delegate(int x, int y) 
            //{
            //    Console.WriteLine($"Add result = {x + y}");
            //};

            //del(10, 80); 


            Action<string> del = demo.Greet;
            del("RRRRRR");

            #endregion


            #region Func Delegate : Default parameter out is available
            //// Note : This Delegate Has one out paramter and out parameter is at the last parameter

            //int x = 5;
            //Func<int, int> del1 = new Func<int, int>(demo.Square);

            //int sqResult = del1(5);
            //Console.WriteLine($"Square of the {x} is : {sqResult}"); 
            #endregion

            #region Func Delegates with Predeciate Delegate
            //Func<int, bool> predicateEven = (no) => no % 2 == 0;
            //bool isEven = predicateEven(33);


            //Func<int, bool> predicateOdd = (no) => no % 2 != 0;
            //bool isOdd = predicateOdd(33);

            //Console.WriteLine($"No: {33} is Even: {isEven}, Odd: {isOdd}"); 
            #endregion



        }
    }

    public class Demo
    {
        public bool Check(int x)
        {
            return x > 10;
        }

        public void Show()
        {
            Console.WriteLine("Show Method output");
        }

        public void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }

        public int Square(int x)
        {
            return x * x;
        }
    }
}
