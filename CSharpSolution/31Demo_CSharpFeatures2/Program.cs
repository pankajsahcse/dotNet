using System.Collections;
using System.Net.Sockets;

namespace _31Demo_CSharpFeatures2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Object Initializer and its Type

            //Emp e1 = new Emp() { Id = 1, Name = "Raaz", Address = "PUNE" };
            //Console.WriteLine(e1.GetType().ToString()); // _31Demo_CSharpFeatures2.Emp

            //var e2 = new Emp() { Id = 2, Name = "PK", Address = "Bihar" };
            //Console.WriteLine(e2.GetType().ToString()); // _31Demo_CSharpFeatures2.Emp

            //var e3 = new Emp() { Id = 3, Name = "RK" };
            //Console.WriteLine(e3.GetType().ToString());  // _31Demo_CSharpFeatures2.Emp


            #endregion

            #region Annonyms Class 

            //// Auto-Properties, Object Initializer and ANonymous Type, Implicit Type

            //var v1 = new { Id = 1, Name = "Hitesh" };
            //Console.WriteLine(v1.GetType().ToString()); //<>f__AnonymousType0`2[System.Int32,System.String]

            //var v2 = new { Id = 2, Name = "Shubham" };
            //Console.WriteLine(v2.GetType().ToString()); //<>f__AnonymousType0`2[System.Int32,System.String]

            //var v3 = new { Id = 3, Address = "Switzerland" };
            //Console.WriteLine(v3.GetType().ToString());  // <>f__AnonymousType1`2[System.Int32,System.String]

            //var v4 = new { Id = 4, Address = "USA", Name = "Tom Jerry" };
            //Console.WriteLine(v4.GetType().ToString()); // <>f__AnonymousType2`3[System.Int32,System.String,System.String]


            //var v6 = new { Id = 2, Address = 23.33, Name = "Tom Holland" };
            //Console.WriteLine(v6.GetType().ToString());
            //Console.WriteLine($"{v6.Name}");

            //var v7 = new { isActive = true };
            //Console.WriteLine(v7.GetType().ToString());  
            //Console.WriteLine($"{v7.isActive}");


            #endregion

            #region In-Build Collection
            //ArrayList alist = new ArrayList() { 10, 20, 30 };
            //alist.Add(40);

            //foreach (int num in alist)
            //{
            //    Console.WriteLine(num);
            //} 
            #endregion

            #region Custom Collections
            //MyCollection obj = new MyCollection();

            //obj.Add("Friday");

            //foreach (var days in obj)  // for this we have to implement GetEnumerator 
            //{
            //    Console.WriteLine(days);
            //} 
            #endregion

            #region Custom Collections Genric
            //GenericCustomCollection<int> intGenricList = new GenericCustomCollection<int>();
            //intGenricList.Add(1);
            //intGenricList.Add(2);
            //intGenricList.Add(3);

            //foreach (int i in intGenricList)
            //{
            //    Console.WriteLine(i);
            //} 
            #endregion

            int[] arr = new int[] { 1, 2, 3, 4, 5 };
            Console.WriteLine($"Max : {arr.Max()}"); // Max(arr)
            Console.WriteLine($"Sum : {arr.Sum()}");// Sum(arr)

            #region DemoClass without Static 
            //Demo demo = new Demo();
            //List<int> numList = demo.ConvertToList(arr);
            //Console.WriteLine($"Max from List {numList.Max()} ");
            //Console.WriteLine($"Sum from List  {numList.Sum()} "); 
            #endregion


            #region Extension Methods

            List<int> lst = arr.ConvertToList();

            Console.WriteLine($"Max from List {lst.Max()} ");
            Console.WriteLine($"Sum from List  {lst.Sum()} ");

            foreach (int i in lst)
            {
                Console.WriteLine(i);
            } 
            #endregion



        }
    }

    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public void EmpDetails()
        {
            Console.WriteLine($"Id : {Id}, Name : {Name}, Address : {Address} ");
        }
    }

    // Custom Collection 

    #region Custom Collections 
    public class MyCollection : IEnumerable
    {
        private List<string> days = new List<string> { "MON", "TUE", "WED" };

        public void Add(string day)
        {
            days.Add(day);
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < days.Count; i++)
            {
                yield return days[i];
            }
        }
    }
    #endregion

    #region Custom Collection Genric
    public class GenericCustomCollection<T> : IEnumerable<T>
    {

        List<T> list = new List<T>();

        public void Add(T val)
        {
            list.Add(val);
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < list.Count; i++)
            {
                yield return list[i];
            }
        }

        // This method will be compulsory otherwise it cannot complile
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }
    #endregion

    #region Demo Class without static
    //public class Demo
    //{
    //    public bool CheckValidEmail(string email)
    //    {
    //        return email.Contains("@");
    //    }

    //    public List<int> ConvertToList(int[] arr)
    //    {
    //        List<int> lst = new List<int>();

    //        for (int i = 0; i < arr.Length; i++)
    //        {
    //            lst.Add(arr[i]);
    //        }

    //        return lst;
    //    }
    //} 
    #endregion


    #region Extension Methods using static Class
    public static class Demo
    {
        public static bool CheckValidEmail(this string email)
        {
            return email.Contains("@");
        }

        public static List<int> ConvertToList(this int[] arr)
        {
            List<int> lst = new List<int>();

            for (int i = 0; i < arr.Length; i++)
            {
                lst.Add(arr[i]);
            }

            return lst;
        }
    } 


//   Important points:
//1. Method static hona chahiye.
//2. Method kisi static class ke andar hona chahiye.
//3. First parameter ke aage this keyword lagana compulsory hai.
//4. this int[] arr batata hai ki ye method int[] type ke liye extension method hai.

    #endregion


}
