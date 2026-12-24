namespace _04Demo_OOP_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DerivedClass dclass = new DerivedClass();
            dclass.Show();
            dclass.Greet("Pankaj");

            BaseClass bclass = new DerivedClass();
            bclass.Show();
            bclass.Greet("Robin");
            bclass.Foo();
        }
    }

    public class BaseClass
    {
         // DRY Principle : Do Not Repeat Yourself Principle
        public void Show()
        {
            Console.WriteLine("Show Method from the Base Class");
        }
        public virtual void Greet(string name)
        {
            Console.WriteLine($"Hello, {name} !");
        }

        public virtual void Foo()
        {
            Console.WriteLine("Foo From the Base Class");
        }
    }

    public class DerivedClass : BaseClass
    {
        // Shadowing : to avoid warning from compiler
        public new void Show() // if we dont use new key word its give me warning 
        {
            Console.WriteLine("Show Method from the Derived Class");
        }

        public override void Greet(string name)
        {
            Console.WriteLine($"hey there ! How are you {name}");
        }

        public override void Foo()
        {
            Console.WriteLine("Foo From the Derived Class");
        }
    }
}
