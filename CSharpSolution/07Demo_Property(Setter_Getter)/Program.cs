namespace _07Demo_Property_Setter_Getter_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Old Method 
            //Emp emp = new Emp();
            //emp.set_Id(1);
            //emp.set_Name("Robin");

            //int id = emp.get_Id();
            //string name = emp.get_Name();

            //Console.WriteLine($"Id : {id}, Name : {name}"); 
            #endregion

            Emp emp = new Emp();
            emp.Id = 1; // Setter

            Console.WriteLine("Enter Name");
            emp.Name = Console.ReadLine();  // Setter

            Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}"); // getter : (Left Right Concept)

            // Getter : For loop for Number array

            for (int ii = 0; ii < emp.Numbers.Length; ii++)
            {
                Console.WriteLine($"{emp.Numbers[ii].ToString()}");
            }

            // emp.Id = 1 ; Here left and Right value hai esliye esse ye Setter call hota hai: Right value assign to Left
            // If we direct do emp.Id then it Calls Getter Mehtod 


        }
    }

    public class Emp
    {
        #region old way to give Property
        //private int _id;
        //private string _name;

        //// Setter Getter Manually Created

        //public void set_Id(int id)
        //{
        //    _id = id;
        //}
        //public int get_Id()
        //{
        //    return _id;
        //}

        //public void set_Name(string name)
        //{
        //    _name = name;
        //}

        //public string get_Name()
        //{
        //    return _name;
        //} 
        #endregion

        private int _Id;
        private string _Name;
        private bool _isActive = true;
        private int[] _Numbers = new int[] { 1, 2, 3, 4, 5 };

        public int Id
        {
            set { _Id = value; }
            get
            {
                return _Id;
            }
        }
        public int[] Numbers
        {
            get { return _Numbers; }
        }

        public string Name
        {
            set { _Name = value; }
            get { return _Name; }
        }

    }
}
