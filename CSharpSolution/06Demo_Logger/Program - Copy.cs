
//using System;

//namespace _08Demo_Logger
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            while (true)
//            {
//                Console.WriteLine("Enter your Database choice: 1. MySql, 2. Oracle, 3. MS Sql");

//                int dbChoice = Convert.ToInt32(Console.ReadLine());

//                DatabaseFactory factory = new DatabaseFactory();

//                IDatabase someDbObject = factory.GetSomeDatabase(dbChoice);

//                if (someDbObject == null)
//                {
//                    Console.WriteLine("Invalid Database choice!");
//                }
//                else
//                {
//                    Console.WriteLine("Enter choice of dbOperations: 1. Insert, 2. Update, 3. Delete");

//                    int opChoice = Convert.ToInt32(Console.ReadLine());

//                    switch (opChoice)
//                    {
//                        case 1:
//                            someDbObject.Insert();
//                            break;

//                        case 2:
//                            someDbObject.Update();
//                            break;

//                        case 3:
//                            someDbObject.Delete();
//                            break;

//                        default:
//                            Console.WriteLine("Invalid Db operation choice");
//                            break;
//                    }
//                }

//                Console.WriteLine("Do you want to continue? y/n: ");

//                string ynChoice = Console.ReadLine().ToLower();

//                if (ynChoice == "n")
//                {
//                    break;
//                }
//            }
//        }
//    }

//    // Interface
//    public interface IDatabase
//    {
//        void Insert();
//        void Update();
//        void Delete();
//    }

//    // Factory Design Pattern
//    public class DatabaseFactory
//    {
//        public IDatabase GetSomeDatabase(int op)
//        {
//            IDatabase obj = null;

//            switch (op)
//            {
//                case 1:
//                    obj = new MySqlServer();
//                    break;

//                case 2:
//                    obj = new OracleServer();
//                    break;

//                case 3:
//                    obj = new MSSqlServer();
//                    break;

//                default:
//                    Console.WriteLine("Invalid Db choice!");
//                    break;
//            }

//            return obj;
//        }
//    }

//    // MySQL Database
//    public class MySqlServer : IDatabase
//    {
//        private Logger _logger = null;

//        public MySqlServer()
//        {
//            _logger = Logger.GetLogger();
//        }

//        public void Insert()
//        {
//            Console.WriteLine("Insert done in MySql Db.");
//            _logger.Log("Insert ops done with MySql Server");
//        }

//        public void Update()
//        {
//            Console.WriteLine("Update done in MySql Db.");
//            _logger.Log("Update ops done with MySql Server");
//        }

//        public void Delete()
//        {
//            Console.WriteLine("Delete done in MySql Db.");
//            _logger.Log("Delete ops done with MySql Server");
//        }
//    }

//    // Oracle Database
//    public class OracleServer : IDatabase
//    {
//        private Logger _logger = null;

//        public OracleServer()
//        {
//            _logger = Logger.GetLogger();
//        }

//        public void Insert()
//        {
//            Console.WriteLine("Insert done in Oracle Db.");
//            _logger.Log("Insert ops done with Oracle Server");
//        }

//        public void Update()
//        {
//            Console.WriteLine("Update done in Oracle Db.");
//            _logger.Log("Update ops done with Oracle Server");
//        }

//        public void Delete()
//        {
//            Console.WriteLine("Delete done in Oracle Db.");
//            _logger.Log("Delete ops done with Oracle Server");
//        }
//    }

//    // MS SQL Database
//    public class MSSqlServer : IDatabase
//    {
//        private Logger _logger = null;

//        public MSSqlServer()
//        {
//            _logger = Logger.GetLogger();
//        }

//        public void Insert()
//        {
//            Console.WriteLine("Insert done in MS Sql Db.");
//            _logger.Log("Insert ops done with MS Sql Server");
//        }

//        public void Update()
//        {
//            Console.WriteLine("Update done in MS Sql Db.");
//            _logger.Log("Update ops done with MS Sql Server");
//        }

//        public void Delete()
//        {
//            Console.WriteLine("Delete done in MS Sql Db.");
//            _logger.Log("Delete ops done with MS Sql Server");
//        }
//    }

//    // Lazy Initialization Singleton Design Pattern
//    public sealed class Logger
//    {
//        private static Logger _logger = null;

//        private static readonly object _lock = new object();

//        // Private constructor
//        private Logger()
//        {
//            Console.WriteLine("Logger object gets created...");
//        }

//        // Lazy Initialization
//        public static Logger GetLogger()
//        {
//            if (_logger == null)
//            {
//                lock (_lock)
//                {
//                    if (_logger == null)
//                    {
//                        _logger = new Logger();
//                    }
//                }
//            }

//            return _logger;
//        }

//        // Logging method
//        public void Log(string message)
//        {
//            // File IO operations can be written here.
//            // Open log.txt file and write message.

//            Console.WriteLine($"Logged - {message} at {DateTime.Now}");
//        }
//    }
//}
