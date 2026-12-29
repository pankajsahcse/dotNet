//namespace _17Demo_FileIO
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            string filepath = @"D:\GIT\.Net\CSharpSolution\17Demo_FileIO\Data\data.txt";

//            FileStream fs = null;


//            // Checking File is exist or not 
//            if (File.Exists(filepath)){
//                fs = new FileStream(filepath, FileMode.Append, FileAccess.Write);
//            }
//            else
//            {
//                // If file is not exist then create and on Write Access 
//                fs= new FileStream(filepath,FileMode.Create,FileAccess.Write);
//            }

//            StreamWriter writer = new StreamWriter(fs);
//            writer.WriteLine("File IO operation ");
//            writer.WriteLine("Hey How are U??");
//            writer.WriteLine("Kaho Kaise ho");

//            writer.Flush();
//            writer.Close();
//            fs.Close();

//            Console.WriteLine("Done");


//            #region Read Stream
//            if (File.Exists(filepath))
//            {
//                fs = new FileStream(filepath, FileMode.Open, FileAccess.Read);
//            }
//            else
//            {
//                Console.WriteLine("File does not exsist!");
//            }

//            StreamReader reader = new StreamReader(fs);
//            string data = reader.ReadToEnd();

//            reader.Close();
//            fs.Close();

//            Console.WriteLine($"Data is {data} "); 
//            #endregion
//        }
//    }

//}
