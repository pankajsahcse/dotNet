namespace String_Number_Interpolatoin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Learning TYPE String Number and String Interpolotion");

            Console.WriteLine("Enter Number");
            int num = Convert.ToInt32(Console.ReadLine());
            Type numType = num.GetType();
            Console.WriteLine($"Type of num is {numType}");

            Console.WriteLine("Enter String");
            string str = Console.ReadLine();
            Type strType = str.GetType();
            Console.WriteLine($"Type of String is {strType}");

            Console.WriteLine("Is Active : true/false");
            bool isActive = Convert.ToBoolean(Console.ReadLine());
            Type isActiveType = isActive.GetType();
            Console.WriteLine(isActiveType.ToString());

            // Old way to String Concatenation
            string str2 = string.Format("Number is : {0}, String is : {1}, Active is : {2} ", num, str, isActive);
            Console.WriteLine(str2);

            // String Interpolation Syntax
            Console.WriteLine($"Number is : {num}, String is : {str}, Active is : {isActive} ");


        }
    }
}
