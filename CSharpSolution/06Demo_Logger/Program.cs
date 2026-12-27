
using System;

namespace _08Demo_Logger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter your Database choice: 1. MySql, 2. Oracle, 3. MS Sql");
                int dbChoice = Convert.ToInt32(Console.ReadLine());

                DatabaseFactory factory = new DatabaseFactory();
                Database someDbObject = factory.GetSomeDatabase(dbChoice);

                if (someDbObject == null)
                {
                    Console.WriteLine("Invalid Database choice!");
                }
                else
                {
                    Console.WriteLine("Enter choice of dbOperations: 1. Insert, 2. Update, 3. Delete");
                    int opChoice = Convert.ToInt32(Console.ReadLine());

                    switch (opChoice)
                    {
                        case 1:
                            someDbObject.Insert();
                            break;

                        case 2:
                            someDbObject.Update();
                            break;

                        case 3:
                            someDbObject.Delete();
                            break;

                        default:
                            Console.WriteLine("Invalid Db operation choice");
                            break;
                    }
                }

                Console.WriteLine("Do you want to continue? y/n: ");

                string ynChoice = Console.ReadLine().ToLower();

                if (ynChoice == "n")
                {
                    break;
                }
            }
        }
    }

    // Interface
    public abstract class Database
    {
        protected abstract void DoInsert();
        protected abstract void DoUpdate();
        protected abstract void DoDelete();
        protected abstract string GetDatabaseName();

        public Logger _logger = null;
        public Database()
        {
            _logger = Logger.GetLogger();
        }

        public void Insert()
        {
            DoInsert();
            _logger.Log($"Insert ops done with {GetDatabaseName()}");
        }

        public void Update()
        {
            DoUpdate();
            _logger.Log($"Update ops done with {GetDatabaseName()}");
        }

        public void Delete()
        {
            DoDelete();
            _logger.Log($"Delete ops done with {GetDatabaseName()}");
        }
    }

    // Factory Design Pattern : Object producing factories
    public class DatabaseFactory
    {
        public Database GetSomeDatabase(int op)
        {
            Database obj = null;

            switch (op)
            {
                case 1:
                    obj = new MySqlServer();
                    break;

                case 2:
                    obj = new OracleServer();
                    break;

                case 3:
                    obj = new MSSqlServer();
                    break;

                default:
                    Console.WriteLine("Invalid Db choice!");
                    break;
            }

            return obj;
        }
    }

    // MySQL Database
    public class MySqlServer : Database
    {
        protected override string GetDatabaseName()
        {
            return "MY Sql Server";
        }
        protected override void DoInsert()
        {
            //code here...
            Console.WriteLine("Insert done in My Sql Db.");
        }

        protected override void DoUpdate()
        {
            //code here...
            Console.WriteLine("Update done in  My Sql Db.");
        }
        protected override void DoDelete()
        {
            //code here...
            Console.WriteLine("Delete done in  My Sql Db.");
        }
    }

    // Oracle Database
    public class OracleServer : Database
    {
        protected override string GetDatabaseName()
        {
            return "Oracle Server";
        }
        protected override void DoInsert()
        {
            //code here...
            Console.WriteLine("Insert done in Oracle Db.");
        }

        protected override void DoUpdate()
        {
            //code here...
            Console.WriteLine("Update done in  Oracle Db.");
        }
        protected override void DoDelete()
        {
            //code here...
            Console.WriteLine("Delete done in  Oracle Db.");
        }
    }

    // MS SQL Database
    public class MSSqlServer : Database
    {
        protected override string GetDatabaseName()
        {
            return "MS SqlServer";
        }
        protected override void DoInsert()
        {
            //code here...
            Console.WriteLine("Insert done in MSSql Db.");
        }

        protected override void DoUpdate()
        {
            //code here...
            Console.WriteLine("Update done in  MSSql Db.");
        }
        protected override void DoDelete()
        {
            //code here...
            Console.WriteLine("Delete done in  MSSql Db.");
        }
    }

    // Lazy Initialization Singleton Design Pattern
    public sealed class Logger
    {
        private static Logger _logger = null;

        private static readonly object _lock = new object();

        // Private constructor
        private Logger()
        {
            Console.WriteLine("Logger object gets created...");
        }

        // Lazy Initialization
        public static Logger GetLogger()
        {
            if (_logger == null)
            {
                lock (_lock)
                {
                    if (_logger == null)
                    {
                        _logger = new Logger();
                    }
                }
            }

            return _logger;
        }

        // Logging method
        public void Log(string message)
        {
            // File IO operations can be written here.
            // Open log.txt file and write message.

            Console.WriteLine($"Logged - {message} at {DateTime.Now}");
        }
    }
}
