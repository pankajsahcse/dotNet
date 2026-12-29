using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace _20Demo_JSONSerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\GIT\.Net\CSharpSolution\20Demo_JSONSerialization\Data\empdata.json";

            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "Pankaj";
            emp.Address = "Switzerland";


            FileStream fs = null;

            #region JSON Serialization
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            }
              
            JsonSerializer.Serialize<Emp>(fs, emp);   // JSON Seralization
         

            fs.Close();
            Console.WriteLine("Done");
            #endregion

            #region JSON DeSerialization
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exisits!");
            }


            Emp e = JsonSerializer.Deserialize<Emp>(fs);  // JSON Deserialization

            fs.Close();
            Console.WriteLine($"{e.Id}, {e.Name}, {e.Address}");

            #endregion
        }
    }

    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

       // [JsonIgnore]  // For Preventing Serialize
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

    }
}
