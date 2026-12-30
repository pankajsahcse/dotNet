/// Here in this class i have use 2 dll file : 24Demo_CompanyAttributeLit and 25Demo_EmpLib

using _24Demo_CompanyAttributeLib;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace _26Demo_CustomAttributeUsed
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\GIT\.Net\CSharpSolution\25Demo_EmpLib\bin\Debug\net10.0\25Demo_EmpLib.dll";

            Assembly asmRef = Assembly.LoadFrom(path);

            Type[] types = asmRef.GetTypes();
            
            for(int i  = 0; i < types.Length; i++)
            {
                Type type = types[i]; // Emp

                Attribute[] attribute = type.GetCustomAttributes().ToArray(); // INeumerable to Attribute by ToArray()

                for(int j = 0; j < attribute.Length; j++)
                {
                    Attribute attr = attribute[j];

                    //Console.WriteLine(attr);

                    if (attr is CompanyAttribute)
                    {
                        CompanyAttribute c = attr as CompanyAttribute;
                        Console.WriteLine($"This Type : {type.FullName} is developed by and belongs to {c.CompanyName} ");
                    }
                }

                PropertyInfo [] allProperties = type.GetProperties();
                
                for( int j = 0;j < allProperties.Length; j++)
                {
                    PropertyInfo propertyInfo = allProperties[j];

                    Attribute[] allAttributes = propertyInfo.GetCustomAttributes().ToArray();
                    
                    for(int k = 0; k < allAttributes.Length; k++)
                    {
                        Attribute attr = allAttributes[k];

                        if(attr is DeveloperAttribute)
                        {
                            DeveloperAttribute d    = attr as DeveloperAttribute;
                            Console.WriteLine($"Developer Name = {d.DeveloperName}");
                        }
                    }
                }
            }
        }
    }
}
