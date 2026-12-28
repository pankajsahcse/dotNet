using System.Collections;

namespace _14Demo_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            Books book = new Books();
            book.Author = "Amish";
            book.Title = "Immortals of Meluha";

            Console.WriteLine("---------- ArrayList ----------");

            #region ArrayList 
            ArrayList arr = new ArrayList();
            arr.Add(11); // Boxing
            arr.Add(23.45); // Boxing
            arr.Add(true); // Boxing
            arr.Add(emp); // Type- casting
            arr.Add(book); // Type- casting

            for (int i = 0; i < arr.Count; i++)
            {
                if (arr[i] is int)
                {
                    // Unboxing
                    int x = Convert.ToInt32(arr[i]);
                    Console.WriteLine(x);
                }
                if (arr[i] is double)
                {
                    // unboxing
                    double d = Convert.ToDouble(arr[i]);
                    Console.WriteLine(d);
                }
                if (arr[i] is bool)
                {
                    // unboxing
                    bool b = Convert.ToBoolean(arr[i]);
                    Console.WriteLine(b);
                }
                if (arr[i] is Emp)
                {
                    Emp e = arr[i] as Emp;
                    e.GetEmpDetails();
                }
                if (arr[i] is Books)
                {
                    Books bk = arr[i] as Books;
                    bk.GetBookDetails();
                }
            }
            #endregion

            Console.WriteLine("---------- Stack ----------");

            #region Stack 
            Stack st = new Stack();
            st.Push(10);
            st.Push(20);
            st.Push(30);
            st.Push(40);

            int length = st.Count;

            for (int i = 0; i < length; i++)
            {
                Console.WriteLine(st.Pop());
            }
            #endregion

            Console.WriteLine("---------- Queue ----------");

            #region Queue 
            Queue qu = new Queue();
            qu.Enqueue(10);
            qu.Enqueue(20);
            qu.Enqueue(30);

            int len = qu.Count;
            for (int i = 0; i < len; i++)
            {
                Console.WriteLine(qu.Dequeue());
            }
            #endregion

            Hashtable ht = new Hashtable();
            ht.Add(1, 10);
            ht.Add(2, 20);
            ht.Add(3, 30);
            ht.Add(4, 40);
            ht.Add(5, 50);
            ht.Add(6, 60);
            ht[4] = 55;

            Console.WriteLine("---------- Hashtable only Value ----------");
            for (int i = 1; i <= ht.Count; i++)
            {
                Console.WriteLine(ht[i]);
            }

            Console.WriteLine("---------- Key Value using foreach ----------");
            foreach (var key in ht.Keys)
            {
                Console.WriteLine($"Key = {key}, Value: {ht[key]}");
            }

            Console.WriteLine("---------- Hashtable only Value by foreach ----------");
            foreach (var val in ht.Values)
            {
                Console.WriteLine(val);
            }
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

        public void GetEmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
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
