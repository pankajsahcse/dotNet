namespace _09Demo_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Implicit way of Implementation 
            //CMath cmath = new CMath();
            // Console.WriteLine($"Add : = {cmath.Add(5, 10)}, Sub : = {cmath.Sub(10,5)}, Mult : = {cmath.Mult(5,10)}");
            #endregion


            #region Explicit way of Implementation 
            CMath cmath = new CMath();

            IX xObj = new CMath();
            Console.WriteLine($"Add = {xObj.Add(5, 10)}, Sub = {xObj.Sub(30, 5)}");

            IY yObj = new CMath();
            Console.WriteLine($"Add = {yObj.Add(5, 10)}, Mul = {yObj.Mult(5, 10)} ");
            #endregion

            Logger obj = new CMath();
            obj.Log("Hey Message from logger");

        }
    }

    public interface IX
    {
        int Add(int x, int y);
        int Sub(int x, int y);
    }
    public interface IY
    {
        int Add(int x, int y);
        int Mult(int x, int y);
    }

    public interface Logger
    {
        public void Log(string message) // Class ki marzi implement change kare ya na kare
        {
            Console.WriteLine($"Logger : log is {message}");
        }
    }

    #region  Implicit way of Implementation 
    //public class CMath : IX, IY
    //{
    //    public int Add(int x, int y)
    //    {
    //        return x + y;
    //    }

    //    public int Mult(int x, int y)
    //    {
    //       return x * y;
    //    }

    //    public int Sub(int x, int y)
    //    {
    //        return x - y;
    //    }
    //} 
    #endregion

    public class CMath : IX, IY, Logger
    {
        int IY.Add(int x, int y)
        {
            return x + y + 100;
        }

        int IX.Add(int x, int y)
        {
            return x + y;
        }

        int IY.Mult(int x, int y)
        {
           return x * y;
        }

        int IX.Sub(int x, int y)
        {
            return x - y;
        }

        void Logger.Log(string message)   // Becouse this is non-static method
        {
            Console.WriteLine($"CMath : Log - {message}");
        }
    }


}
