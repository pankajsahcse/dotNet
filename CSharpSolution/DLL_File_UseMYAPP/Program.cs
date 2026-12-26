
using DLLFile_ofCMathlib;

namespace DLL_File_UseMYAPP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath c = new CMath();
            c.Add(10, 5);

            AdvMath adm = new AdvMath();
            adm.WrapperMethod();
        }
    }

    public class AdvMath : CMath
    {
        public void WrapperMethod()
        {
            base.Add(10, 5);
            base.Mul(10, 5);
            base.Square(5);
        }
    }

}
