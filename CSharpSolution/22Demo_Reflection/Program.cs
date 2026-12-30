using System.Reflection;

namespace _22Demo_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\GIT\.Net\CSharpSolution\21Demo_CMathDLLFile\bin\Debug\net10.0\21Demo_CMathDLLFile.dll";

            Assembly asmRef = Assembly.LoadFrom(filePath);

            Type[] allType = asmRef.GetTypes();

            for (int i = 0; i < allType.Length; i++)

            {
                Type type = allType[i];
                //Console.WriteLine(type.FullName);  // _21Demo_CMathDLLFile.CMath

                MethodInfo[] allMethods = type.GetMethods();

                for (int j = 0; j < allMethods.Length; j++)

                {
                    MethodInfo method = allMethods[j];
                    //Console.WriteLine(method); // Int32 Add(Int32, Int32)  Int32 Sub(Int32, Int32) System.Type GetType()
                    // System.String ToString() // Boolean Equals(System.Object) // Int32 GetHashCode()

                    string methodSignature = "";

                    // Int32 Add(
                    methodSignature += method.ReturnType.ToString() + " " + method.Name + "(";

                    ParameterInfo[] allParameters = method.GetParameters();

                    for (int k = 0; k < allParameters.Length; k++)
                    {

                        ParameterInfo currentParameter = allParameters[k];

                        // System.Int32 Add(System.Int32 x,System.Int32 y,
                        methodSignature += currentParameter.ParameterType.ToString() + " " + currentParameter.Name + ",";
                    }
                    // System.Int32 Add(System.Int32 x,System.Int32 y
                    methodSignature = methodSignature.TrimEnd(',');

                    // System.Int32 Add(System.Int32 x,System.Int32 y)
                    methodSignature = methodSignature + ")";

                    Console.WriteLine("Our Method is " + methodSignature);

                    object[] inputArguments = new object[allParameters.Length];

                    for (int l = 0; l < allParameters.Length; l++)
                    {
                        ParameterInfo parameter = allParameters[l];
                        // x                       // System.Int32
                        Console.WriteLine($"Enter input Value for the Parameter {parameter.Name} of type = {parameter.ParameterType.ToString()} ");

                        inputArguments[l] = Convert.ChangeType(Console.ReadLine(), parameter.ParameterType);

                    }

                    object dynamicallyCreatedObject = asmRef.CreateInstance(type.FullName);

                    object? result = type.InvokeMember(
                          method.Name,
                          BindingFlags.Public |
                          BindingFlags.Instance |
                          BindingFlags.InvokeMethod,
                          null,
                          dynamicallyCreatedObject,
                           inputArguments
                        //new object[] { 20,10}    
                        );

                    Console.WriteLine($"Result of {method.Name} = {result.ToString()} ");

                }
            }


        }
    }
}
