//namespace _05Demo_OOP
//{
//    internal class Program
//    {
//        // UI : SRP 
//        // DRY - Do Not Repeat yourself
//        static void Main(string[] args)
//        {
//            while (true)
//            {

//                Console.WriteLine("Enter your Database choice: 1. MySql, 2. Oracle");
//                string ip = Console.ReadLine();
//                int dbChoice = Convert.ToInt32(ip);

//                switch (dbChoice)
//                {
//                    case 1:
//                        MySqlServer mysql = new MySqlServer();

//                        Console.WriteLine("Enter choice of dbOperations: 1. Insert, 2. Update, 3. Delete");
//                        int opChoice = Convert.ToInt32(Console.ReadLine());
//                        switch (opChoice)
//                        {
//                            case 1:
//                                mysql.Insert();
//                                break;
//                            case 2:
//                                mysql.Update();
//                                break;
//                            case 3:
//                                mysql.Delete();
//                                break;
//                            default:
//                                Console.WriteLine("Invalid Db operation choice");
//                                break;
//                        }

//                        break;
//                    case 2:
//                        OracleServer oracle = new OracleServer();

//                        Console.WriteLine("Enter choice of dbOperations: 1. Insert, 2. Update, 3. Delete");
//                        int opChoice2 = Convert.ToInt32(Console.ReadLine());
//                        switch (opChoice2)
//                        {
//                            case 1:
//                                oracle.Insert();
//                                break;
//                            case 2:
//                                oracle.Update();
//                                break;
//                            case 3:
//                                oracle.Delete();
//                                break;
//                            default:
//                                Console.WriteLine("Invalid Db operation choice");
//                                break;
//                        }
//                        break;
//                    default:
//                        Console.WriteLine("Invalid database choice!");
//                        break;
//                }

//                Console.WriteLine("Do you want to continue ? y/n");
//                string ynChoice = Console.ReadLine().ToLower();

//                if (ynChoice == "n")
//                {
//                    break;
//                }
//            }
//        }
//    }

//    // Single Responsibilty Principle (SRP) : Logic
//    public class MySqlServer
//    {
//        public void Insert()
//        {
//            // code here...
//            Console.WriteLine("Insert done in MySql Db.");
//        }
//        public void Update()
//        {
//            //code here...
//            Console.WriteLine("Update done in MySql Db.");
//        }
//        public void Delete()
//        {
//            //code here...
//            Console.WriteLine("Delete done in MySql Db.");
//        }
//    }

//    public class OracleServer // Logic
//    {
//        public void Insert()
//        {
//            //code here...
//            Console.WriteLine("Insert done in Oracle Db.");
//        }
//        public void Update()
//        {
//            //code here...
//            Console.WriteLine("Update done in Oracle Db.");
//        }
//        public void Delete()
//        {
//            //code here...
//            Console.WriteLine("Delete done in Oracle Db.");
//        }
//    }
//}


