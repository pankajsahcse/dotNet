using Microsoft.Data.SqlClient;
using System.Data;

namespace _36Demo_DisconnectedAdoNet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IETDb;Integrated Security=True";

            #region Select Query 
            //SqlConnection con = new SqlConnection(conStr);

            //SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM EMP", con);

            ////// To fetch primary key schema from database 
            //da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            //// POCO Class 
            //DataTable dt = new DataTable();

            //da.Fill(dt);

            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine($"Id : {row["Id"]}, Name : {row["Name"]}, Address: {row["Address"]} ");
            //} 
            #endregion

            #region Select Query Using DataTable
            //DataTable dt = new DataTable();

            //DataColumn col1 = new DataColumn("Id", typeof(int));
            //DataColumn col2 = new DataColumn("Name", typeof(string));
            //DataColumn col3 = new DataColumn("Address", typeof(string));

            //dt.Columns.Add(col1);
            //dt.Columns.Add(col2);
            //dt.Columns.Add(col3);

            //dt.PrimaryKey = new DataColumn[] { col1 };

            //SqlConnection con = new SqlConnection(conStr);
            //SqlCommand cmd = new SqlCommand("Select * from Emp", con);

            //con.Open();

            //SqlDataReader reader = cmd.ExecuteReader();

            //while (reader.Read())
            //{
            //    DataRow row = dt.NewRow(); // [col1, col2, col3]
            //    row["Id"] = Convert.ToInt32(reader["Id"]);
            //    row["Name"] = reader["Name"].ToString();
            //    row["Address"] = reader["Address"].ToString();

            //    dt.Rows.Add(row);
            //}
            //con.Close();

            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            //}
            #endregion

            #region DataSet
            ///// A DataSet is a collection of multiple DataTables.

            //DataSet ds = new DataSet();
            //ds.Tables.Add(dt,"Emps");
            ////ds.WriteXml(fs)
            ////ds.Tables["Emps"].Rows  
            #endregion


            #region Insert Using DataTable
            //SqlConnection con = new SqlConnection(conStr);

            //SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM EMP", con);

            //SqlCommandBuilder builder = new SqlCommandBuilder(da);

            //Console.WriteLine("Enter Id: ");
            //int id = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter Name: ");
            //string nm = Console.ReadLine();
            //Console.WriteLine("Enter Address: ");
            //string add = Console.ReadLine();

            ////// POCO Class 
            //DataTable dt = new DataTable();
            //da.Fill(dt);

            //DataRow newRow = dt.NewRow();

            //newRow["Id"] = id;
            //newRow["Name"] = nm;
            //newRow["Address"] = add;

            //// by observing this dotnet datatable ka rows ka collection- we need to generate - insert query at back end
            //dt.Rows.Add(newRow);

            //// because of this  --> dt.Rows.Add(newRow); --> It observes the dt collection, generates insert query, opens the connection , fires the query and last closes the connection 
            //da.Update(dt);

            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            //}

            #endregion

            #region Update Query using DataTable
            //SqlConnection con = new SqlConnection(conStr);

            //SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM EMP", con);

            //SqlCommandBuilder builder = new SqlCommandBuilder(da);

            //Console.WriteLine("Enter id of emp to be updated : ");
            //int idToBeSearched = Convert.ToInt32(Console.ReadLine());

            ////// POCO Class 
            //DataTable dt = new DataTable();

            //da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            //da.Fill(dt);         

            //// This is just a reference pointer to the already exisited Rows Collection
            //DataRow rowToBeEdited = dt.Rows.Find(idToBeSearched);

            //Console.WriteLine("Enter new Name: ");
            //rowToBeEdited["Name"] = Console.ReadLine();

            //Console.WriteLine("Enter new Address: ");
            //rowToBeEdited["Address"] = Console.ReadLine();

            //// gegerate update query by observing the collection ka changed values.
            //da.Update(dt); // update query

            #endregion


            SqlConnection con = new SqlConnection(conStr);

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM EMP", con);

            SqlCommandBuilder builder = new SqlCommandBuilder(da);

            //// POCO Class 
            DataTable dt = new DataTable();

            da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            da.Fill(dt);


            Console.WriteLine("Enter id of emp to be deleted : ");
            int idToBeDeleted = Convert.ToInt32(Console.ReadLine());

            // This is just a reference pointer to the already exisited Rows Collection
            DataRow rowToBeDeleted = dt.Rows.Find(idToBeDeleted);

            rowToBeDeleted.Delete();

            // gegerate delete query by observing the collection ka changed values.
            da.Update(dt); // delete query


        }
    }
}
