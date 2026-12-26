namespace _09Demo_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Implicit way of Implementation 
            //CMath cmath = new CMath();
            // Console.WriteLine($"Add : = {cmath.Add(5, 10)}, Sub : = {cmath.Sub(10,5)}, Mult : = {cmath.Mult(5,10)}");
            # endregion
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


}
