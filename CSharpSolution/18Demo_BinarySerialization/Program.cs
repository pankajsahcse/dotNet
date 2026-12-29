using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace _18Demo_BinarySerialization
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            string filepath = @"D:\GIT\.Net\CSharpSolution\18Demo_BinarySerialization\Data\empdata.txt";

            Emp emp = new Emp();
            emp.Id = 101;
            emp.Name = "Raaz";
            emp.Address = "Bihar";

            FileStream fs = null;

            #region Binary Write Serialization 
            if (File.Exists(filepath))
            {
                fs = new FileStream(filepath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filepath, FileMode.Create, FileAccess.Write);
            }

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, emp); // For Persist the data into file

            fs.Close();
            Console.WriteLine("Done");

            #endregion

            #region  Binary Read Deserializable
            if (File.Exists(filepath))
            {
                fs = new FileStream(filepath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exisits!");
            }

            BinaryFormatter bff = new BinaryFormatter();
            Emp e = bff.Deserialize(fs) as Emp;

            fs.Close();

            //Console.WriteLine(e);

            Console.WriteLine($"{e.Id}, {e.Name}, {e.Address}"); 
            #endregion

        }
    }

    [Serializable]  // This attribute is available only in .net core (Only Windows) 4.X 
    public class Emp
    {
        private int _Id;
        private string _Name;

        // [NonSerialized]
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

    }
}
