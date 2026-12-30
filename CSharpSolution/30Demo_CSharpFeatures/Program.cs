namespace _30Demo_CSharpFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region partial
            Rutuja r = new Rutuja();
            r.Add(5, 6);
            #endregion


            #region Object Initializer : Helps developers to generate overloaded ctors , compiler will generate it as per the declartion syntax
            #region old way 
            // Manually Hame ctor create karna parega...
            //Person person1 = new Person(10);
            //Person person2 = new Person(10, 123456);
            //Person person3 = new Person(10, "Pune", 123456678);
            #endregion

            #region new Way
            // For this Setter Getter lagega and Compiler Genrate karega overloaded ctor
            //Person person1 = new Person() { City = "Mumbai", PId = 11 };
            //Console.WriteLine(person1.PId);

            //Person person2 = new Person() { City = "Pune", PhNo = 98765443 };
            //Console.WriteLine($"{person2.PId} {person2.City} {person2.PhNo}");

            //Person person3 = new Person() { PId = 34, City = "Pune", PhNo = 98765443 };
            //Console.WriteLine($"{person3.PId} {person3.City} {person3.PhNo}");
            #endregion

            #region with user inputs
            //Console.WriteLine("Enter ID: ");
            //int id = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter City: ");
            //string city = Console.ReadLine();
            //Console.WriteLine("Enter Ph no: ");
            //long ph = Convert.ToInt64(Console.ReadLine());

            //Person p = new Person() { PId = id, City = city, PhNo = ph };

            //Console.WriteLine($"{p.PId} {p.City} {p.PhNo}");
            #endregion


            #endregion

        }
    }

    #region Setter Getter for object Initializer
    public class Person
    {
        private int _PId;
        private string _City;
        private long _PhNo;
        public int PId
        {
            set { _PId = value; }
            get { return _PId; }
        }
        public string City
        {
            set { _City = value; }
            get { return _City; }
        }
        public long PhNo
        {
            set { _PhNo = value; }
            get { return _PhNo; }
        }
    #endregion

        #region old way to implement overloaded ctors
        //public Person(int id)
        //{
        //    _PId = id;
        //}
        //public Person(string city, long no)
        //{
        //    _City = city;
        //    _PhNo = no;
        //}

        //public Person(int id, long no)
        //{
        //    _PId = id;
        //    _PhNo = no;
        //}
        //public Person(int id, string city, long no)
        //{
        //    _PId = id;
        //    _City = city;
        //    _PhNo = no;
        //}
        #endregion
    }
}
