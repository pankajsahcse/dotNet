using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace _19Demo_XMLSerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string filePath = @"D:\GIT\.Net\CSharpSolution\19Demo_XMLSerialization\Data\empdata.xml";

            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "Pankaj";
            emp.Address = "Switzerland";


            FileStream fs = null;

            #region XML Serialization
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            }

            //Type type_obj = emp.GetType();
            //XmlSerializer xs = new XmlSerializer(type_obj);

            XmlSerializer xs = new XmlSerializer(typeof(Emp));  // Second way to do 
            xs.Serialize(fs, emp);

            fs.Close();
            Console.WriteLine("Done");
            #endregion

            #region XMl DeSerialization
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exisits!");
            }


            XmlSerializer xss = new XmlSerializer(typeof(Emp));

            // Model Binding
            Emp e = xss.Deserialize(fs) as Emp;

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

        [JsonIgnore]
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

        // [XmlIgnore] // for not to do serialize
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

    }
}
