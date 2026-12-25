namespace _08Demo_Sealed
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp("Pankaj", "Kumar", "Developer");
            emp.Display();
        }
    }
    public class Person
    {
        public string fnm;
        public string lnm;

        public Person()
        {

        }
        public Person(string f, string l)
        {
            fnm = f;
            lnm = l;
        }
        public virtual void Display()
        {
            Console.WriteLine($"FirstName :{fnm}, LastName : {lnm}");
        }
    }

    public class Emp : Person
    {
        public string Dept;

        // ctor mapping / chaining
        public Emp(string fn, string ln, string dp) : base(fn, ln)
        {
            Dept = dp;
        }
        public override void Display()
        {
            Console.WriteLine($"{fnm} {lnm} belongs to {Dept}");
        }
    }

    //public sealed class Demo// class level we have stopped inheritance
   // public sealed class Demo :- if we do like that other class can not inherit this class
    public class Demo  
    {
        public virtual void Show()
        {
            Console.WriteLine("Demo class Show Method");
        }
    }

    public class ExtendedDemo : Demo
    {
        // Selaed method syntax : can only be applied over overriden methods
        public sealed override void Show()  // if here we do sealed as method level, other class which is inherit this
                                            // class not override this sealed method
        {
            Console.WriteLine("ExtendedDemo class Show Method");
        }
    }
    public class Test : ExtendedDemo
    {
        // override Show()  :-> Not Accessible here becouse of sealed
    }
}