namespace _07Demo_Property_Setter_Getter_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp();
            emp.set_Id(1);
            emp.set_Name("Robin");

            int id = emp.get_Id();
            string name = emp.get_Name();

            Console.WriteLine($"Id : {id}, Name : {name}");

        }
    }

    public class Emp
    {
        private int _id;
        private string _name;

        // Setter Getter Manually Created

        public void set_Id(int id)
        {
            _id = id;
        }
        public int get_Id()
        {
            return _id;
        }

        public void set_Name(string name)
        {
            _name = name;
        }

        public string get_Name()
        {
            return _name;
        }
    }
}
