namespace _05Demo_OOP
{
    internal class Program
    {
        // UI : SRP 
        // DRY - Do Not Repeat yourself
        static void Main(string[] args)
        {
            while (true)
            {

                Console.WriteLine("Enter your Database choice: 1. MySql, 2. Oracle");
                string ip = Console.ReadLine();
                int dbChoice = Convert.ToInt32(ip);


                DatabaseFactory factory = new DatabaseFactory();
                IDatabase someDbObject =  factory.GetSomeDatabase(dbChoice);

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



                Console.WriteLine("Do you want to continue? y/n: ");
                string ynChoice = Console.ReadLine().ToLower();// y/n
                if (ynChoice == "n")
                {
                    break;
                }

            }
        }
    }



    public interface IDatabase
    {
        void Insert();
        void Update();
        void Delete();
    }


    public class DatabaseFactory
    {
        public IDatabase GetSomeDatabase(int op)
        {
            IDatabase obj = null;
            switch (op)
            {
                case 1:
                    obj = new MySqlServer();
                    break;
                case 2:
                    obj = new OracleServer();
                    break;
              
                default:
                    Console.WriteLine("Invalid Db choice!");
                    break;
            }
            return obj;
        }
    }

    // Single Responsibilty Principle (SRP) : Logic
    public class MySqlServer : IDatabase
    {
        public void Insert()
        {
            // code here...
            Console.WriteLine("Insert done in MySql Db.");
        }
        public void Update()
        {
            //code here...
            Console.WriteLine("Update done in MySql Db.");
        }
        public void Delete()
        {
            //code here...
            Console.WriteLine("Delete done in MySql Db.");
        }
    }

    public class OracleServer  : IDatabase
    {
        public void Insert()
        {
            //code here...
            Console.WriteLine("Insert done in Oracle Db.");
        }
        public void Update()
        {
            //code here...
            Console.WriteLine("Update done in Oracle Db.");
        }
        public void Delete()
        {
            //code here...
            Console.WriteLine("Delete done in Oracle Db.");
        }
    }
}


