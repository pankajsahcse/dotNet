namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Child Class
            //Child c = new Child();
            //c.Greet();
            //c.Show(); 
            #endregion

            Parent p = new Parent();
            p.Show();

            Child c = new Child();
            c.Show();

            Parent p1 = new Child();
            p1.Show();
        }
    }

    class Parent
    {
        public void Greet()
        {
            Console.WriteLine("Greet From Parent");
        }
        public virtual void Show()
        {
            Console.WriteLine("Parent Show");
        }
    }

    class Child : Parent
    {
        public void Greet()
        {
            Console.WriteLine("Greet From Child");
        }
        public override void Show()
        {
            Console.WriteLine("Child Show");
        }
    }
}
