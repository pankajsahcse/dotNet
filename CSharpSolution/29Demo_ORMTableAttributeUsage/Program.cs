
// Here 2 DLL FIle used : 27Demo_TableAttribute and 28Demo_Employeelib

using _27Demo_TableAttribute;
using System.Reflection;

namespace _29Demo_ORMTableAttributeUsage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\GIT\.Net\CSharpSolution\28Demo_Employeelib\bin\Debug\net10.0\28Demo_Employeelib.dll";

            Assembly asmRef = Assembly.LoadFrom(path);
            Type[] allTypes = asmRef.GetTypes();
            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];// Emp

                string query = "CREATE TABLE ";

                Attribute[] allTypeAttr = type.GetCustomAttributes().ToArray();

                for (int j = 0; j < allTypeAttr.Length; j++)
                {
                    Attribute currentAttr = allTypeAttr[j];
                    if (currentAttr is TableAttribute)
                    {
                        TableAttribute t = currentAttr as TableAttribute;
                        // Console.WriteLine(t);

                        //"CREATE TABLE Emp("

                        query = query + t.TableName + "(";

                    }

                }

                PropertyInfo[] allProperties = type.GetProperties();

                for (int j = 0; j < allProperties.Length; j++)
                {
                    PropertyInfo prop = allProperties[j];
                    //Console.WriteLine(prop);

                    Attribute[] propAttr = prop.GetCustomAttributes().ToArray();

                    for (int k = 0; k < propAttr.Length; k++)
                    {
                        Attribute pAttr = propAttr[k];
                        //Console.WriteLine(pAttr);

                        if (pAttr is ColumnAttribute)
                        {
                            ColumnAttribute c = pAttr as ColumnAttribute;

                            //Console.WriteLine(c.ColumnName);

                            //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50),"
                            query = query + c.ColumnName + " " + c.ColumnType + ",";
                        }
                    }

                }

                //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50),"

                query = query.TrimEnd(',') + ")";

                //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50))"
                Console.WriteLine(query);

                string filePath = @"D:\GIT\.Net\CSharpSolution\29Demo_ORMTableAttributeUsage\SQLQueries\data.sql";
                File.WriteAllText(filePath, query);
                Console.WriteLine("Finallyy done rutujaa");

            }
        }
    }
}
