using Microsoft.Data.SqlClient;
using System.ComponentModel;

namespace _34Demo_AdoNETConnectedArchitecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string _ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=IETDb;Integrated Security=True";

            #region SELECT  QUERY

            // SqlConnection con = new SqlConnection( _ConnectionString );

            //SqlCommand cmd = new SqlCommand();

            //cmd.Connection = con;
            //cmd.CommandText = "SELECT * FROM Emp";
            //cmd.CommandType = System.Data.CommandType.Text;

            //con.Open();

            //SqlDataReader reader = cmd.ExecuteReader();

            //while(reader.Read())
            //{
            //    //reader obj-  one row from database which consist of 3 columns values reader  = [ID, Name, Address]

            //    int id = Convert.ToInt32(reader[0]);
            //    string nm = reader["Name"].ToString();
            //    string add = reader["Address"].ToString();

            //    Console.WriteLine($"ID : {id}, Name : {nm}, Address : {add}");

            //}

            //con.Close(); 
            #endregion

            #region INSERT QUERY
            //SqlConnection con = new SqlConnection( _ConnectionString );

            ////SqlCommand cmd = new SqlCommand();
            ////cmd.Connection = con;
            ////cmd.CommandText = "INSERT INTO Emp VALUES(4,'Shrinivash', 'Pune')";
            ////cmd.CommandType = System.Data.CommandType.Text;

            //SqlCommand cmd = new SqlCommand("INSERT INTO Emp VALUES(4,'Shrinivash', 'Pune')", con);

            //con.Open();

            //int rowsAffected = cmd.ExecuteNonQuery();

            //con.Close();

            //if( rowsAffected > 0 )
            //{
            //    Console.WriteLine("Insert SuccessFully");
            //}
            //else
            //{
            //    Console.WriteLine("Something went Wrong");
            //} 
            #endregion

            #region UPDATE QUERY
            //SqlConnection con = new SqlConnection(_ConnectionString);

            //int id = 3;
            //string name = "test";
            //string addr = "Mumbai";



            //// SQL Injection Chances
            ////SqlCommand cmd = new SqlCommand($"UPDATE EMP SET NAME = '{name}', ADDRESS = '{addr}' WHERE ID = {id}", con);



            //SqlCommand cmd = new SqlCommand(
            //         "UPDATE EMP SET NAME = @Name, ADDRESS = @Address WHERE ID = @Id", con);

            //cmd.Parameters.AddWithValue("@Name", name);
            //cmd.Parameters.AddWithValue("@Address", addr);
            //cmd.Parameters.AddWithValue("@Id", id);

            //con.Open();

            //int noRowAffected = cmd.ExecuteNonQuery();

            //con.Close();

            //if (noRowAffected > 0)
            //{
            //    Console.WriteLine("Update Successfully");
            //}
            //else
            //{
            //    Console.WriteLine("Something Went Wrong ");
            //} 
            #endregion

            SqlConnection con = new SqlConnection( _ConnectionString );

            int id = 3;

            SqlCommand cmd = new SqlCommand("DELETE FROM EMP WHERE ID = @id", con);

            cmd.Parameters.AddWithValue("@ID", id);

            con.Open();

            int noRowAffected = cmd.ExecuteNonQuery();

            con.Close();

            if (noRowAffected > 0)
            {
                Console.WriteLine("Delete Successfully !!");
            }
            else
            {
                Console.WriteLine("Something Went Wrong ");
            }

        }
    }
}
