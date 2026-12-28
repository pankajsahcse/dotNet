//namespace _14Demo_Collections
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            #region int[] 
//            //int[] numbers = new int[4];
//            //numbers[0] = 10;
//            //numbers[1] = 20;
//            //numbers[2] = 30;
//            //numbers[3] = 40;

//            //for (int i = 0; i < numbers.Length; i++)
//            //{
//            //    Console.WriteLine(numbers[i].ToString());
//            //}
//            #endregion

//            //Console.WriteLine("\n---------------------\n");

//            #region string [] 
//            //string[] names = new string[4];
//            //names[0] = "Tom";
//            //names[1] = "John";
//            //names[2] = "Alice";
//            //names[3] = "David";
//            //for (int i = 0; i < names.Length; i++)
//            //{
//            //    Console.WriteLine(names[i]);
//            //}
//            #endregion

//            #region Objects
//            Emp emp = new Emp();
//            emp.Id = 1;
//            emp.Name = "Pankaj";
//            emp.Address = "NYC";

//            Books book = new Books();
//            book.Author = "A Suitable Boy";
//            book.Title = " Vikram Seth";

//            //// Boxing: Converting values types into reference types
//            //// Type-casting: converting reference to reference types.
//            //// Unboxing: Converting reference types agian back to value types.

//            object[] objArr = new object[6];
//            objArr[0] = 1234; // Boxing
//            objArr[1] = "something"; // Type - casting
//            objArr[2] = true; // Boxing
//            objArr[3] = emp; // Type - casting
//            objArr[4] = book; // Type - casting
//            objArr[5] = 23.3456; // Boxing

//            for (int i = 0; i < objArr.Length; i++)
//            {
//                //Console.WriteLine(objArr[i]);  // this will not do type casting emp and book

//                object obj = objArr[i];

//                //if(obj.GetType().ToString() == "System.Int32")
//                //{
//                //    int x = Convert.ToInt32(obj);
//                //    Console.WriteLine($"Int :{x}");
//                //}

//                if (obj is int)
//                {
//                    int x = Convert.ToInt32(obj);
//                    Console.WriteLine($"Int :{x}");
//                }
//                //    //if(obj.GetType().ToString() == "System.Int32")
//                //    //if (obj.GetType().ToString() == "System.Boolean")
//                //    //if (obj.GetType().ToString() == "System.Double")
//                //    //if (obj.GetType().ToString() == "System.String")
//                //    //if (obj.GetType().ToString() == "_19Demo_Collections.Emp")
//                //    //if (obj.GetType().ToString() == "_19Demo_Collections.Books")

//                if (obj is bool)
//                {
//                    bool b = Convert.ToBoolean(obj);
//                    Console.WriteLine($"Boolean : {b}");
//                }

//                if (obj is double)
//                {
//                    // Unboxing
//                    double d = Convert.ToDouble(obj);
//                    Console.WriteLine($"Double {d}");
//                }

//                if (obj is string)
//                {
//                    string s = Convert.ToString(obj);
//                    Console.WriteLine($"String {s}");
//                }

//                if (obj is Emp)
//                {
//                    Emp e = obj as Emp;
//                    e.GetEmpDetails();
//                }

//                if (obj is Books)
//                {
//                    Books bk = obj as Books;
//                    bk.GetBookDetails();

//                }

//            }

//            #endregion

//        }
//    }

//    public class Emp
//    {
//        private int _Id;
//        private string _Name;
//        private string _Address;

//        public string Address
//        {
//            get { return _Address; }
//            set { _Address = value; }
//        }


//        public string Name
//        {
//            get { return _Name; }
//            set { _Name = value; }
//        }


//        public int Id
//        {
//            get { return _Id; }
//            set { _Id = value; }
//        }

//        public void GetEmpDetails()
//        {
//            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
//        }
//    }

//    public class Books
//    {
//        private string _BookTitle;
//        private string _BookAuthor;

//        public string Author
//        {
//            get { return _BookAuthor; }
//            set { _BookAuthor = value; }
//        }


//        public string Title
//        {
//            get { return _BookTitle; }
//            set { _BookTitle = value; }
//        }
//        public void GetBookDetails()
//        {
//            Console.WriteLine($"Author: {Author}, Book Title: {Title}");
//        }
//    }
//}
