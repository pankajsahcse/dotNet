using _35Demo_ConnectedArchitectureAdoNETLayer.DAL;
using _35Demo_ConnectedArchitectureAdoNETLayer.Model;

namespace _35Demo_ConnectedArchitectureAdoNETLayer
{
    internal class Program
    {
        // UI Layer: Buissness Presentation Layer
        static void Main(string[] args)
        {
            IETDbContext _dbContext = new IETDbContext();
            int noRowAffected = 0;

            while (true)
            {

                Console.WriteLine("Select db opeartion choices: 1. Select, 2. Select By Id, 3. Insert, 4. Update, 5. Delete, 6. InsertDepartment, 7. InsertEmployee, 8. GetEmployeeByDepartment");
                int opChoice = Convert.ToInt32(Console.ReadLine());

                switch (opChoice)
                {
                    case 1:
                        List<Emp> allEmployees = _dbContext.SelectRecords();
                        foreach (var emp in allEmployees)
                        {
                            emp.EmpDetails();
                        }
                        break;

                    case 2:

                        Console.WriteLine("Enter id of Emp To be searched: ");
                        int idToBeSearched = Convert.ToInt32(Console.ReadLine());
                        Emp empFound = _dbContext.SelectById(idToBeSearched);
                        if (empFound != null)
                        {
                            empFound.EmpDetails();
                        }
                        break;

                    case 3:

                        Emp empToBeInserted = new Emp();

                        Console.WriteLine("Enter Id: ");
                        empToBeInserted.Id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter Name: ");
                        empToBeInserted.Name = Console.ReadLine();
                        Console.WriteLine("Enter Addres: ");
                        empToBeInserted.Address = Console.ReadLine();

                        noOfRowsAffteced = _dbContext.InsertRecords(empToBeInserted);

                        if (noOfRowsAffteced > 0)
                        {
                            Console.WriteLine("Insert Done!");
                        }
                        break;

                    case 4:

                        Emp empToUpdated = new Emp();

                        Console.WriteLine("Enter Id to updated: ");
                        empToUpdated.Id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter Name to updated: ");
                        empToUpdated.Name = Console.ReadLine();
                        Console.WriteLine("Enter Addres to updated: ");
                        empToUpdated.Address = Console.ReadLine();

                        noOfRowsAffteced = _dbContext.UpdateRecords(empToUpdated, empToUpdated.Id);

                        if (noOfRowsAffteced > 0)
                        {
                            Console.WriteLine("Update Done!");
                        }

                        break;

                    case 5:

                        Console.WriteLine("Enter Id to Deleted: ");
                        int idToBeDeleted = Convert.ToInt32(Console.ReadLine());

                        noOfRowsAffteced = _dbContext.DeleteRecords(idToBeDeleted);

                        if (noOfRowsAffteced > 0)
                        {
                            Console.WriteLine("Deleted Done!");
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid choice!!");
                        break;

                }

                // For Break the Execution or Program
                Console.WriteLine("\nDo you want to continue? y/n: \n");
                string ynChoice = Console.ReadLine().ToLower();
                if (ynChoice == "n")
                {
                    break;
                }
            }
        }
    }
}
