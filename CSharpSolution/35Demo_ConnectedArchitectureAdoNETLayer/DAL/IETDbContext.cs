using _35Demo_ConnectedArchitectureAdoNETLayer.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace _35Demo_ConnectedArchitectureAdoNETLayer.DAL
{
    //    // Data Context Layer which communicates with SqlExpress Server on behalf of .Net Application
    public class IETDbContext
    {
        // Config file read - get connection string
        // context should gets intialized with all connection string info

        // I am combibing DbCOntext and EMpsCOntext here itself:

        string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IETDb;Integrated Security=True";

        // Buissness Logic : Contract 

        #region Select All Employee
        public List<Emp> SelectRecords()
        {

            List<Emp> allEmps = new List<Emp>();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string selectQuery = "SELECT * FROM EMP";

                using (SqlCommand cmd = new SqlCommand(selectQuery, con))
                {
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        allEmps.Add(new Emp()
                        {
                            Id = Convert.ToInt32(reader["ID"]),
                            Name = reader["Name"].ToString(),
                            Address = reader["Address"].ToString()
                        });
                    }

                }

            }
            return allEmps;
        }
        #endregion

        #region Select By Id
        public Emp SelectById(int id)
        {
            // Getting all Emp Here
            List<Emp> allEmp = SelectRecords();

            // Using LINQ Filtering Here

            var result = (from emp in allEmp
                          where emp.Id == id
                          select emp).FirstOrDefault();  // its a extension method 
                                                         // By FirstOrDefault it change from IEnuemerable to Emp Type

            return result;

        }
        #endregion

        #region Insert Employee
        public int InsertRecord(Emp emp)
        {
            int noRowAffected = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string insertQuery = $"Insert into Emp values({emp.Id},'{emp.Name}','{emp.Address}')";

                using (SqlCommand cmd = new SqlCommand())
                {

                    cmd.Connection = con;
                    cmd.CommandText = insertQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();

                    noRowAffected = cmd.ExecuteNonQuery();

                }

            }
            return noRowAffected;
        }
        #endregion

        #region Update Employee
        public int UpdateRecords(Emp empToBeUpdated, int id)
        {
            int noOfRowsAfftected = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string updateQuery = $"Update Emp set Name='{empToBeUpdated.Name}', Address='{empToBeUpdated.Address}' where Id = {id}";

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = updateQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    noOfRowsAfftected = cmd.ExecuteNonQuery();
                }
            }

            return noOfRowsAfftected;
        }
        #endregion

        #region Delete Employee
        public int DeleteRecords(int id)
        {
            int noOfRowsAfftected = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string deleteQuery = $"Delete from Emp where Id = {id}";
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = deleteQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    noOfRowsAfftected = cmd.ExecuteNonQuery();
                }
            }

            return noOfRowsAfftected;
        } 
        #endregion



    }
}
