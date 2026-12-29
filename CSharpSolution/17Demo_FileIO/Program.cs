namespace _17Demo_FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filepath = @"D:\GIT\.Net\CSharpSolution\17Demo_FileIO\Data\Empdata.txt";

            FileStream fs = null;


            Emp emp = new Emp();
            emp.Id = 101;
            emp.Name = "Raaz";
            emp.Address = "Bihar";


            // Checking File is exist or not 
            if (File.Exists(filepath)){
                fs = new FileStream(filepath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                // If file is not exist then create and on Write Access 
                fs= new FileStream(filepath,FileMode.Create,FileAccess.Write);
            }

            StreamWriter writer = new StreamWriter(fs);

            writer.Write(emp);

            writer.Flush();
            writer.Close();
            fs.Close();

            Console.WriteLine("Done");


            #region Read Stream
            if (File.Exists(filepath))
            {
                fs = new FileStream(filepath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exsist!");
            }

            StreamReader reader = new StreamReader(fs);
            string data = reader.ReadToEnd();

            reader.Close();
            fs.Close();

            Console.WriteLine($"Data is {data} "); 
            #endregion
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

        public override string ToString()
        {
            return $"{Id}, {Name}, {Address}";
        }
    }
}
