using Microsoft.Data.SqlClient;
using System.Data;

namespace _36Demo_DisconnectedAdoNet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IETDb;Integrated Security=True";

            SqlConnection con = new SqlConnection(conStr);

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM EMP", con);

            //// To fetch primary key schema from database 
            da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            // POCO Class 
            DataTable dt = new DataTable();

            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"Id : {row["Id"]}, Name : {row["Name"]}, Address: {row["Address"]} ");
            }
           
        }
    }
}
