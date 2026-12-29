namespace _16Demo_GenricAdvance
{
    public delegate void MyDelegate<T>(T x);
    public delegate T3 Mydelegate2<T1, T2, T3, T4>(T1 x1, T2 x2, T3 x3, T4 x4);

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Generic Delgates 
            Demo d = new Demo();

            MyDelegate<string> delegate1 = new MyDelegate<string>(d.Show);
            delegate1("pankaj");

            Mydelegate2<int, string, bool, double> delegate2 = new Mydelegate2<int, string, bool, double>(d.Display);
            bool ans = delegate2(111, "Something", true, 121.11);

            Console.WriteLine($"Answer : {ans}");
            #endregion

            Emp emp1 = new Emp();
            emp1.Id = 11;
            emp1.Name = "Hugh Jackman";
            emp1.Address = "NYC";

            Emp emp2 = new Emp();
            emp2.Id = 12;
            emp2.Name = "Hugh Grant";
            emp2.Address = "New Jersey";

            Emp emp3 = new Emp();
            emp3.Id = 13;
            emp3.Name = "Tom Ellise";
            emp3.Address = "London";

            List<Emp> empList = new List<Emp>();    
            empList.Add(emp1);
            empList.Add(emp2);
            empList.Add(emp3);

            Console.WriteLine("\n-----------\n");
            for (int i = 0; i < empList.Count; i++)
            {
                empList[i].GetEmpDetailsShow();
            }


            Books book1 = new Books();
            book1.Author = "Amish";
            book1.Title = "Immortals of Meluha";

            Books book2 = new Books();
            book2.Author = "Yashwant Kanetkar";
            book2.Title = "Let Us C++";

            List<Books> bookList = new List<Books>();
            bookList.Add(book1);
            bookList.Add(book2);

            Console.WriteLine("\n-----------\n");
            foreach(Books book in bookList)
            {
                book.GetBookDetails();
            }


            Console.WriteLine("\n-----------\n");
            // Dictionary 

            Dictionary<int , Emp> dt = new Dictionary<int , Emp>();
            dt.Add(1, emp1);
            dt.Add(2, emp2);
            dt.Add(3, emp3);

            foreach(int key in dt.Keys)
            {
                Console.WriteLine($"Key : {key} ");
                Emp e = dt[key];

                Console.WriteLine($"Value is {e.GetEmpDetails()} ");
            }

            Console.WriteLine("\n------Stack-----\n");

            Stack<int> st = new Stack<int>();
            st.Push(11);
            st.Push(12);
            st.Push(13);

            int len = st.Count;

            for(int i = 0; i < len; i++)
            {
                Console.WriteLine(st.Pop());
            }

            Console.WriteLine("\n------Queue-----\n");

            Queue<int> qu = new Queue<int>();
            qu.Enqueue(11);
            qu.Enqueue(12);
            qu.Enqueue(13);

            int length = qu.Count;

            for (int i = 0; i < length; i++)
            {
                Console.WriteLine(qu.Dequeue());
            }

        }
    }

    public class Demo
    {
        public void Show<T>(T arg)
        {
            Console.WriteLine($"Show: {arg}");
        }
        public R Display<P, Q, R, S>(P x, Q y, R n, S j)
        {
            Console.WriteLine($"{x} ,{y}, {j}");
            return n;
        }

        public void Greet(string fnm, string lnm, string city = "Pune")
        {
            Console.WriteLine($"Hello, {fnm} {lnm}, from {city}!!!");
        }
    }


    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }


        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }


        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        public void GetEmpDetailsShow()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
           
        }
        public string GetEmpDetails()
        {
            //Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
            return $"Id: {Id}, Name: {Name}, Address: {Address}";
        }
    }

    public class Books
    {
        private string _BookTitle;
        private string _BookAuthor;

        public string Author
        {
            get { return _BookAuthor; }
            set { _BookAuthor = value; }
        }


        public string Title
        {
            get { return _BookTitle; }
            set { _BookTitle = value; }
        }
        public void GetBookDetails()
        {
            Console.WriteLine($"Author: {Author}, Book Title: {Title}");
        }
    }
}
